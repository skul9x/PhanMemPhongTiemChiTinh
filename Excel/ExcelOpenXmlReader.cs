using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Xml;
using Excel.Core;
using Excel.Core.OpenXmlFormat;

namespace Excel
{
	// Token: 0x02000043 RID: 67
	public class ExcelOpenXmlReader : IExcelDataReader, IDataReader, IDisposable, IDataRecord
	{
		// Token: 0x060001A4 RID: 420 RVA: 0x00006DD0 File Offset: 0x00004FD0
		internal ExcelOpenXmlReader()
		{
			this._isValid = true;
			this._isFirstRead = true;
			this._defaultDateTimeStyles = new List<int>(new int[]
			{
				14,
				15,
				16,
				17,
				18,
				19,
				20,
				21,
				22,
				45,
				46,
				47
			});
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x00006E28 File Offset: 0x00005028
		private void ReadGlobals()
		{
			this._workbook = new XlsxWorkbook(this._zipWorker.GetWorkbookStream(), this._zipWorker.GetWorkbookRelsStream(), this._zipWorker.GetSharedStringsStream(), this._zipWorker.GetStylesStream());
			this.CheckDateTimeNumFmts(this._workbook.Styles.NumFmts);
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x00006E84 File Offset: 0x00005084
		private void CheckDateTimeNumFmts(List<XlsxNumFmt> list)
		{
			if (list.Count == 0)
			{
				return;
			}
			foreach (XlsxNumFmt xlsxNumFmt in list)
			{
				if (!string.IsNullOrEmpty(xlsxNumFmt.FormatCode))
				{
					string text = xlsxNumFmt.FormatCode.ToLower();
					int num;
					while ((num = text.IndexOf('"')) > 0)
					{
						int num2 = text.IndexOf('"', num + 1);
						if (num2 > 0)
						{
							text = text.Remove(num, num2 - num + 1);
						}
					}
					FormatReader formatReader = new FormatReader
					{
						FormatString = text
					};
					if (formatReader.IsDateFormatString())
					{
						this._defaultDateTimeStyles.Add(xlsxNumFmt.Id);
					}
				}
			}
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x00006F4C File Offset: 0x0000514C
		private void ReadSheetGlobals(XlsxWorksheet sheet)
		{
			if (this._xmlReader != null)
			{
				this._xmlReader.Close();
			}
			if (this._sheetStream != null)
			{
				this._sheetStream.Close();
			}
			this._sheetStream = this._zipWorker.GetWorksheetStream(sheet.Path);
			if (this._sheetStream == null)
			{
				return;
			}
			this._xmlReader = XmlReader.Create(this._sheetStream);
			int num = 0;
			int num2 = 0;
			this._namespaceUri = null;
			int num3 = 0;
			while (this._xmlReader.Read())
			{
				if (this._xmlReader.NodeType == XmlNodeType.Element && this._xmlReader.LocalName == "worksheet")
				{
					this._namespaceUri = this._xmlReader.NamespaceURI;
				}
				if (this._xmlReader.NodeType == XmlNodeType.Element && this._xmlReader.LocalName == "dimension")
				{
					string attribute = this._xmlReader.GetAttribute("ref");
					sheet.Dimension = new XlsxDimension(attribute);
					break;
				}
				if (this._xmlReader.NodeType == XmlNodeType.Element && this._xmlReader.LocalName == "row")
				{
					num++;
				}
				if (sheet.Dimension == null && num2 == 0 && this._xmlReader.NodeType == XmlNodeType.Element && this._xmlReader.LocalName == "c")
				{
					string attribute2 = this._xmlReader.GetAttribute("r");
					if (attribute2 != null)
					{
						int[] array = ReferenceHelper.ReferenceToColumnAndRow(attribute2);
						if (array[1] > num3)
						{
							num3 = array[1];
						}
					}
				}
			}
			if (sheet.Dimension == null)
			{
				if (num2 == 0)
				{
					num2 = num3;
				}
				if (num == 0 || num2 == 0)
				{
					sheet.IsEmpty = true;
					return;
				}
				sheet.Dimension = new XlsxDimension(num, num2);
				this._xmlReader.Close();
				this._sheetStream.Close();
				this._sheetStream = this._zipWorker.GetWorksheetStream(sheet.Path);
				this._xmlReader = XmlReader.Create(this._sheetStream);
			}
			this._xmlReader.ReadToFollowing("sheetData", this._namespaceUri);
			if (this._xmlReader.IsEmptyElement)
			{
				sheet.IsEmpty = true;
			}
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x00007164 File Offset: 0x00005364
		private bool ReadSheetRow(XlsxWorksheet sheet)
		{
			if (this._xmlReader == null)
			{
				return false;
			}
			if (this._emptyRowCount != 0)
			{
				this._cellsValues = new object[sheet.ColumnsCount];
				this._emptyRowCount--;
				this._depth++;
				return true;
			}
			if (this._savedCellsValues != null)
			{
				this._cellsValues = this._savedCellsValues;
				this._savedCellsValues = null;
				this._depth++;
				return true;
			}
			if ((this._xmlReader.NodeType != XmlNodeType.Element || !(this._xmlReader.LocalName == "row")) && !this._xmlReader.ReadToFollowing("row", this._namespaceUri))
			{
				this._xmlReader.Close();
				if (this._sheetStream != null)
				{
					this._sheetStream.Close();
				}
				return false;
			}
			this._cellsValues = new object[sheet.ColumnsCount];
			int num = int.Parse(this._xmlReader.GetAttribute("r"));
			if (num != this._depth + 1 && num != this._depth + 1)
			{
				this._emptyRowCount = num - this._depth - 1;
			}
			bool flag = false;
			string text = string.Empty;
			string text2 = string.Empty;
			string value = string.Empty;
			int num2 = 0;
			int num3 = 0;
			while (this._xmlReader.Read() && this._xmlReader.Depth != 2)
			{
				if (this._xmlReader.NodeType == XmlNodeType.Element)
				{
					flag = false;
					if (this._xmlReader.LocalName == "c")
					{
						text = this._xmlReader.GetAttribute("s");
						text2 = this._xmlReader.GetAttribute("t");
						value = this._xmlReader.GetAttribute("r");
						XlsxDimension.XlsxDim(value, out num2, out num3);
					}
					else if (this._xmlReader.LocalName == "v" || this._xmlReader.LocalName == "t")
					{
						flag = true;
					}
				}
				if (this._xmlReader.NodeType == XmlNodeType.Text && flag)
				{
					object obj = this._xmlReader.Value;
					NumberStyles style = NumberStyles.Any;
					CultureInfo invariantCulture = CultureInfo.InvariantCulture;
					double num4;
					if (double.TryParse(obj.ToString(), style, invariantCulture, out num4))
					{
						obj = num4;
					}
					if (text2 != null && text2 == "s")
					{
						obj = Helpers.ConvertEscapeChars(this._workbook.SST[int.Parse(obj.ToString())]);
					}
					else if (text2 != null && text2 == "inlineStr")
					{
						obj = Helpers.ConvertEscapeChars(obj.ToString());
					}
					else if (text2 == "b")
					{
						obj = (this._xmlReader.Value == "1");
					}
					else if (text != null)
					{
						XlsxXf xlsxXf = this._workbook.Styles.CellXfs[int.Parse(text)];
						if (xlsxXf.ApplyNumberFormat && obj != null && obj.ToString() != string.Empty && this.IsDateTimeStyle(xlsxXf.NumFmtId))
						{
							obj = Helpers.ConvertFromOATime(num4);
						}
						else if (xlsxXf.NumFmtId == 49)
						{
							obj = obj.ToString();
						}
					}
					if (num2 - 1 < this._cellsValues.Length)
					{
						this._cellsValues[num2 - 1] = obj;
					}
				}
			}
			if (this._emptyRowCount > 0)
			{
				this._savedCellsValues = this._cellsValues;
				return this.ReadSheetRow(sheet);
			}
			this._depth++;
			return true;
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x000074F0 File Offset: 0x000056F0
		private bool InitializeSheetRead()
		{
			if (this.ResultsCount <= 0)
			{
				return false;
			}
			this.ReadSheetGlobals(this._workbook.Sheets[this._resultIndex]);
			if (this._workbook.Sheets[this._resultIndex].Dimension == null)
			{
				return false;
			}
			this._isFirstRead = false;
			this._depth = 0;
			this._emptyRowCount = 0;
			return true;
		}

		// Token: 0x060001AA RID: 426 RVA: 0x00007559 File Offset: 0x00005759
		private bool IsDateTimeStyle(int styleId)
		{
			return this._defaultDateTimeStyles.Contains(styleId);
		}

		// Token: 0x060001AB RID: 427 RVA: 0x00007568 File Offset: 0x00005768
		public void Initialize(Stream fileStream)
		{
			this._zipWorker = new ZipWorker();
			this._zipWorker.Extract(fileStream);
			if (!this._zipWorker.IsValid)
			{
				this._isValid = false;
				this._exceptionMessage = this._zipWorker.ExceptionMessage;
				this.Close();
				return;
			}
			this.ReadGlobals();
		}

		// Token: 0x060001AC RID: 428 RVA: 0x000075BF File Offset: 0x000057BF
		public DataSet AsDataSet()
		{
			return this.AsDataSet(true);
		}

		// Token: 0x060001AD RID: 429 RVA: 0x000075C8 File Offset: 0x000057C8
		public DataSet AsDataSet(bool convertOADateTime)
		{
			if (!this._isValid)
			{
				return null;
			}
			DataSet dataSet = new DataSet();
			for (int i = 0; i < this._workbook.Sheets.Count; i++)
			{
				DataTable dataTable = new DataTable(this._workbook.Sheets[i].Name);
				this.ReadSheetGlobals(this._workbook.Sheets[i]);
				if (this._workbook.Sheets[i].Dimension != null)
				{
					this._depth = 0;
					this._emptyRowCount = 0;
					if (!this._isFirstRowAsColumnNames)
					{
						for (int j = 0; j < this._workbook.Sheets[i].ColumnsCount; j++)
						{
							dataTable.Columns.Add(null, typeof(object));
						}
					}
					else
					{
						if (!this.ReadSheetRow(this._workbook.Sheets[i]))
						{
							goto IL_18C;
						}
						for (int k = 0; k < this._cellsValues.Length; k++)
						{
							if (this._cellsValues[k] != null && this._cellsValues[k].ToString().Length > 0)
							{
								Helpers.AddColumnHandleDuplicate(dataTable, this._cellsValues[k].ToString());
							}
							else
							{
								Helpers.AddColumnHandleDuplicate(dataTable, "Column" + k);
							}
						}
					}
					dataTable.BeginLoadData();
					while (this.ReadSheetRow(this._workbook.Sheets[i]))
					{
						dataTable.Rows.Add(this._cellsValues);
					}
					if (dataTable.Rows.Count > 0)
					{
						dataSet.Tables.Add(dataTable);
					}
					dataTable.EndLoadData();
				}
				IL_18C:;
			}
			dataSet.AcceptChanges();
			Helpers.FixDataTypes(dataSet);
			return dataSet;
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x060001AE RID: 430 RVA: 0x00007788 File Offset: 0x00005988
		// (set) Token: 0x060001AF RID: 431 RVA: 0x00007790 File Offset: 0x00005990
		public bool IsFirstRowAsColumnNames
		{
			get
			{
				return this._isFirstRowAsColumnNames;
			}
			set
			{
				this._isFirstRowAsColumnNames = value;
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x060001B0 RID: 432 RVA: 0x00007799 File Offset: 0x00005999
		public bool IsValid
		{
			get
			{
				return this._isValid;
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x060001B1 RID: 433 RVA: 0x000077A1 File Offset: 0x000059A1
		public string ExceptionMessage
		{
			get
			{
				return this._exceptionMessage;
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x060001B2 RID: 434 RVA: 0x000077A9 File Offset: 0x000059A9
		public string Name
		{
			get
			{
				if (this._resultIndex < 0 || this._resultIndex >= this.ResultsCount)
				{
					return null;
				}
				return this._workbook.Sheets[this._resultIndex].Name;
			}
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x000077E0 File Offset: 0x000059E0
		public void Close()
		{
			this._isClosed = true;
			if (this._xmlReader != null)
			{
				this._xmlReader.Close();
			}
			if (this._sheetStream != null)
			{
				this._sheetStream.Close();
			}
			if (this._zipWorker != null)
			{
				this._zipWorker.Dispose();
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x060001B4 RID: 436 RVA: 0x0000782D File Offset: 0x00005A2D
		public int Depth
		{
			get
			{
				return this._depth;
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x060001B5 RID: 437 RVA: 0x00007835 File Offset: 0x00005A35
		public int ResultsCount
		{
			get
			{
				if (this._workbook != null)
				{
					return this._workbook.Sheets.Count;
				}
				return -1;
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x060001B6 RID: 438 RVA: 0x00007851 File Offset: 0x00005A51
		public bool IsClosed
		{
			get
			{
				return this._isClosed;
			}
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x00007859 File Offset: 0x00005A59
		public bool NextResult()
		{
			if (this._resultIndex >= this.ResultsCount - 1)
			{
				return false;
			}
			this._resultIndex++;
			this._isFirstRead = true;
			this._savedCellsValues = null;
			return true;
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x0000788A File Offset: 0x00005A8A
		public bool Read()
		{
			return this._isValid && (!this._isFirstRead || this.InitializeSheetRead()) && this.ReadSheetRow(this._workbook.Sheets[this._resultIndex]);
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x060001B9 RID: 441 RVA: 0x000078C4 File Offset: 0x00005AC4
		public int FieldCount
		{
			get
			{
				if (this._resultIndex < 0 || this._resultIndex >= this.ResultsCount)
				{
					return -1;
				}
				return this._workbook.Sheets[this._resultIndex].ColumnsCount;
			}
		}

		// Token: 0x060001BA RID: 442 RVA: 0x000078FA File Offset: 0x00005AFA
		public bool GetBoolean(int i)
		{
			return !this.IsDBNull(i) && bool.Parse(this._cellsValues[i].ToString());
		}

		// Token: 0x060001BB RID: 443 RVA: 0x0000791C File Offset: 0x00005B1C
		public DateTime GetDateTime(int i)
		{
			if (this.IsDBNull(i))
			{
				return DateTime.MinValue;
			}
			DateTime result;
			try
			{
				result = (DateTime)this._cellsValues[i];
			}
			catch (InvalidCastException)
			{
				result = DateTime.MinValue;
			}
			return result;
		}

		// Token: 0x060001BC RID: 444 RVA: 0x00007964 File Offset: 0x00005B64
		public decimal GetDecimal(int i)
		{
			if (this.IsDBNull(i))
			{
				return decimal.MinValue;
			}
			return decimal.Parse(this._cellsValues[i].ToString());
		}

		// Token: 0x060001BD RID: 445 RVA: 0x00007990 File Offset: 0x00005B90
		public double GetDouble(int i)
		{
			if (this.IsDBNull(i))
			{
				return double.MinValue;
			}
			return double.Parse(this._cellsValues[i].ToString());
		}

		// Token: 0x060001BE RID: 446 RVA: 0x000079B7 File Offset: 0x00005BB7
		public float GetFloat(int i)
		{
			if (this.IsDBNull(i))
			{
				return float.MinValue;
			}
			return float.Parse(this._cellsValues[i].ToString());
		}

		// Token: 0x060001BF RID: 447 RVA: 0x000079DA File Offset: 0x00005BDA
		public short GetInt16(int i)
		{
			if (this.IsDBNull(i))
			{
				return short.MinValue;
			}
			return short.Parse(this._cellsValues[i].ToString());
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x000079FD File Offset: 0x00005BFD
		public int GetInt32(int i)
		{
			if (this.IsDBNull(i))
			{
				return int.MinValue;
			}
			return int.Parse(this._cellsValues[i].ToString());
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x00007A20 File Offset: 0x00005C20
		public long GetInt64(int i)
		{
			if (this.IsDBNull(i))
			{
				return long.MinValue;
			}
			return long.Parse(this._cellsValues[i].ToString());
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x00007A47 File Offset: 0x00005C47
		public string GetString(int i)
		{
			if (this.IsDBNull(i))
			{
				return null;
			}
			return this._cellsValues[i].ToString();
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x00007A61 File Offset: 0x00005C61
		public object GetValue(int i)
		{
			return this._cellsValues[i];
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x00007A6B File Offset: 0x00005C6B
		public bool IsDBNull(int i)
		{
			return this._cellsValues[i] == null || DBNull.Value == this._cellsValues[i];
		}

		// Token: 0x170000CE RID: 206
		public object this[int i]
		{
			get
			{
				return this._cellsValues[i];
			}
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x00007A92 File Offset: 0x00005C92
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x00007AA4 File Offset: 0x00005CA4
		private void Dispose(bool disposing)
		{
			if (!this.disposed)
			{
				if (disposing)
				{
					if (this._xmlReader != null)
					{
						((IDisposable)this._xmlReader).Dispose();
					}
					if (this._sheetStream != null)
					{
						this._sheetStream.Dispose();
					}
					if (this._zipWorker != null)
					{
						this._zipWorker.Dispose();
					}
				}
				this._zipWorker = null;
				this._xmlReader = null;
				this._sheetStream = null;
				this._workbook = null;
				this._cellsValues = null;
				this._savedCellsValues = null;
				this.disposed = true;
			}
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x00007B28 File Offset: 0x00005D28
		~ExcelOpenXmlReader()
		{
			this.Dispose(false);
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x00007B58 File Offset: 0x00005D58
		public DataTable GetSchemaTable()
		{
			throw new NotSupportedException();
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x060001CA RID: 458 RVA: 0x00007B5F File Offset: 0x00005D5F
		public int RecordsAffected
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x060001CB RID: 459 RVA: 0x00007B66 File Offset: 0x00005D66
		public byte GetByte(int i)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060001CC RID: 460 RVA: 0x00007B6D File Offset: 0x00005D6D
		public long GetBytes(int i, long fieldOffset, byte[] buffer, int bufferoffset, int length)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060001CD RID: 461 RVA: 0x00007B74 File Offset: 0x00005D74
		public char GetChar(int i)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060001CE RID: 462 RVA: 0x00007B7B File Offset: 0x00005D7B
		public long GetChars(int i, long fieldoffset, char[] buffer, int bufferoffset, int length)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060001CF RID: 463 RVA: 0x00007B82 File Offset: 0x00005D82
		public IDataReader GetData(int i)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x00007B89 File Offset: 0x00005D89
		public string GetDataTypeName(int i)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x00007B90 File Offset: 0x00005D90
		public Type GetFieldType(int i)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x00007B97 File Offset: 0x00005D97
		public Guid GetGuid(int i)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x00007B9E File Offset: 0x00005D9E
		public string GetName(int i)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x00007BA5 File Offset: 0x00005DA5
		public int GetOrdinal(string name)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x00007BAC File Offset: 0x00005DAC
		public int GetValues(object[] values)
		{
			throw new NotSupportedException();
		}

		// Token: 0x170000D0 RID: 208
		public object this[string name]
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x04000171 RID: 369
		private const string COLUMN = "Column";

		// Token: 0x04000172 RID: 370
		private XlsxWorkbook _workbook;

		// Token: 0x04000173 RID: 371
		private bool _isValid;

		// Token: 0x04000174 RID: 372
		private bool _isClosed;

		// Token: 0x04000175 RID: 373
		private bool _isFirstRead;

		// Token: 0x04000176 RID: 374
		private string _exceptionMessage;

		// Token: 0x04000177 RID: 375
		private int _depth;

		// Token: 0x04000178 RID: 376
		private int _resultIndex;

		// Token: 0x04000179 RID: 377
		private int _emptyRowCount;

		// Token: 0x0400017A RID: 378
		private ZipWorker _zipWorker;

		// Token: 0x0400017B RID: 379
		private XmlReader _xmlReader;

		// Token: 0x0400017C RID: 380
		private Stream _sheetStream;

		// Token: 0x0400017D RID: 381
		private object[] _cellsValues;

		// Token: 0x0400017E RID: 382
		private object[] _savedCellsValues;

		// Token: 0x0400017F RID: 383
		private bool disposed;

		// Token: 0x04000180 RID: 384
		private bool _isFirstRowAsColumnNames;

		// Token: 0x04000181 RID: 385
		private string instanceId = Guid.NewGuid().ToString();

		// Token: 0x04000182 RID: 386
		private List<int> _defaultDateTimeStyles;

		// Token: 0x04000183 RID: 387
		private string _namespaceUri;
	}
}
