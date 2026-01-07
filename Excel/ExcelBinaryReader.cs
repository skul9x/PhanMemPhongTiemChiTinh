using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using Excel.Core;
using Excel.Core.BinaryFormat;
using Excel.Exceptions;
using Excel.Log;

namespace Excel
{
	// Token: 0x02000040 RID: 64
	public class ExcelBinaryReader : IExcelDataReader, IDataReader, IDisposable, IDataRecord
	{
		// Token: 0x0600015E RID: 350 RVA: 0x000053B4 File Offset: 0x000035B4
		internal ExcelBinaryReader()
		{
			this.m_encoding = this.m_Default_Encoding;
			this.m_version = 1536;
			this.m_isValid = true;
			this.m_SheetIndex = -1;
			this.m_IsFirstRead = true;
		}

		// Token: 0x0600015F RID: 351 RVA: 0x000053F3 File Offset: 0x000035F3
		internal ExcelBinaryReader(ReadOption readOption) : this()
		{
			this.m_ReadOption = readOption;
		}

		// Token: 0x06000160 RID: 352 RVA: 0x00005402 File Offset: 0x00003602
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06000161 RID: 353 RVA: 0x00005414 File Offset: 0x00003614
		private void Dispose(bool disposing)
		{
			if (!this.disposed)
			{
				if (disposing)
				{
					if (this.m_workbookData != null)
					{
						this.m_workbookData.Dispose();
					}
					if (this.m_sheets != null)
					{
						this.m_sheets.Clear();
					}
				}
				this.m_workbookData = null;
				this.m_sheets = null;
				this.m_stream = null;
				this.m_globals = null;
				this.m_encoding = null;
				this.m_hdr = null;
				this.disposed = true;
			}
		}

		// Token: 0x06000162 RID: 354 RVA: 0x00005484 File Offset: 0x00003684
		~ExcelBinaryReader()
		{
			this.Dispose(false);
		}

		// Token: 0x06000163 RID: 355 RVA: 0x000054B4 File Offset: 0x000036B4
		private int findFirstDataCellOffset(int startOffset)
		{
			XlsBiffRecord xlsBiffRecord = this.m_stream.ReadAt(startOffset);
			while (!(xlsBiffRecord is XlsBiffDbCell))
			{
				if (this.m_stream.Position >= this.m_stream.Size)
				{
					return -1;
				}
				if (xlsBiffRecord is XlsBiffEOF)
				{
					return -1;
				}
				xlsBiffRecord = this.m_stream.Read();
			}
			XlsBiffDbCell xlsBiffDbCell = (XlsBiffDbCell)xlsBiffRecord;
			int num = xlsBiffDbCell.RowAddress;
			XlsBiffRow xlsBiffRow;
			do
			{
				xlsBiffRow = (this.m_stream.ReadAt(num) as XlsBiffRow);
				if (xlsBiffRow == null)
				{
					break;
				}
				num += xlsBiffRow.Size;
			}
			while (xlsBiffRow != null);
			return num;
		}

