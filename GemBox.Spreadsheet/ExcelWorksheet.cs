using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Threading;

namespace GemBox.Spreadsheet
{
	// Token: 0x0200011D RID: 285
	public sealed class ExcelWorksheet
	{
		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000900 RID: 2304 RVA: 0x0003E007 File Offset: 0x0003D007
		internal bool HasDataValidations
		{
			get
			{
				return this.o != null && this.o.Count > 0 && !this.o.a();
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000901 RID: 2305 RVA: 0x0003E02F File Offset: 0x0003D02F
		// (set) Token: 0x06000902 RID: 2306 RVA: 0x0003E04A File Offset: 0x0003D04A
		public DataValidationCollection DataValidations
		{
			get
			{
				if (this.o == null)
				{
					this.o = new DataValidationCollection();
				}
				return this.o;
			}
			internal set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.o = value;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000903 RID: 2307 RVA: 0x0003E061 File Offset: 0x0003D061
		public ExcelPictureCollection Pictures
		{
			get
			{
				return this.q;
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000904 RID: 2308 RVA: 0x0003E069 File Offset: 0x0003D069
		public NamedRangeCollection NamedRanges
		{
			get
			{
				if (this.w == null)
				{
					this.w = new NamedRangeCollection(this);
				}
				return this.w;
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000905 RID: 2309 RVA: 0x0003E085 File Offset: 0x0003D085
		public SpreadsheetHyperlinkCollection Hyperlinks
		{
			get
			{
				return this.y;
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000906 RID: 2310 RVA: 0x0003E08D File Offset: 0x0003D08D
		// (set) Token: 0x06000907 RID: 2311 RVA: 0x0003E095 File Offset: 0x0003D095
		public string Name
		{
			get
			{
				return this.b;
			}
			set
			{
				this.a.a(value);
				this.b = value;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000908 RID: 2312 RVA: 0x0003E0AA File Offset: 0x0003D0AA
		public ExcelRowCollection Rows
		{
			get
			{
				return this.e;
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000909 RID: 2313 RVA: 0x0003E0B2 File Offset: 0x0003D0B2
		public ExcelColumnCollection Columns
		{
			get
			{
				return this.f;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600090A RID: 2314 RVA: 0x0003E0BA File Offset: 0x0003D0BA
		public CellRange Cells
		{
			get
			{
				if (this.h == null)
				{
					this.h = new CellRange(this);
				}
				return this.h;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600090B RID: 2315 RVA: 0x0003E0D6 File Offset: 0x0003D0D6
		// (set) Token: 0x0600090C RID: 2316 RVA: 0x0003E0DE File Offset: 0x0003D0DE
		public bool Protected
		{
			get
			{
				return this.c;
			}
			set
			{
				this.c = value;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600090D RID: 2317 RVA: 0x0003E0E7 File Offset: 0x0003D0E7
		// (set) Token: 0x0600090E RID: 2318 RVA: 0x0003E0F4 File Offset: 0x0003D0F4
		[Obsolete("Use ExcelWorksheet.ProtectionSettings.PasswordHash instead.")]
		public int PasswordHash
		{
			get
			{
				return this.ProtectionSettings.PasswordHash;
			}
			set
			{
				this.ProtectionSettings.PasswordHash = value;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x0600090F RID: 2319 RVA: 0x0003E102 File Offset: 0x0003D102
		public WorksheetProtection ProtectionSettings
		{
			get
			{
				if (this.d == null)
				{
					this.d = new WorksheetProtection();
				}
				return this.d;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000910 RID: 2320 RVA: 0x0003E11D File Offset: 0x0003D11D
		// (set) Token: 0x06000911 RID: 2321 RVA: 0x0003E125 File Offset: 0x0003D125
		public SheetVisibility Visibility
		{
			get
			{
				return this.ac;
			}
			set
			{
				this.ac = value;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000912 RID: 2322 RVA: 0x0003E12E File Offset: 0x0003D12E
		// (set) Token: 0x06000913 RID: 2323 RVA: 0x0003E136 File Offset: 0x0003D136
		public int DefaultColumnWidth
		{
			get
			{
				return this.g;
			}
			set
			{
				this.g = value;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000914 RID: 2324 RVA: 0x0003E13F File Offset: 0x0003D13F
		// (set) Token: 0x06000915 RID: 2325 RVA: 0x0003E147 File Offset: 0x0003D147
		internal int DefaultRowHeight
		{
			get
			{
				return this.n;
			}
			set
			{
				this.n = value;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000916 RID: 2326 RVA: 0x0003E150 File Offset: 0x0003D150
		public HorizontalPageBreakCollection HorizontalPageBreaks
		{
			get
			{
				return this.r;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000917 RID: 2327 RVA: 0x0003E158 File Offset: 0x0003D158
		public VerticalPageBreakCollection VerticalPageBreaks
		{
			get
			{
				return this.s;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000918 RID: 2328 RVA: 0x0003E160 File Offset: 0x0003D160
		internal ExcelWorksheetCollection Parent
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000919 RID: 2329 RVA: 0x0003E168 File Offset: 0x0003D168
		internal ExcelFile ParentExcelFile
		{
			get
			{
				return this.Parent.Parent;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x0600091A RID: 2330 RVA: 0x0003E175 File Offset: 0x0003D175
		// (set) Token: 0x0600091B RID: 2331 RVA: 0x0003E17D File Offset: 0x0003D17D
		internal cs MergedRanges
		{
			get
			{
				return this.i;
			}
			set
			{
				this.i = value;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x0600091C RID: 2332 RVA: 0x0003E186 File Offset: 0x0003D186
		internal bool HasShape
		{
			get
			{
				return this.Shapes.c() > 0;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x0600091D RID: 2333 RVA: 0x0003E196 File Offset: 0x0003D196
		internal at Shapes
		{
			get
			{
				return this.p;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x0600091E RID: 2334 RVA: 0x0003E19E File Offset: 0x0003D19E
		public ExcelPrintOptions PrintOptions
		{
			get
			{
				return this.x;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x0600091F RID: 2335 RVA: 0x0003E1A6 File Offset: 0x0003D1A6
		public ExcelViewOptions ViewOptions
		{
			get
			{
				return this.v;
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000920 RID: 2336 RVA: 0x0003E1AE File Offset: 0x0003D1AE
		// (set) Token: 0x06000921 RID: 2337 RVA: 0x0003E1C9 File Offset: 0x0003D1C9
		public SheetHeaderFooter HeadersFooters
		{
			get
			{
				if (this.ab == null)
				{
					this.ab = new SheetHeaderFooter();
				}
				return this.ab;
			}
			set
			{
				this.ab = value;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000922 RID: 2338 RVA: 0x0003E1D2 File Offset: 0x0003D1D2
		public bool HasHeadersFooters
		{
			get
			{
				return this.ab != null;
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000923 RID: 2339 RVA: 0x0003E1E0 File Offset: 0x0003D1E0
		// (set) Token: 0x06000924 RID: 2340 RVA: 0x0003E1E8 File Offset: 0x0003D1E8
		public WorksheetPanes Panes
		{
			get
			{
				return this.ad;
			}
			set
			{
				this.ad = value;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000925 RID: 2341 RVA: 0x0003E1F1 File Offset: 0x0003D1F1
		public bool HasSplitOrFreezePanes
		{
			get
			{
				return this.ad != null;
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000926 RID: 2342 RVA: 0x0003E1FF File Offset: 0x0003D1FF
		// (set) Token: 0x06000927 RID: 2343 RVA: 0x0003E228 File Offset: 0x0003D228
		internal fa WSBoolOpt
		{
			get
			{
				this.aa = (fa)cj.a((ushort)this.aa, 256, this.x.FitToPage);
				return this.aa;
			}
			set
			{
				this.aa = value;
				this.x.FitToPage = cj.a((ushort)value, 256);
			}
		}

		// Token: 0x06000928 RID: 2344 RVA: 0x0003E248 File Offset: 0x0003D248
		internal ExcelWorksheet(string A_0, ExcelWorksheetCollection A_1)
		{
			this.a = A_1;
			this.b = A_0;
			this.e = new ExcelRowCollection(this);
			this.f = new ExcelColumnCollection(this);
			this.i = new cs(this);
			this.q = new ExcelPictureCollection(this);
			this.p = new at(this);
			this.r = new HorizontalPageBreakCollection();
			this.s = new VerticalPageBreakCollection();
			this.v = new ExcelViewOptions(this);
			this.x = new ExcelPrintOptions();
			this.y = new SpreadsheetHyperlinkCollection(this);
		}

		// Token: 0x06000929 RID: 2345 RVA: 0x0003E31C File Offset: 0x0003D31C
		internal ExcelWorksheet(string A_0, ExcelWorksheetCollection A_1, ExcelWorksheet A_2)
		{
			this.a = A_1;
			this.b = A_0;
			this.c = A_2.c;
			this.g = A_2.g;
			this.j = A_2.j;
			this.k = A_2.k;
			this.l = A_2.l;
			this.m = A_2.m;
			this.DefaultRowHeight = A_2.DefaultRowHeight;
			this.p = new at(this, A_2.Shapes);
			this.q = new ExcelPictureCollection(this, A_2.Pictures);
			this.y = new SpreadsheetHyperlinkCollection(this, A_2.Hyperlinks);
			this.e = new ExcelRowCollection(this, A_2.e);
			this.f = new ExcelColumnCollection(this, A_2.f);
			this.i = new cs(this, A_2.i);
			this.r = new HorizontalPageBreakCollection(A_2.r);
			this.s = new VerticalPageBreakCollection(A_2.s);
			if (A_2.t != null)
			{
				this.t = new du(A_2.t);
			}
			this.u = (A_2.u & ~(WorksheetWindowOptions.SheetSelected | WorksheetWindowOptions.SheetVisible));
			this.v = new ExcelViewOptions(this);
			this.x = new ExcelPrintOptions(A_2.PrintOptions);
			this.w = new NamedRangeCollection(this, A_2.NamedRanges);
			this.x = new ExcelPrintOptions(A_2.PrintOptions);
			if (A_2.d != null)
			{
				this.d = new WorksheetProtection(A_2.d);
			}
			this.z = A_2.z;
			cz cz = this.z as cz;
			if (cz != null && cz.b > 0)
			{
				cz.b++;
			}
			this.WSBoolOpt = A_2.WSBoolOpt;
			this.ab = A_2.ab;
			this.ac = A_2.ac;
			if (A_2.ad != null)
			{
				this.ad = new WorksheetPanes(A_2.ad);
			}
			if (A_2.HasDataValidations)
			{
				this.o = new DataValidationCollection(A_2.DataValidations, this);
			}
		}

		// Token: 0x0600092A RID: 2346 RVA: 0x0003E569 File Offset: 0x0003D569
		public void Delete()
		{
			this.a.b(this);
		}

		// Token: 0x0600092B RID: 2347 RVA: 0x0003E577 File Offset: 0x0003D577
		public ExcelWorksheet InsertEmpty(string worksheetName)
		{
			return this.a.a(worksheetName, this.a.c(this));
		}

		// Token: 0x0600092C RID: 2348 RVA: 0x0003E591 File Offset: 0x0003D591
		public ExcelWorksheet InsertCopy(string destinationWorksheetName, ExcelWorksheet sourceWorksheet)
		{
			return this.a.a(destinationWorksheetName, this.a.c(this), sourceWorksheet);
		}

		// Token: 0x0600092D RID: 2349 RVA: 0x0003E5AC File Offset: 0x0003D5AC
		public int InsertDataTable(DataTable dataTable, string startCell, bool columnHeaders)
		{
			int startRow;
			int startColumn;
			CellRange.PositionToRowColumn(startCell, out startRow, out startColumn);
			return this.InsertDataTable(dataTable, startRow, startColumn, columnHeaders);
		}

		// Token: 0x0600092E RID: 2350 RVA: 0x0003E5D0 File Offset: 0x0003D5D0
		public int InsertDataTable(DataTable dataTable, int startRow, int startColumn, bool columnHeaders)
		{
			int num = 0;
			if (columnHeaders)
			{
				for (int i = 0; i < dataTable.Columns.Count; i++)
				{
					this.Cells[startRow, startColumn + i].Value = dataTable.Columns[i].ColumnName;
				}
				num++;
			}
			int j;
			for (j = 0; j < dataTable.Rows.Count; j++)
			{
				for (int i = 0; i < dataTable.Columns.Count; i++)
				{
					this.Cells[startRow + num + j, startColumn + i].Value = dataTable.Rows[j][i];
				}
			}
			return j + num;
		}

		// Token: 0x0600092F RID: 2351 RVA: 0x0003E67C File Offset: 0x0003D67C
		public void ExtractToDataTable(DataTable dataTable, int numberOfRows, ExtractDataOptions options, ExcelRow startRow, ExcelColumn startColumn)
		{
			DataColumnMappingCollection dataColumnMappingCollection = new DataColumnMappingCollection();
			if (startColumn.Index + dataTable.Columns.Count > 16384)
			{
				throw new SpreadsheetException("Maximum nuber of columns is " + 16384.ToString() + ".");
			}
			int i = 0;
			int num = startColumn.Index;
			while (i < dataTable.Columns.Count)
			{
				dataColumnMappingCollection.Add(ExcelColumnCollection.ColumnIndexToName(num), dataTable.Columns[i].ColumnName);
				i++;
				num++;
			}
			this.ExtractToDataTable(dataTable, numberOfRows, options, dataColumnMappingCollection, startRow);
		}

		// Token: 0x06000930 RID: 2352 RVA: 0x0003E718 File Offset: 0x0003D718
		[Obsolete("Use ExcelWorksheet.CreateDataTable() instead.")]
		public DataTable ExtractUsedRangeToDataTable(ExtractDataOptions options)
		{
			DataTable dataTable = new DataTable();
			CellRange usedCellRange = this.GetUsedCellRange(true);
			int width = usedCellRange.Width;
			int height = usedCellRange.Height;
			for (int i = 0; i < width; i++)
			{
				dataTable.Columns.Add("Column" + i, typeof(object));
			}
			this.ExtractToDataTable(dataTable, height, options, this.Rows[usedCellRange.FirstRowIndex], this.Columns[usedCellRange.FirstColumnIndex]);
			return dataTable;
		}

		// Token: 0x06000931 RID: 2353 RVA: 0x0003E7A4 File Offset: 0x0003D7A4
		public void ExtractToDataTable(DataTable dataTable, int numberOfRows, ExtractDataOptions options, DataColumnMappingCollection dataColumnMappingCollection, ExcelRow startRow)
		{
			this.a(dataTable, numberOfRows, options, dataColumnMappingCollection, startRow, null);
		}

		// Token: 0x06000932 RID: 2354 RVA: 0x0003E7B4 File Offset: 0x0003D7B4
		private void a(DataTable A_0, int A_1, ExtractDataOptions A_2, DataColumnMappingCollection A_3, ExcelRow A_4, ExcelWorksheet.b A_5)
		{
			int[] array = new int[A_3.Count];
			if ((long)A_4.Index + (long)A_1 > 1048576L)
			{
				throw new SpreadsheetException("Maximum number of rows exceeded. Maximum number of rows is " + 1048576.ToString() + ".");
			}
			int i = 0;
			foreach (object obj in A_3)
			{
				DataColumnMapping dataColumnMapping = (DataColumnMapping)obj;
				array[i++] = ExcelColumnCollection.ColumnNameToIndex(dataColumnMapping.SourceColumn);
			}
			for (int j = A_4.Index; j < A_4.Index + A_1; j++)
			{
				bool flag = false;
				bool flag2 = false;
				DataRow dataRow = A_0.NewRow();
				int num = 0;
				for (i = 0; i < A_3.Count; i++)
				{
					DataColumnMapping dataColumnMapping2 = A_3[i];
					object obj2 = DBNull.Value;
					if (j < this.e.Count)
					{
						ExcelCellCollection allocatedCells = this.e[j].AllocatedCells;
						if (array[i] < allocatedCells.Count)
						{
							obj2 = allocatedCells[array[i]].Value;
						}
					}
					Type dataType = A_0.Columns[dataColumnMapping2.DataSetColumn].DataType;
					bool flag3;
					if (A_5 == null)
					{
						flag3 = ExcelWorksheet.a(dataType, obj2);
					}
					else
					{
						flag3 = true;
						obj2 = A_5(obj2, dataType);
					}
					if (flag3)
					{
						if (obj2 == null)
						{
							obj2 = DBNull.Value;
						}
						if (obj2 == DBNull.Value)
						{
							num++;
						}
						try
						{
							dataRow[dataColumnMapping2.DataSetColumn] = obj2;
						}
						catch (InvalidCastException)
						{
							flag3 = false;
						}
					}
					if (!flag3)
					{
						ExtractDataDelegateEventArgs extractDataDelegateEventArgs = this.a(dataColumnMapping2, this.Rows[j], A_0, obj2);
						if (extractDataDelegateEventArgs.Action == ExtractDataEventAction.Continue)
						{
							try
							{
								dataRow[dataColumnMapping2.DataSetColumn] = extractDataDelegateEventArgs.DataTableValue;
								goto IL_1F3;
							}
							catch (InvalidCastException a_)
							{
								ExcelWorksheet.a(j, array[i], a_);
								goto IL_1F3;
							}
						}
						if (extractDataDelegateEventArgs.Action == ExtractDataEventAction.ThrowException)
						{
							ExcelWorksheet.a(j, array[i], null);
						}
						else
						{
							if (extractDataDelegateEventArgs.Action == ExtractDataEventAction.StopReading)
							{
								flag2 = true;
								break;
							}
							if (extractDataDelegateEventArgs.Action == ExtractDataEventAction.SkipRow)
							{
								flag = true;
								break;
							}
						}
					}
					IL_1F3:;
				}
				if (flag2)
				{
					return;
				}
				if (!flag)
				{
					if (num == A_0.Columns.Count)
					{
						if ((A_2 & ExtractDataOptions.StopAtFirstEmptyRow) != ExtractDataOptions.None)
						{
							return;
						}
						if ((A_2 & ExtractDataOptions.SkipEmptyRows) != ExtractDataOptions.None)
						{
							goto IL_234;
						}
					}
					A_0.Rows.Add(dataRow);
				}
				IL_234:;
			}
		}

		// Token: 0x06000933 RID: 2355 RVA: 0x0003EA30 File Offset: 0x0003DA30
		public DataTable CreateDataTable(ColumnTypeResolution resolution)
		{
			return this.CreateDataTable(this.GetUsedCellRange(true), resolution, ExtractDataOptions.None, false);
		}

		// Token: 0x06000934 RID: 2356 RVA: 0x0003EA44 File Offset: 0x0003DA44
		public DataTable CreateDataTable(CellRange range, ColumnTypeResolution resolution, ExtractDataOptions options, bool useFirstRowForColumnNames)
		{
			if (range == null)
			{
				return new DataTable(this.Name);
			}
			ExcelColumn[] array = new ExcelColumn[range.LastColumnIndex - range.FirstColumnIndex + 1];
			int i = range.FirstColumnIndex;
			int num = 0;
			while (i <= range.LastColumnIndex)
			{
				array[num] = this.Columns[i];
				i++;
				num++;
			}
			return this.CreateDataTable(resolution, this.Rows[range.FirstRowIndex], range.LastRowIndex - range.FirstRowIndex + 1, options, useFirstRowForColumnNames, array);
		}

		// Token: 0x06000935 RID: 2357 RVA: 0x0003EACB File Offset: 0x0003DACB
		public DataTable CreateDataTable(ColumnTypeResolution resolution, ExcelRow startRow, int numberOfRows, ExtractDataOptions options, IEnumerable<ExcelColumn> columns)
		{
			return this.CreateDataTable(resolution, startRow, numberOfRows, options, false, columns);
		}

		// Token: 0x06000936 RID: 2358 RVA: 0x0003EADB File Offset: 0x0003DADB
		public DataTable CreateDataTable(ColumnTypeResolution resolution, ExcelRow startRow, int numberOfRows, ExtractDataOptions options, bool useFirstRowForColumnNames, IEnumerable<ExcelColumn> columns)
		{
			return this.CreateDataTable(resolution, startRow, numberOfRows, options, useFirstRowForColumnNames, cj.ToArray<ExcelColumn>(columns));
		}

		// Token: 0x06000937 RID: 2359 RVA: 0x0003EAF1 File Offset: 0x0003DAF1
		public DataTable CreateDataTable(ColumnTypeResolution resolution, ExcelRow startRow, int numberOfRows, ExtractDataOptions options, params ExcelColumn[] columns)
		{
			return this.CreateDataTable(resolution, startRow, numberOfRows, options, false, columns);
		}

		// Token: 0x06000938 RID: 2360 RVA: 0x0003EB04 File Offset: 0x0003DB04
		public DataTable CreateDataTable(ColumnTypeResolution resolution, ExcelRow startRow, int numberOfRows, ExtractDataOptions options, bool useFirstRowForColumnNames, params ExcelColumn[] columns)
		{
			ExcelWorksheet.a a = new ExcelWorksheet.a();
			a.a = resolution;
			if (startRow == null)
			{
				throw new ArgumentNullException("startRow");
			}
			if (columns == null)
			{
				throw new ArgumentNullException("columns");
			}
			DataTable dataTable = this.a(a.a, startRow, numberOfRows, useFirstRowForColumnNames, columns);
			int num = useFirstRowForColumnNames ? 1 : 0;
			DataColumnMappingCollection dataColumnMappingCollection = new DataColumnMappingCollection();
			for (int i = 0; i < dataTable.Columns.Count; i++)
			{
				dataColumnMappingCollection.Add(ExcelColumnCollection.ColumnIndexToName(columns[i].Index), dataTable.Columns[i].ColumnName);
			}
			this.a(dataTable, numberOfRows - num, options, dataColumnMappingCollection, this.Rows[startRow.Index + num], new ExcelWorksheet.b(a.a));
			return dataTable;
		}

		// Token: 0x06000939 RID: 2361 RVA: 0x0003EBCC File Offset: 0x0003DBCC
		private DataTable a(ColumnTypeResolution A_0, ExcelRow A_1, int A_2, bool A_3, ExcelColumn[] A_4)
		{
			DataTable dataTable = new DataTable(this.Name);
			int num = A_3 ? 1 : 0;
			Dictionary<string, int> dictionary = new Dictionary<string, int>(A_4.Length);
			foreach (ExcelColumn excelColumn in A_4)
			{
				if (excelColumn == null)
				{
					throw new ArgumentException("Column can't be null.");
				}
				string text;
				if (A_3)
				{
					text = (excelColumn.Cells[A_1.Index].Value ?? ExcelColumnCollection.ColumnIndexToName(excelColumn.Index)).ToString();
					int num2;
					if (dictionary.TryGetValue(text, out num2))
					{
						num2 = (dictionary[text] = num2 + 1);
						object obj = text;
						text = string.Concat(new object[]
						{
							obj,
							" (",
							num2,
							")"
						});
					}
					else
					{
						dictionary.Add(text, 1);
					}
				}
				else
				{
					text = ExcelColumnCollection.ColumnIndexToName(excelColumn.Index);
				}
				int firstRow = A_1.Index + num;
				Type type = (A_2 - num <= 0) ? typeof(string) : ExcelWorksheet.a(A_0, this.Cells.GetSubrangeAbsolute(firstRow, excelColumn.Index, A_1.Index + A_2 - 1, excelColumn.Index));
				dataTable.Columns.Add(text, type);
			}
			return dataTable;
		}

		// Token: 0x0600093A RID: 2362 RVA: 0x0003ED20 File Offset: 0x0003DD20
		private static Type a(ColumnTypeResolution A_0, CellRange A_1)
		{
			switch (A_0)
			{
			case ColumnTypeResolution.Object:
				return typeof(object);
			case ColumnTypeResolution.StringInvariantCulture:
			case ColumnTypeResolution.StringCurrentCulture:
				return typeof(string);
			default:
			{
				Type type = null;
				CellRangeEnumerator readEnumerator = A_1.GetReadEnumerator();
				while (readEnumerator.MoveNext() && type != typeof(object) && (A_0 == ColumnTypeResolution.Auto || type != typeof(string)))
				{
					type = ExcelWorksheet.b(type, readEnumerator.Current.Value);
				}
				if (A_0 == ColumnTypeResolution.Auto)
				{
					return type ?? typeof(object);
				}
				if (type != null && type != typeof(object))
				{
					return type;
				}
				return typeof(string);
			}
			}
		}

		// Token: 0x0600093B RID: 2363 RVA: 0x0003EDCC File Offset: 0x0003DDCC
		private static Type b(Type A_0, object A_1)
		{
			if (A_1 == null)
			{
				return A_0;
			}
			Type type = A_1.GetType();
			if (A_0 == type)
			{
				return A_0;
			}
			switch (Convert.GetTypeCode(A_1))
			{
			case TypeCode.Boolean:
				if (A_0 == null)
				{
					return typeof(bool);
				}
				break;
			case TypeCode.SByte:
			case TypeCode.Byte:
			case TypeCode.Int16:
			case TypeCode.UInt16:
			case TypeCode.Int32:
				if (A_0 == null || A_0 == typeof(int))
				{
					return typeof(int);
				}
				if (A_0 == typeof(double))
				{
					return typeof(double);
				}
				break;
			case TypeCode.UInt32:
			case TypeCode.Int64:
			case TypeCode.Single:
			case TypeCode.Double:
				if (A_0 == null || A_0 == typeof(int) || A_0 == typeof(double))
				{
					return typeof(double);
				}
				break;
			case TypeCode.DateTime:
				if (A_0 == null)
				{
					return typeof(DateTime);
				}
				break;
			case TypeCode.String:
				if (A_0 == null)
				{
					return typeof(string);
				}
				break;
			}
			return typeof(object);
		}

		// Token: 0x0600093C RID: 2364 RVA: 0x0003EED0 File Offset: 0x0003DED0
		private static void a(int A_0, int A_1, Exception A_2)
		{
			throw new SpreadsheetException(string.Concat(new object[]
			{
				"Invalid data value when extracting to DataTable at SourceRowIndex: ",
				A_0,
				", and SourceColumnIndex: ",
				A_1,
				"."
			}), A_2);
		}

		// Token: 0x0600093D RID: 2365 RVA: 0x0003EF1C File Offset: 0x0003DF1C
		internal static bool a(Type A_0, object A_1)
		{
			if (A_1 == null || A_1 == DBNull.Value)
			{
				return true;
			}
			Type type = A_1.GetType();
			if (A_0 == type)
			{
				return true;
			}
			if (type.IsSubclassOf(A_0))
			{
				return true;
			}
			if (cj.a(A_0) && cj.a(type))
			{
				double num = 0.0;
				double num2 = 0.0;
				cj.a(A_0, out num, out num2);
				double num3 = Convert.ToDouble(A_1);
				return num3 == Math.Floor(num3) && num3 <= num2 && num3 >= num;
			}
			return false;
		}

		// Token: 0x0600093E RID: 2366 RVA: 0x0003EFA0 File Offset: 0x0003DFA0
		internal ExtractDataDelegateEventArgs a(DataColumnMapping A_0, ExcelRow A_1, DataTable A_2, object A_3)
		{
			ExtractDataDelegateEventArgs result = new ExtractDataDelegateEventArgs(ExtractDataError.WrongType, A_0, A_1, A_2, A_2.Rows.Count, A_3, null, ExtractDataEventAction.ThrowException);
			if (this.ae != null)
			{
				this.ae(null, result);
			}
			return result;
		}

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x0600093F RID: 2367 RVA: 0x0003EFDC File Offset: 0x0003DFDC
		// (remove) Token: 0x06000940 RID: 2368 RVA: 0x0003F014 File Offset: 0x0003E014
		public event ExcelWorksheet.ExtractDataEventHandler ExtractDataEvent
		{
			add
			{
				ExcelWorksheet.ExtractDataEventHandler extractDataEventHandler = this.ae;
				ExcelWorksheet.ExtractDataEventHandler extractDataEventHandler2;
				do
				{
					extractDataEventHandler2 = extractDataEventHandler;
					ExcelWorksheet.ExtractDataEventHandler value2 = (ExcelWorksheet.ExtractDataEventHandler)Delegate.Combine(extractDataEventHandler2, value);
					extractDataEventHandler = Interlocked.CompareExchange<ExcelWorksheet.ExtractDataEventHandler>(ref this.ae, value2, extractDataEventHandler2);
				}
				while (extractDataEventHandler != extractDataEventHandler2);
			}
			remove
			{
				ExcelWorksheet.ExtractDataEventHandler extractDataEventHandler = this.ae;
				ExcelWorksheet.ExtractDataEventHandler extractDataEventHandler2;
				do
				{
					extractDataEventHandler2 = extractDataEventHandler;
					ExcelWorksheet.ExtractDataEventHandler value2 = (ExcelWorksheet.ExtractDataEventHandler)Delegate.Remove(extractDataEventHandler2, value);
					extractDataEventHandler = Interlocked.CompareExchange<ExcelWorksheet.ExtractDataEventHandler>(ref this.ae, value2, extractDataEventHandler2);
				}
				while (extractDataEventHandler != extractDataEventHandler2);
			}
		}

		// Token: 0x06000941 RID: 2369 RVA: 0x0003F049 File Offset: 0x0003E049
		[Obsolete("This method is obsolete. Use an overload of this method that accepts argument ignoreCellsWithoutValue.")]
		public CellRange GetUsedCellRange()
		{
			return this.a();
		}

		// Token: 0x06000942 RID: 2370 RVA: 0x0003F054 File Offset: 0x0003E054
		private CellRange a()
		{
			int num = 0;
			foreach (ExcelRow excelRow in this.Rows)
			{
				if (excelRow.AllocatedCells.Count > num)
				{
					num = excelRow.AllocatedCells.Count;
				}
			}
			if (num <= 0)
			{
				return null;
			}
			return new CellRange(this, 0, 0, this.Rows.Count - 1, num - 1);
		}

		// Token: 0x06000943 RID: 2371 RVA: 0x0003F0D4 File Offset: 0x0003E0D4
		public CellRange GetUsedCellRange(bool ignoreCellsWithoutValue)
		{
			CellRange cellRange = this.a();
			if (!ignoreCellsWithoutValue || cellRange == null)
			{
				return cellRange;
			}
			ExcelRowCollection rows = this.Rows;
			int num = -1;
			int num2 = -1;
			int num3 = -1;
			int num4 = -1;
			int num5 = 0;
			while (num5 < rows.Count && num == -1)
			{
				ExcelCellCollection allocatedCells = rows[num5].AllocatedCells;
				for (int i = 0; i < allocatedCells.Count; i++)
				{
					if (allocatedCells[i].Value != null)
					{
						num = num5;
						break;
					}
				}
				num5++;
			}
			if (num == -1)
			{
				return null;
			}
			int num6 = 0;
			while (num6 <= cellRange.LastColumnIndex && num2 == -1)
			{
				for (int j = num; j < rows.Count; j++)
				{
					ExcelRow excelRow = rows[j];
					if (excelRow.AllocatedCells.Count > num6 && excelRow.AllocatedCells[num6].Value != null)
					{
						num2 = num6;
						break;
					}
				}
				num6++;
			}
			int num7 = rows.Count - 1;
			while (num7 >= num && num3 == -1)
			{
				ExcelCellCollection allocatedCells2 = rows[num7].AllocatedCells;
				for (int k = allocatedCells2.Count - 1; k >= num2; k--)
				{
					if (allocatedCells2[k].Value != null)
					{
						num3 = num7;
						break;
					}
				}
				num7--;
			}
			int num8 = cellRange.LastColumnIndex;
			while (num8 >= num2 && num4 == -1)
			{
				for (int l = num; l <= num3; l++)
				{
					ExcelRow excelRow2 = rows[l];
					if (excelRow2.AllocatedCells.Count > num8 && excelRow2.AllocatedCells[num8].Value != null)
					{
						num4 = num8;
						break;
					}
				}
				num8--;
			}
			return new CellRange(this, num, num2, num3, num4);
		}

		// Token: 0x06000944 RID: 2372 RVA: 0x0003F284 File Offset: 0x0003E284
		public int CalculateMaxUsedColumns()
		{
			int num = 0;
			foreach (ExcelRow excelRow in this.Rows)
			{
				if (excelRow.AllocatedCells.Count > num)
				{
					num = excelRow.AllocatedCells.Count;
				}
			}
			return num;
		}

		// Token: 0x06000945 RID: 2373 RVA: 0x0003F2E8 File Offset: 0x0003E2E8
		internal bool a(WorksheetWindowOptions A_0)
		{
			return cj.a((ushort)this.u, (ushort)A_0);
		}

		// Token: 0x06000946 RID: 2374 RVA: 0x0003F2F6 File Offset: 0x0003E2F6
		internal void a(bool A_0, WorksheetWindowOptions A_1)
		{
			this.u = (WorksheetWindowOptions)cj.a((ushort)this.u, (ushort)A_1, A_0);
		}

		// Token: 0x06000947 RID: 2375 RVA: 0x0003F30B File Offset: 0x0003E30B
		internal bool a(fa A_0)
		{
			return cj.a((ushort)this.WSBoolOpt, (ushort)A_0);
		}

		// Token: 0x06000948 RID: 2376 RVA: 0x0003F319 File Offset: 0x0003E319
		internal void a(bool A_0, fa A_1)
		{
			this.WSBoolOpt = (fa)cj.a((ushort)this.WSBoolOpt, (ushort)A_1, A_0);
		}

		// Token: 0x04000638 RID: 1592
		private ExcelWorksheetCollection a;

		// Token: 0x04000639 RID: 1593
		private string b;

		// Token: 0x0400063A RID: 1594
		private bool c;

		// Token: 0x0400063B RID: 1595
		private WorksheetProtection d;

		// Token: 0x0400063C RID: 1596
		private ExcelRowCollection e;

		// Token: 0x0400063D RID: 1597
		private ExcelColumnCollection f;

		// Token: 0x0400063E RID: 1598
		private int g = 2340;

		// Token: 0x0400063F RID: 1599
		private CellRange h;

		// Token: 0x04000640 RID: 1600
		private cs i;

		// Token: 0x04000641 RID: 1601
		internal int j;

		// Token: 0x04000642 RID: 1602
		internal int k;

		// Token: 0x04000643 RID: 1603
		internal int l = 60;

		// Token: 0x04000644 RID: 1604
		internal int m = 100;

		// Token: 0x04000645 RID: 1605
		private int n = 255;

		// Token: 0x04000646 RID: 1606
		private DataValidationCollection o;

		// Token: 0x04000647 RID: 1607
		private at p;

		// Token: 0x04000648 RID: 1608
		private ExcelPictureCollection q;

		// Token: 0x04000649 RID: 1609
		internal HorizontalPageBreakCollection r;

		// Token: 0x0400064A RID: 1610
		internal VerticalPageBreakCollection s;

		// Token: 0x0400064B RID: 1611
		internal du t;

		// Token: 0x0400064C RID: 1612
		internal WorksheetWindowOptions u = WorksheetWindowOptions.ShowGridLines | WorksheetWindowOptions.ShowSheetHeaders | WorksheetWindowOptions.ShowZeroValues | WorksheetWindowOptions.DefaultGridLineColor | WorksheetWindowOptions.ShowOutlineSymbols;

		// Token: 0x0400064D RID: 1613
		private ExcelViewOptions v;

		// Token: 0x0400064E RID: 1614
		private NamedRangeCollection w;

		// Token: 0x0400064F RID: 1615
		internal ExcelPrintOptions x;

		// Token: 0x04000650 RID: 1616
		private SpreadsheetHyperlinkCollection y;

		// Token: 0x04000651 RID: 1617
		internal object z;

		// Token: 0x04000652 RID: 1618
		private fa aa = fa.a | fa.d | fa.e | fa.g | fa.h;

		// Token: 0x04000653 RID: 1619
		private SheetHeaderFooter ab;

		// Token: 0x04000654 RID: 1620
		private SheetVisibility ac;

		// Token: 0x04000655 RID: 1621
		private WorksheetPanes ad;

		// Token: 0x04000656 RID: 1622
		private ExcelWorksheet.ExtractDataEventHandler ae;

		// Token: 0x0200011E RID: 286
		// (Invoke) Token: 0x0600094A RID: 2378
		private delegate object b(object A_0, Type A_1);

		// Token: 0x0200011F RID: 287
		// (Invoke) Token: 0x0600094E RID: 2382
		public delegate void ExtractDataEventHandler(object sender, ExtractDataDelegateEventArgs e);

		// Token: 0x02000120 RID: 288
		[CompilerGenerated]
		private sealed class a
		{
			// Token: 0x06000952 RID: 2386 RVA: 0x0003F338 File Offset: 0x0003E338
			public object a(object A_0, Type A_1)
			{
				if (A_0 == null || A_0 == DBNull.Value || A_1 != typeof(string) || A_0 is string)
				{
					return A_0;
				}
				return string.Format((this.a != ColumnTypeResolution.AutoPreferStringCurrentCulture && this.a != ColumnTypeResolution.StringCurrentCulture) ? CultureInfo.InvariantCulture : CultureInfo.CurrentCulture, "{0}", new object[]
				{
					A_0
				});
			}

			// Token: 0x04000657 RID: 1623
			public ColumnTypeResolution a;
		}
	}
}