		// Token: 0x06000164 RID: 356 RVA: 0x0000553C File Offset: 0x0000373C
		private void readWorkBookGlobals()
		{
			try
			{
				this.m_hdr = XlsHeader.ReadHeader(this.m_file);
			}
			catch (HeaderException ex)
			{
				this.fail(ex.Message);
				return;
			}
			catch (FormatException ex2)
			{
				this.fail(ex2.Message);
				return;
			}
			XlsRootDirectory xlsRootDirectory = new XlsRootDirectory(this.m_hdr);
			XlsDirectoryEntry xlsDirectoryEntry = xlsRootDirectory.FindEntry("Workbook") ?? xlsRootDirectory.FindEntry("Book");
			if (xlsDirectoryEntry == null)
			{
				this.fail("Error: Neither stream 'Workbook' nor 'Book' was found in file.");
			}
			else
			{
				if (xlsDirectoryEntry.EntryType != STGTY.STGTY_STREAM)
				{
					this.fail("Error: Workbook directory entry is not a Stream.");
					return;
				}
				this.m_stream = new XlsBiffStream(this.m_hdr, xlsDirectoryEntry.StreamFirstSector, xlsDirectoryEntry.IsEntryMiniStream, xlsRootDirectory, this);
				this.m_globals = new XlsWorkbookGlobals();
				this.m_stream.Seek(0, SeekOrigin.Begin);
				XlsBiffRecord xlsBiffRecord = this.m_stream.Read();
				XlsBiffBOF xlsBiffBOF = xlsBiffRecord as XlsBiffBOF;
				if (xlsBiffBOF == null || xlsBiffBOF.Type != BIFFTYPE.WorkbookGlobals)
				{
					this.fail("Error reading Workbook Globals - Stream has invalid data.");
					return;
				}
				bool flag = false;
				this.m_version = xlsBiffBOF.Version;
				this.m_sheets = new List<XlsWorksheet>();
				while ((xlsBiffRecord = this.m_stream.Read()) != null)
				{
					BIFFRECORDTYPE id = xlsBiffRecord.ID;
					if (id <= BIFFRECORDTYPE.COUNTRY)
					{
						if (id <= BIFFRECORDTYPE.FONT)
						{
							if (id <= BIFFRECORDTYPE.PASSWORD)
							{
								if (id == BIFFRECORDTYPE.EOF)
								{
									if (this.m_globals.SST != null)
									{
										this.m_globals.SST.ReadStrings();
									}
									return;
								}
								switch (id)
								{
								case BIFFRECORDTYPE.PROTECT:
								case BIFFRECORDTYPE.PASSWORD:
									continue;
								default:
									continue;
								}
							}
							else
							{
								if (id == BIFFRECORDTYPE.FORMAT_V23)
								{
									XlsBiffFormatString xlsBiffFormatString = (XlsBiffFormatString)xlsBiffRecord;
									xlsBiffFormatString.UseEncoding = this.m_encoding;
									this.m_globals.Formats.Add((ushort)this.m_globals.Formats.Count, xlsBiffFormatString);
									continue;
								}
								if (id != BIFFRECORDTYPE.FONT)
								{
									continue;
								}
							}
						}
						else if (id <= BIFFRECORDTYPE.XF_V2)
						{
							if (id != BIFFRECORDTYPE.CONTINUE)
							{
								switch (id)
								{
								case BIFFRECORDTYPE.CODEPAGE:
									this.m_globals.CodePage = (XlsBiffSimpleValueRecord)xlsBiffRecord;
									try
									{
										this.m_encoding = Encoding.GetEncoding((int)this.m_globals.CodePage.Value);
										continue;
									}
									catch (ArgumentException)
									{
										continue;
									}
									break;
								case BIFFRECORDTYPE.XF_V2:
									goto IL_3C0;
								default:
									continue;
								}
							}
							else
							{
								if (flag)
								{
									XlsBiffContinue fragment = (XlsBiffContinue)xlsBiffRecord;
									this.m_globals.SST.Append(fragment);
									continue;
								}
								continue;
							}
						}
						else if (id != BIFFRECORDTYPE.BOUNDSHEET)
						{
							if (id != BIFFRECORDTYPE.COUNTRY)
							{
								continue;
							}
							this.m_globals.Country = xlsBiffRecord;
							continue;
						}
						else
						{
							XlsBiffBoundSheet xlsBiffBoundSheet = (XlsBiffBoundSheet)xlsBiffRecord;
							if (xlsBiffBoundSheet.Type == XlsBiffBoundSheet.SheetType.Worksheet)
							{
								xlsBiffBoundSheet.IsV8 = this.isV8();
								xlsBiffBoundSheet.UseEncoding = this.m_encoding;
								LogManager.Log<ExcelBinaryReader>(this).Debug("BOUNDSHEET IsV8={0}", new object[]
								{
									xlsBiffBoundSheet.IsV8
								});
								this.m_sheets.Add(new XlsWorksheet(this.m_globals.Sheets.Count, xlsBiffBoundSheet));
								this.m_globals.Sheets.Add(xlsBiffBoundSheet);
								continue;
							}
							continue;
						}
					}
					else if (id <= BIFFRECORDTYPE.EXTSST)
					{
						if (id <= BIFFRECORDTYPE.INTERFACEHDR)
						{
							if (id == BIFFRECORDTYPE.MMS)
							{
								this.m_globals.MMS = xlsBiffRecord;
								continue;
							}
							switch (id)
							{
							case BIFFRECORDTYPE.XF:
								goto IL_3C0;
							case BIFFRECORDTYPE.INTERFACEHDR:
								this.m_globals.InterfaceHdr = (XlsBiffInterfaceHdr)xlsBiffRecord;
								continue;
							default:
								continue;
							}
						}
						else
						{
							if (id == BIFFRECORDTYPE.SST)
							{
								this.m_globals.SST = (XlsBiffSST)xlsBiffRecord;
								flag = true;
								continue;
							}
							if (id != BIFFRECORDTYPE.EXTSST)
							{
								continue;
							}
							this.m_globals.ExtSST = xlsBiffRecord;
							flag = false;
							continue;
						}
					}
					else if (id <= BIFFRECORDTYPE.FONT_V34)
					{
						if (id == BIFFRECORDTYPE.PROT4REVPASSWORD)
						{
							continue;
						}
						if (id != BIFFRECORDTYPE.FONT_V34)
						{
							continue;
						}
					}
					else
					{
						if (id == BIFFRECORDTYPE.XF_V3)
						{
							goto IL_3C0;
						}
						if (id == BIFFRECORDTYPE.FORMAT)
						{
							XlsBiffFormatString xlsBiffFormatString2 = (XlsBiffFormatString)xlsBiffRecord;
							this.m_globals.Formats.Add(xlsBiffFormatString2.Index, xlsBiffFormatString2);
							continue;
						}
						if (id != BIFFRECORDTYPE.XF_V4)
						{
							continue;
						}
						goto IL_3C0;
					}
					this.m_globals.Fonts.Add(xlsBiffRecord);
					continue;
					IL_3C0:
					this.m_globals.ExtendedFormats.Add(xlsBiffRecord);
				}
				return;
			}
		}

		// Token: 0x06000165 RID: 357 RVA: 0x000059C0 File Offset: 0x00003BC0
		private bool readWorkSheetGlobals(XlsWorksheet sheet, out XlsBiffIndex idx, out XlsBiffRow row)
		{
			idx = null;
			row = null;
			this.m_stream.Seek((int)sheet.DataOffset, SeekOrigin.Begin);
			XlsBiffBOF xlsBiffBOF = this.m_stream.Read() as XlsBiffBOF;
			if (xlsBiffBOF == null || xlsBiffBOF.Type != BIFFTYPE.Worksheet)
			{
				return false;
			}
			XlsBiffRecord xlsBiffRecord = this.m_stream.Read();
			if (xlsBiffRecord == null)
			{
				return false;
			}
			if (xlsBiffRecord is XlsBiffIndex)
			{
				idx = (xlsBiffRecord as XlsBiffIndex);
			}
			else if (xlsBiffRecord is XlsBiffUncalced)
			{
				idx = (this.m_stream.Read() as XlsBiffIndex);
			}
			if (idx != null)
			{
				idx.IsV8 = this.isV8();
				LogManager.Log<ExcelBinaryReader>(this).Debug("INDEX IsV8={0}", new object[]
				{
					idx.IsV8
				});
			}
			XlsBiffDimensions xlsBiffDimensions = null;
			XlsBiffRecord xlsBiffRecord2;
			for (;;)
			{
				xlsBiffRecord2 = this.m_stream.Read();
				if (xlsBiffRecord2.ID == BIFFRECORDTYPE.DIMENSIONS)
				{
					break;
				}
				if (xlsBiffRecord2 == null || xlsBiffRecord2.ID == BIFFRECORDTYPE.ROW)
				{
					goto IL_E4;
				}
			}
			xlsBiffDimensions = (XlsBiffDimensions)xlsBiffRecord2;
			IL_E4:
			if (xlsBiffRecord2.ID == BIFFRECORDTYPE.ROW)
			{
				row = (XlsBiffRow)xlsBiffRecord2;
			}
			XlsBiffRow xlsBiffRow = null;
			while (xlsBiffRow == null && this.m_stream.Position < this.m_stream.Size)
			{
				XlsBiffRecord xlsBiffRecord3 = this.m_stream.Read();
				LogManager.Log<ExcelBinaryReader>(this).Debug("finding rowRecord offset {0}, rec: {1}", new object[]
				{
					xlsBiffRecord3.Offset,
					xlsBiffRecord3.ID
				});
				if (xlsBiffRecord3 is XlsBiffEOF)
				{
					break;
				}
				xlsBiffRow = (xlsBiffRecord3 as XlsBiffRow);
			}
			if (xlsBiffRow != null)
			{
				LogManager.Log<ExcelBinaryReader>(this).Debug("Got row {0}, rec: id={1},rowindex={2}, rowColumnStart={3}, rowColumnEnd={4}", new object[]
				{
					xlsBiffRow.Offset,
					xlsBiffRow.ID,
					xlsBiffRow.RowIndex,
					xlsBiffRow.FirstDefinedColumn,
					xlsBiffRow.LastDefinedColumn
				});
			}
			row = xlsBiffRow;
			if (xlsBiffDimensions != null)
			{
				xlsBiffDimensions.IsV8 = this.isV8();
				LogManager.Log<ExcelBinaryReader>(this).Debug("dims IsV8={0}", new object[]
				{
					xlsBiffDimensions.IsV8
				});
				this.m_maxCol = (int)(xlsBiffDimensions.LastColumn - 1);
				if (this.m_maxCol <= 0 && xlsBiffRow != null)
				{
					this.m_maxCol = (int)xlsBiffRow.LastDefinedColumn;
				}
				this.m_maxRow = (int)xlsBiffDimensions.LastRow;
				sheet.Dimensions = xlsBiffDimensions;
			}
			else
			{
				this.m_maxCol = 256;
				this.m_maxRow = (int)idx.LastExistingRow;
			}
			if (idx != null && idx.LastExistingRow <= idx.FirstExistingRow)
			{
				return false;
			}
			if (row == null)
			{
				return false;
			}
			this.m_depth = 0;
			return true;
		}

		// Token: 0x06000166 RID: 358 RVA: 0x00005C64 File Offset: 0x00003E64
		private void DumpBiffRecords()
		{
			int position = this.m_stream.Position;
			XlsBiffRecord xlsBiffRecord;
			do
			{
				xlsBiffRecord = this.m_stream.Read();
				LogManager.Log<ExcelBinaryReader>(this).Debug(xlsBiffRecord.ID.ToString(), new object[0]);
			}
			while (xlsBiffRecord != null && this.m_stream.Position < this.m_stream.Size);
			this.m_stream.Seek(position, SeekOrigin.Begin);
		}

		// Token: 0x06000167 RID: 359 RVA: 0x00005CD4 File Offset: 0x00003ED4
		private bool readWorkSheetRow()
		{
			this.m_cellsValues = new object[this.m_maxCol];
			while (this.m_cellOffset < this.m_stream.Size)
			{
				XlsBiffRecord xlsBiffRecord = this.m_stream.ReadAt(this.m_cellOffset);
				this.m_cellOffset += xlsBiffRecord.Size;
				if (xlsBiffRecord is XlsBiffDbCell)
				{
					break;
				}
				if (xlsBiffRecord is XlsBiffEOF)
				{
					return false;
				}
				XlsBiffBlankCell xlsBiffBlankCell = xlsBiffRecord as XlsBiffBlankCell;
				if (xlsBiffBlankCell != null && (int)xlsBiffBlankCell.ColumnIndex < this.m_maxCol)
				{
					if ((int)xlsBiffBlankCell.RowIndex != this.m_depth)
					{
						this.m_cellOffset -= xlsBiffRecord.Size;
						break;
					}
					this.pushCellValue(xlsBiffBlankCell);
				}
			}
			this.m_depth++;
			return this.m_depth < this.m_maxRow;
		}

		// Token: 0x06000168 RID: 360 RVA: 0x00005DA0 File Offset: 0x00003FA0
		private DataTable readWholeWorkSheet(XlsWorksheet sheet)
		{
			XlsBiffIndex xlsBiffIndex;
			if (!this.readWorkSheetGlobals(sheet, out xlsBiffIndex, out this.m_currentRowRecord))
			{
				return null;
			}
			DataTable dataTable = new DataTable(sheet.Name);
			bool triggerCreateColumns = true;
			if (xlsBiffIndex != null)
			{
				this.readWholeWorkSheetWithIndex(xlsBiffIndex, triggerCreateColumns, dataTable);
			}
			else
			{
				this.readWholeWorkSheetNoIndex(triggerCreateColumns, dataTable);
			}
			dataTable.EndLoadData();
			return dataTable;
		}

		// Token: 0x06000169 RID: 361 RVA: 0x00005DEC File Offset: 0x00003FEC
		private void readWholeWorkSheetWithIndex(XlsBiffIndex idx, bool triggerCreateColumns, DataTable table)
		{
			this.m_dbCellAddrs = idx.DbCellAddresses;
			for (int i = 0; i < this.m_dbCellAddrs.Length; i++)
			{
				if (this.m_depth == this.m_maxRow)
				{
					return;
				}
				this.m_cellOffset = this.findFirstDataCellOffset((int)this.m_dbCellAddrs[i]);
				if (this.m_cellOffset < 0)
				{
					return;
				}
				if (triggerCreateColumns)
				{
					if ((this._isFirstRowAsColumnNames && this.readWorkSheetRow()) || (this._isFirstRowAsColumnNames && this.m_maxRow == 1))
					{
						for (int j = 0; j < this.m_maxCol; j++)
						{
							if (this.m_cellsValues[j] != null && this.m_cellsValues[j].ToString().Length > 0)
							{
								Helpers.AddColumnHandleDuplicate(table, this.m_cellsValues[j].ToString());
							}
							else
							{
								Helpers.AddColumnHandleDuplicate(table, "Column" + j);
							}
						}
					}
					else
					{
						for (int k = 0; k < this.m_maxCol; k++)
						{
							table.Columns.Add(null, typeof(object));
						}
					}
					triggerCreateColumns = false;
					table.BeginLoadData();
				}
				while (this.readWorkSheetRow())
				{
					table.Rows.Add(this.m_cellsValues);
				}
				if (this.m_depth > 0 && (!this._isFirstRowAsColumnNames || this.m_maxRow != 1))
				{
					table.Rows.Add(this.m_cellsValues);
				}
			}
		}

		// Token: 0x0600016A RID: 362 RVA: 0x00005F48 File Offset: 0x00004148
		private void readWholeWorkSheetNoIndex(bool triggerCreateColumns, DataTable table)
		{
			while (this.Read() && this.m_depth != this.m_maxRow)
			{
				bool flag = false;
				if (triggerCreateColumns)
				{
					if (this._isFirstRowAsColumnNames || (this._isFirstRowAsColumnNames && this.m_maxRow == 1))
					{
						for (int i = 0; i < this.m_maxCol; i++)
						{
							if (this.m_cellsValues[i] != null && this.m_cellsValues[i].ToString().Length > 0)
							{
								Helpers.AddColumnHandleDuplicate(table, this.m_cellsValues[i].ToString());
							}
							else
							{
								Helpers.AddColumnHandleDuplicate(table, "Column" + i);
							}
						}
					}
					else
					{
						for (int j = 0; j < this.m_maxCol; j++)
						{
							table.Columns.Add(null, typeof(object));
						}
					}
					triggerCreateColumns = false;
					flag = true;
					table.BeginLoadData();
				}
				if (!flag && this.m_depth > 0 && (!this._isFirstRowAsColumnNames || this.m_maxRow != 1))
				{
					table.Rows.Add(this.m_cellsValues);
				}
			}
			if (this.m_depth > 0 && (!this._isFirstRowAsColumnNames || this.m_maxRow != 1))
			{
				table.Rows.Add(this.m_cellsValues);
			}
		}

		// Token: 0x0600016B RID: 363 RVA: 0x00006084 File Offset: 0x00004284
		private void pushCellValue(XlsBiffBlankCell cell)
		{
			LogManager.Log<ExcelBinaryReader>(this).Debug("pushCellValue {0}", new object[]
			{
				cell.ID
			});
			BIFFRECORDTYPE id = cell.ID;
			double value;
			if (id <= BIFFRECORDTYPE.RSTRING)
			{
				switch (id)
				{
				case BIFFRECORDTYPE.BLANK_OLD:
					return;
				case BIFFRECORDTYPE.INTEGER_OLD:
					break;
				case BIFFRECORDTYPE.NUMBER_OLD:
					goto IL_143;
				case BIFFRECORDTYPE.LABEL_OLD:
					goto IL_19E;
				case BIFFRECORDTYPE.BOOLERR_OLD:
					if (cell.ReadByte(8) == 0)
					{
						this.m_cellsValues[(int)cell.ColumnIndex] = (cell.ReadByte(7) != 0);
						return;
					}
					return;
				case BIFFRECORDTYPE.FORMULA_OLD:
					goto IL_302;
				default:
					switch (id)
					{
					case BIFFRECORDTYPE.MULRK:
					{
						XlsBiffMulRKCell xlsBiffMulRKCell = (XlsBiffMulRKCell)cell;
						for (ushort num = cell.ColumnIndex; num <= xlsBiffMulRKCell.LastColumnIndex; num += 1)
						{
							value = xlsBiffMulRKCell.GetValue(num);
							LogManager.Log<ExcelBinaryReader>(this).Debug("VALUE[{1}]: {0}", new object[]
							{
								value,
								num
							});
							this.m_cellsValues[(int)num] = ((!this.ConvertOaDate) ? value : this.tryConvertOADateTime(value, xlsBiffMulRKCell.GetXF(num)));
						}
						return;
					}
					case BIFFRECORDTYPE.MULBLANK:
						return;
					default:
						if (id != BIFFRECORDTYPE.RSTRING)
						{
							return;
						}
						goto IL_19E;
					}
					break;
				}
			}
			else if (id <= BIFFRECORDTYPE.BOOLERR)
			{
				if (id == BIFFRECORDTYPE.LABELSST)
				{
					string @string = this.m_globals.SST.GetString(((XlsBiffLabelSSTCell)cell).SSTIndex);
					LogManager.Log<ExcelBinaryReader>(this).Debug("VALUE: {0}", new object[]
					{
						@string
					});
					this.m_cellsValues[(int)cell.ColumnIndex] = @string;
					return;
				}
				switch (id)
				{
				case BIFFRECORDTYPE.BLANK:
					return;
				case BIFFRECORDTYPE.INTEGER:
					break;
				case BIFFRECORDTYPE.NUMBER:
					goto IL_143;
				case BIFFRECORDTYPE.LABEL:
					goto IL_19E;
				case BIFFRECORDTYPE.BOOLERR:
					if (cell.ReadByte(7) == 0)
					{
						this.m_cellsValues[(int)cell.ColumnIndex] = (cell.ReadByte(6) != 0);
						return;
					}
					return;
				default:
					return;
				}
			}
			else
			{
				if (id == BIFFRECORDTYPE.RK)
				{
					value = ((XlsBiffRKCell)cell).Value;
					this.m_cellsValues[(int)cell.ColumnIndex] = ((!this.ConvertOaDate) ? value : this.tryConvertOADateTime(value, cell.XFormat));
					LogManager.Log<ExcelBinaryReader>(this).Debug("VALUE: {0}", new object[]
					{
						value
					});
					return;
				}
				if (id != BIFFRECORDTYPE.FORMULA)
				{
					return;
				}
				goto IL_302;
			}
			this.m_cellsValues[(int)cell.ColumnIndex] = ((XlsBiffIntegerCell)cell).Value;
			return;
			IL_143:
			value = ((XlsBiffNumberCell)cell).Value;
			this.m_cellsValues[(int)cell.ColumnIndex] = ((!this.ConvertOaDate) ? value : this.tryConvertOADateTime(value, cell.XFormat));
			LogManager.Log<ExcelBinaryReader>(this).Debug("VALUE: {0}", new object[]
			{
				value
			});
			return;
			IL_19E:
			this.m_cellsValues[(int)cell.ColumnIndex] = ((XlsBiffLabelCell)cell).Value;
			LogManager.Log<ExcelBinaryReader>(this).Debug("VALUE: {0}", new object[]
			{
				this.m_cellsValues[(int)cell.ColumnIndex]
			});
			return;
			IL_302:
			object value2 = ((XlsBiffFormulaCell)cell).Value;
			if (value2 != null && value2 is FORMULAERROR)
			{
				return;
			}
			this.m_cellsValues[(int)cell.ColumnIndex] = ((!this.ConvertOaDate) ? value2 : this.tryConvertOADateTime(value2, cell.XFormat));
		}

		// Token: 0x0600016C RID: 364 RVA: 0x000063D8 File Offset: 0x000045D8
		private bool moveToNextRecord()
		{
			if (this.m_noIndex)
			{
				LogManager.Log<ExcelBinaryReader>(this).Debug("No index", new object[0]);
				return this.moveToNextRecordNoIndex();
			}
			if (this.m_dbCellAddrs == null || this.m_dbCellAddrsIndex == this.m_dbCellAddrs.Length || this.m_depth == this.m_maxRow)
			{
				return false;
			}
			this.m_canRead = this.readWorkSheetRow();
			if (!this.m_canRead && this.m_depth > 0)
			{
				this.m_canRead = true;
			}
			if (!this.m_canRead && this.m_dbCellAddrsIndex < this.m_dbCellAddrs.Length - 1)
			{
				this.m_dbCellAddrsIndex++;
				this.m_cellOffset = this.findFirstDataCellOffset((int)this.m_dbCellAddrs[this.m_dbCellAddrsIndex]);
				if (this.m_cellOffset < 0)
				{
					return false;
				}
				this.m_canRead = this.readWorkSheetRow();
			}
			return this.m_canRead;
		}

		// Token: 0x0600016D RID: 365 RVA: 0x000064B4 File Offset: 0x000046B4
		private bool moveToNextRecordNoIndex()
		{
			XlsBiffRow xlsBiffRow = this.m_currentRowRecord;
			if (xlsBiffRow == null)
			{
				return false;
			}
			if ((int)xlsBiffRow.RowIndex < this.m_depth)
			{
				this.m_stream.Seek(xlsBiffRow.Offset + xlsBiffRow.Size, SeekOrigin.Begin);
				while (this.m_stream.Position < this.m_stream.Size)
				{
					XlsBiffRecord xlsBiffRecord = this.m_stream.Read();
					if (xlsBiffRecord is XlsBiffEOF)
					{
						return false;
					}
					xlsBiffRow = (xlsBiffRecord as XlsBiffRow);
					if (xlsBiffRow != null && (int)xlsBiffRow.RowIndex >= this.m_depth)
					{
						goto IL_7B;
					}
				}
				return false;
			}
			IL_7B:
			this.m_currentRowRecord = xlsBiffRow;
			XlsBiffBlankCell xlsBiffBlankCell = null;
			while (this.m_stream.Position < this.m_stream.Size)
			{
				XlsBiffRecord xlsBiffRecord2 = this.m_stream.Read();
				if (xlsBiffRecord2 is XlsBiffEOF)
				{
					return false;
				}
				if (xlsBiffRecord2.IsCell)
				{
					XlsBiffBlankCell xlsBiffBlankCell2 = xlsBiffRecord2 as XlsBiffBlankCell;
					if (xlsBiffBlankCell2 != null && xlsBiffBlankCell2.RowIndex == this.m_currentRowRecord.RowIndex)
					{
						xlsBiffBlankCell = xlsBiffBlankCell2;
					}
				}
				if (xlsBiffBlankCell != null)
				{
					this.m_cellOffset = xlsBiffBlankCell.Offset;
					this.m_canRead = this.readWorkSheetRow();
					return this.m_canRead;
				}
			}
			return false;
		}

		// Token: 0x0600016E RID: 366 RVA: 0x000065C4 File Offset: 0x000047C4
		private void initializeSheetRead()
		{
			if (this.m_SheetIndex == this.ResultsCount)
			{
				return;
			}
			this.m_dbCellAddrs = null;
			this.m_IsFirstRead = false;
			if (this.m_SheetIndex == -1)
			{
				this.m_SheetIndex = 0;
			}
			XlsBiffIndex xlsBiffIndex;
			if (!this.readWorkSheetGlobals(this.m_sheets[this.m_SheetIndex], out xlsBiffIndex, out this.m_currentRowRecord))
			{
				this.m_SheetIndex++;
				this.initializeSheetRead();
				return;
			}
			if (xlsBiffIndex == null)
			{
				this.m_noIndex = true;
				return;
			}
			this.m_dbCellAddrs = xlsBiffIndex.DbCellAddresses;
			this.m_dbCellAddrsIndex = 0;
			this.m_cellOffset = this.findFirstDataCellOffset((int)this.m_dbCellAddrs[this.m_dbCellAddrsIndex]);
			if (this.m_cellOffset < 0)
			{
				this.fail("Badly formed binary file. Has INDEX but no DBCELL");
			}
		}

		// Token: 0x0600016F RID: 367 RVA: 0x00006680 File Offset: 0x00004880
		private void fail(string message)
		{
			this.m_exceptionMessage = message;
			this.m_isValid = false;
			this.m_file.Close();
			this.m_isClosed = true;
			this.m_workbookData = null;
			this.m_sheets = null;
			this.m_stream = null;
			this.m_globals = null;
			this.m_encoding = null;
			this.m_hdr = null;
		}

		// Token: 0x06000170 RID: 368 RVA: 0x000066D8 File Offset: 0x000048D8
		private object tryConvertOADateTime(double value, ushort XFormat)
		{
			ushort key;
			if (XFormat >= 0 && (int)XFormat < this.m_globals.ExtendedFormats.Count)
			{
				XlsBiffRecord xlsBiffRecord = this.m_globals.ExtendedFormats[(int)XFormat];
				BIFFRECORDTYPE id = xlsBiffRecord.ID;
				if (id != BIFFRECORDTYPE.XF_V2)
				{
					if (id != BIFFRECORDTYPE.XF_V3)
					{
						if (id != BIFFRECORDTYPE.XF_V4)
						{
							if ((xlsBiffRecord.ReadByte(this.m_globals.Sheets[this.m_globals.Sheets.Count - 1].IsV8 ? 9 : 7) & 4) == 0)
							{
								return value;
							}
							key = xlsBiffRecord.ReadUInt16(2);
						}
						else
						{
							if ((xlsBiffRecord.ReadByte(5) & 4) == 0)
							{
								return value;
							}
							key = (ushort)xlsBiffRecord.ReadByte(1);
						}
					}
					else
					{
						if ((xlsBiffRecord.ReadByte(3) & 4) == 0)
						{
							return value;
						}
						key = (ushort)xlsBiffRecord.ReadByte(1);
					}
				}
				else
				{
					key = (ushort)(xlsBiffRecord.ReadByte(2) & 63);
				}
			}
			else
			{
				key = XFormat;
			}
			switch (key)
			{
			case 0:
			case 1:
			case 2:
			case 3:
			case 4:
			case 5:
			case 6:
			case 7:
			case 8:
			case 9:
			case 10:
			case 11:
			case 12:
			case 13:
			case 37:
			case 38:
			case 39:
			case 40:
			case 41:
			case 42:
			case 43:
			case 44:
			case 48:
				return value;
			case 14:
			case 15:
			case 16:
			case 17:
			case 18:
			case 19:
			case 20:
			case 21:
			case 22:
			case 45:
			case 46:
			case 47:
				return Helpers.ConvertFromOATime(value);
			case 49:
				return value.ToString();
			}
			XlsBiffFormatString xlsBiffFormatString;
			if (this.m_globals.Formats.TryGetValue(key, out xlsBiffFormatString))
			{
				string value2 = xlsBiffFormatString.Value;
				FormatReader formatReader = new FormatReader
				{
					FormatString = value2
				};
				if (formatReader.IsDateFormatString())
				{
					return Helpers.ConvertFromOATime(value);
				}
			}
			return value;
		}

		// Token: 0x06000171 RID: 369 RVA: 0x000068FC File Offset: 0x00004AFC
		private object tryConvertOADateTime(object value, ushort XFormat)
		{
			double value2;
			if (double.TryParse(value.ToString(), out value2))
			{
				return this.tryConvertOADateTime(value2, XFormat);
			}
			return value;
		}

		// Token: 0x06000172 RID: 370 RVA: 0x00006922 File Offset: 0x00004B22
		public bool isV8()
		{
			return this.m_version >= 1536;
		}

		// Token: 0x06000173 RID: 371 RVA: 0x00006934 File Offset: 0x00004B34
		public void Initialize(Stream fileStream)
		{
			this.m_file = fileStream;
			this.readWorkBookGlobals();
			this.m_SheetIndex = 0;
		}

		// Token: 0x06000174 RID: 372 RVA: 0x0000694A File Offset: 0x00004B4A
		public DataSet AsDataSet()
		{
			return this.AsDataSet(false);
		}

		// Token: 0x06000175 RID: 373 RVA: 0x00006954 File Offset: 0x00004B54
		public DataSet AsDataSet(bool convertOADateTime)
		{
			if (!this.m_isValid)
			{
				return null;
			}
			if (this.m_isClosed)
			{
				return this.m_workbookData;
			}
			this.ConvertOaDate = convertOADateTime;
			this.m_workbookData = new DataSet();
			for (int i = 0; i < this.ResultsCount; i++)
			{
				DataTable dataTable = this.readWholeWorkSheet(this.m_sheets[i]);
				if (dataTable != null)
				{
					this.m_workbookData.Tables.Add(dataTable);
				}
			}
			this.m_file.Close();
			this.m_isClosed = true;
			this.m_workbookData.AcceptChanges();
			Helpers.FixDataTypes(this.m_workbookData);
			return this.m_workbookData;
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000176 RID: 374 RVA: 0x000069F2 File Offset: 0x00004BF2
		public string ExceptionMessage
		{
			get
			{
				return this.m_exceptionMessage;
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000177 RID: 375 RVA: 0x000069FA File Offset: 0x00004BFA
		public string Name
		{
			get
			{
				if (this.m_sheets != null && this.m_sheets.Count > 0)
				{
					return this.m_sheets[this.m_SheetIndex].Name;
				}
				return null;
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06000178 RID: 376 RVA: 0x00006A2A File Offset: 0x00004C2A
		public bool IsValid
		{
			get
			{
				return this.m_isValid;
			}
		}

		// Token: 0x06000179 RID: 377 RVA: 0x00006A32 File Offset: 0x00004C32
		public void Close()
		{
			this.m_file.Close();
			this.m_isClosed = true;
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x0600017A RID: 378 RVA: 0x00006A46 File Offset: 0x00004C46
		public int Depth
		{
			get
			{
				return this.m_depth;
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x0600017B RID: 379 RVA: 0x00006A4E File Offset: 0x00004C4E
		public int ResultsCount
		{
			get
			{
				return this.m_globals.Sheets.Count;
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x0600017C RID: 380 RVA: 0x00006A60 File Offset: 0x00004C60
		public bool IsClosed
		{
			get
			{
				return this.m_isClosed;
			}
		}

		// Token: 0x0600017D RID: 381 RVA: 0x00006A68 File Offset: 0x00004C68
		public bool NextResult()
		{
			if (this.m_SheetIndex >= this.ResultsCount - 1)
			{
				return false;
			}
			this.m_SheetIndex++;
			this.m_IsFirstRead = true;
			return true;
		}

		// Token: 0x0600017E RID: 382 RVA: 0x00006A92 File Offset: 0x00004C92
		public bool Read()
		{
			if (!this.m_isValid)
			{
				return false;
			}
			if (this.m_IsFirstRead)
			{
				this.initializeSheetRead();
			}
			return this.moveToNextRecord();
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x0600017F RID: 383 RVA: 0x00006AB2 File Offset: 0x00004CB2
		public int FieldCount
		{
			get
			{
				return this.m_maxCol;
			}
		}

		// Token: 0x06000180 RID: 384 RVA: 0x00006ABA File Offset: 0x00004CBA
		public bool GetBoolean(int i)
		{
			return !this.IsDBNull(i) && bool.Parse(this.m_cellsValues[i].ToString());
		}

		// Token: 0x06000181 RID: 385 RVA: 0x00006ADC File Offset: 0x00004CDC
		public DateTime GetDateTime(int i)
		{
			if (this.IsDBNull(i))
			{
				return DateTime.MinValue;
			}
			object obj = this.m_cellsValues[i];
			if (obj is DateTime)
			{
				return (DateTime)obj;
			}
			string s = obj.ToString();
			double d;
			try
			{
				d = double.Parse(s);
			}
			catch (FormatException)
			{
				return DateTime.Parse(s);
			}
			return DateTime.FromOADate(d);
		}

		// Token: 0x06000182 RID: 386 RVA: 0x00006B44 File Offset: 0x00004D44
		public decimal GetDecimal(int i)
		{
			if (this.IsDBNull(i))
			{
				return decimal.MinValue;
			}
			return decimal.Parse(this.m_cellsValues[i].ToString());
		}

		// Token: 0x06000183 RID: 387 RVA: 0x00006B70 File Offset: 0x00004D70
		public double GetDouble(int i)
		{
			if (this.IsDBNull(i))
			{
				return double.MinValue;
			}
			return double.Parse(this.m_cellsValues[i].ToString());
		}

		// Token: 0x06000184 RID: 388 RVA: 0x00006B97 File Offset: 0x00004D97
		public float GetFloat(int i)
		{
			if (this.IsDBNull(i))
			{
				return float.MinValue;
			}
			return float.Parse(this.m_cellsValues[i].ToString());
		}

		// Token: 0x06000185 RID: 389 RVA: 0x00006BBA File Offset: 0x00004DBA
		public short GetInt16(int i)
		{
			if (this.IsDBNull(i))
			{
				return short.MinValue;
			}
			return short.Parse(this.m_cellsValues[i].ToString());
		}

		// Token: 0x06000186 RID: 390 RVA: 0x00006BDD File Offset: 0x00004DDD
		public int GetInt32(int i)
		{
			if (this.IsDBNull(i))
			{
				return int.MinValue;
			}
			return int.Parse(this.m_cellsValues[i].ToString());
		}

		// Token: 0x06000187 RID: 391 RVA: 0x00006C00 File Offset: 0x00004E00
		public long GetInt64(int i)
		{
			if (this.IsDBNull(i))
			{
				return long.MinValue;
			}
			return long.Parse(this.m_cellsValues[i].ToString());
		}

		// Token: 0x06000188 RID: 392 RVA: 0x00006C27 File Offset: 0x00004E27
		public string GetString(int i)
		{
			if (this.IsDBNull(i))
			{
				return null;
			}
			return this.m_cellsValues[i].ToString();
		}

		// Token: 0x06000189 RID: 393 RVA: 0x00006C41 File Offset: 0x00004E41
		public object GetValue(int i)
		{
			return this.m_cellsValues[i];
		}

		// Token: 0x0600018A RID: 394 RVA: 0x00006C4B File Offset: 0x00004E4B
		public bool IsDBNull(int i)
		{
			return this.m_cellsValues[i] == null || DBNull.Value == this.m_cellsValues[i];
		}

		// Token: 0x170000C0 RID: 192
		public object this[int i]
		{
			get
			{
				return this.m_cellsValues[i];
			}
		}

		// Token: 0x0600018C RID: 396 RVA: 0x00006C72 File Offset: 0x00004E72
		public DataTable GetSchemaTable()
		{
			throw new NotSupportedException();
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x0600018D RID: 397 RVA: 0x00006C79 File Offset: 0x00004E79
		public int RecordsAffected
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x0600018E RID: 398 RVA: 0x00006C80 File Offset: 0x00004E80
		public byte GetByte(int i)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600018F RID: 399 RVA: 0x00006C87 File Offset: 0x00004E87
		public long GetBytes(int i, long fieldOffset, byte[] buffer, int bufferoffset, int length)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000190 RID: 400 RVA: 0x00006C8E File Offset: 0x00004E8E
		public char GetChar(int i)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000191 RID: 401 RVA: 0x00006C95 File Offset: 0x00004E95
		public long GetChars(int i, long fieldoffset, char[] buffer, int bufferoffset, int length)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000192 RID: 402 RVA: 0x00006C9C File Offset: 0x00004E9C
		public IDataReader GetData(int i)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000193 RID: 403 RVA: 0x00006CA3 File Offset: 0x00004EA3
		public string GetDataTypeName(int i)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000194 RID: 404 RVA: 0x00006CAA File Offset: 0x00004EAA
		public Type GetFieldType(int i)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000195 RID: 405 RVA: 0x00006CB1 File Offset: 0x00004EB1
		public Guid GetGuid(int i)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000196 RID: 406 RVA: 0x00006CB8 File Offset: 0x00004EB8
		public string GetName(int i)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000197 RID: 407 RVA: 0x00006CBF File Offset: 0x00004EBF
		public int GetOrdinal(string name)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000198 RID: 408 RVA: 0x00006CC6 File Offset: 0x00004EC6
		public int GetValues(object[] values)
		{
			throw new NotSupportedException();
		}

		// Token: 0x170000C2 RID: 194
		public object this[string name]
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x0600019A RID: 410 RVA: 0x00006CD4 File Offset: 0x00004ED4
		// (set) Token: 0x0600019B RID: 411 RVA: 0x00006CDC File Offset: 0x00004EDC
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

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x0600019C RID: 412 RVA: 0x00006CE5 File Offset: 0x00004EE5
		// (set) Token: 0x0600019D RID: 413 RVA: 0x00006CED File Offset: 0x00004EED
		public bool ConvertOaDate
		{
			get
			{
				return this.m_ConvertOADate;
			}
			set
			{
				this.m_ConvertOADate = value;
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x0600019E RID: 414 RVA: 0x00006CF6 File Offset: 0x00004EF6
		public ReadOption ReadOption
		{
			get
			{
				return this.m_ReadOption;
			}
		}

		// Token: 0x0400014F RID: 335
		private const string WORKBOOK = "Workbook";

		// Token: 0x04000150 RID: 336
		private const string BOOK = "Book";

		// Token: 0x04000151 RID: 337
		private const string COLUMN = "Column";

		// Token: 0x04000152 RID: 338
		private Stream m_file;

		// Token: 0x04000153 RID: 339
		private XlsHeader m_hdr;

		// Token: 0x04000154 RID: 340
		private List<XlsWorksheet> m_sheets;

		// Token: 0x04000155 RID: 341
		private XlsBiffStream m_stream;

		// Token: 0x04000156 RID: 342
		private DataSet m_workbookData;

		// Token: 0x04000157 RID: 343
		private XlsWorkbookGlobals m_globals;

		// Token: 0x04000158 RID: 344
		private ushort m_version;

		// Token: 0x04000159 RID: 345
		private bool m_ConvertOADate;

		// Token: 0x0400015A RID: 346
		private Encoding m_encoding;

		// Token: 0x0400015B RID: 347
		private bool m_isValid;

		// Token: 0x0400015C RID: 348
		private bool m_isClosed;

		// Token: 0x0400015D RID: 349
		private readonly Encoding m_Default_Encoding = Encoding.UTF8;

		// Token: 0x0400015E RID: 350
		private string m_exceptionMessage;

		// Token: 0x0400015F RID: 351
		private object[] m_cellsValues;

		// Token: 0x04000160 RID: 352
		private uint[] m_dbCellAddrs;

		// Token: 0x04000161 RID: 353
		private int m_dbCellAddrsIndex;

		// Token: 0x04000162 RID: 354
		private bool m_canRead;

		// Token: 0x04000163 RID: 355
		private int m_SheetIndex;

		// Token: 0x04000164 RID: 356
		private int m_depth;

		// Token: 0x04000165 RID: 357
		private int m_cellOffset;

		// Token: 0x04000166 RID: 358
		private int m_maxCol;

		// Token: 0x04000167 RID: 359
		private int m_maxRow;

		// Token: 0x04000168 RID: 360
		private bool m_noIndex;

		// Token: 0x04000169 RID: 361
		private XlsBiffRow m_currentRowRecord;

		// Token: 0x0400016A RID: 362
		private readonly ReadOption m_ReadOption;

		// Token: 0x0400016B RID: 363
		private bool m_IsFirstRead;

		// Token: 0x0400016C RID: 364
		private bool _isFirstRowAsColumnNames;

		// Token: 0x0400016D RID: 365
		private bool disposed;
	}
}
