using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using System.Xml;

namespace GemBox.Spreadsheet
{
	// Token: 0x020000EB RID: 235
	public class CellRange : AbstractRange, IEnumerable<ExcelCell>
	{
		// Token: 0x1700000E RID: 14
		// (get) Token: 0x060007D0 RID: 2000 RVA: 0x00039A40 File Offset: 0x00038A40
		private d5 MergedRange
		{
			get
			{
				d5 d = (d5)this[0, 0].MergedRange;
				if (d != null && (d.Width != this.Width || d.Height != this.Height))
				{
					d = null;
				}
				return d;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x060007D1 RID: 2001 RVA: 0x00039A82 File Offset: 0x00038A82
		public int FirstRowIndex
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x060007D2 RID: 2002 RVA: 0x00039A8A File Offset: 0x00038A8A
		public int FirstColumnIndex
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x060007D3 RID: 2003 RVA: 0x00039A92 File Offset: 0x00038A92
		public int LastRowIndex
		{
			get
			{
				return this.c;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x060007D4 RID: 2004 RVA: 0x00039A9A File Offset: 0x00038A9A
		public int LastColumnIndex
		{
			get
			{
				return this.d;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x060007D5 RID: 2005 RVA: 0x00039AA2 File Offset: 0x00038AA2
		public int Width
		{
			get
			{
				return this.d - this.b + 1;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x060007D6 RID: 2006 RVA: 0x00039AB3 File Offset: 0x00038AB3
		public int Height
		{
			get
			{
				return this.c - this.a + 1;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x060007D7 RID: 2007 RVA: 0x00039AC4 File Offset: 0x00038AC4
		public string StartPosition
		{
			get
			{
				return CellRange.RowColumnToPosition(this.a, this.b);
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x060007D8 RID: 2008 RVA: 0x00039AD7 File Offset: 0x00038AD7
		public string EndPosition
		{
			get
			{
				return CellRange.RowColumnToPosition(this.c, this.d);
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x060007D9 RID: 2009 RVA: 0x00039AEC File Offset: 0x00038AEC
		public bool IsAnyCellMerged
		{
			get
			{
				CellRangeEnumerator readEnumerator = this.GetReadEnumerator();
				while (readEnumerator.MoveNext())
				{
					if (readEnumerator.Current.MergedRange != null)
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x17000018 RID: 24
		public ExcelCell this[int contextIndex]
		{
			get
			{
				switch (this.IndexingMode)
				{
				case RangeIndexingMode.Rectangular:
				{
					int width = this.Width;
					int relativeRow = contextIndex / width;
					int relativeColumn = contextIndex % width;
					return this[relativeRow, relativeColumn];
				}
				case RangeIndexingMode.Horizontal:
					return this[0, contextIndex];
				case RangeIndexingMode.Vertical:
					return this[contextIndex, 0];
				default:
					throw new Exception("Internal: Unknown indexing mode.");
				}
			}
		}

		// Token: 0x17000019 RID: 25
		public ExcelCell this[int relativeRow, int relativeColumn]
		{
			get
			{
				int num = this.a + relativeRow;
				int num2 = this.b + relativeColumn;
				this.d(num, num2);
				return base.Parent.Rows[num].AllocatedCells[num2];
			}
		}

		// Token: 0x1700001A RID: 26
		public ExcelCell this[string contextName]
		{
			get
			{
				int num;
				int num2;
				switch (this.IndexingMode)
				{
				case RangeIndexingMode.Rectangular:
					CellRange.PositionToRowColumn(contextName, out num, out num2);
					break;
				case RangeIndexingMode.Horizontal:
					num = this.a;
					num2 = ExcelColumnCollection.ColumnNameToIndex(contextName);
					break;
				case RangeIndexingMode.Vertical:
					num = ExcelRowCollection.RowNameToIndex(contextName);
					num2 = this.b;
					break;
				default:
					throw new Exception("Internal: Unknown indexing mode.");
				}
				this.d(num, num2);
				return base.Parent.Rows[num].AllocatedCells[num2];
			}
		}

		// Token: 0x060007DD RID: 2013 RVA: 0x00039C3F File Offset: 0x00038C3F
		internal CellRange(ExcelWorksheet A_0) : base(A_0)
		{
			this.c = 1048575;
			this.d = 16383;
		}

		// Token: 0x060007DE RID: 2014 RVA: 0x00039C60 File Offset: 0x00038C60
		internal CellRange(ExcelWorksheet A_0, int A_1, int A_2, int A_3, int A_4) : base(A_0)
		{
			ExcelRowCollection.a(A_1);
			ExcelColumnCollection.a(A_2);
			ExcelRowCollection.a(A_3);
			ExcelColumnCollection.a(A_4);
			if (A_3 < A_1)
			{
				throw new ArgumentOutOfRangeException("", A_3, "Argument lastRow can't be smaller than firstRow.");
			}
			if (A_4 < A_2)
			{
				throw new ArgumentOutOfRangeException("", A_4, "Argument lastColumn can't be smaller than firstColumn.");
			}
			this.a = A_1;
			this.b = A_2;
			this.c = A_3;
			this.d = A_4;
		}

		// Token: 0x060007DF RID: 2015 RVA: 0x00039CE4 File Offset: 0x00038CE4
		public static void PositionToRowColumn(string position, out int row, out int column)
		{
			bool flag;
			CellRange.a(position, out row, out column, out flag);
			if (flag)
			{
				throw new ArgumentException("Position is not in format RowNameColumnName.");
			}
		}

		// Token: 0x060007E0 RID: 2016 RVA: 0x00039D0C File Offset: 0x00038D0C
		internal static void a(string A_0, out int A_1, out int A_2, out bool A_3)
		{
			string text = CellRange.a(A_0, out A_3);
			if (A_3)
			{
				A_1 = (A_2 = -1);
				return;
			}
			string name = A_0.Remove(0, text.Length);
			A_1 = ExcelRowCollection.RowNameToIndex(name);
			A_2 = ExcelColumnCollection.ColumnNameToIndex(text);
			A_3 = false;
		}

		// Token: 0x060007E1 RID: 2017 RVA: 0x00039D50 File Offset: 0x00038D50
		internal static string a(string A_0, out bool A_1)
		{
			string text = A_0.Split(new char[]
			{
				'1',
				'2',
				'3',
				'4',
				'5',
				'6',
				'7',
				'8',
				'9'
			}, 2)[0];
			if (text.Length == 0 || text.Length == A_0.Length)
			{
				A_1 = true;
				return null;
			}
			A_1 = false;
			return text;
		}

		// Token: 0x060007E2 RID: 2018 RVA: 0x00039D98 File Offset: 0x00038D98
		internal static bool a(string A_0, string A_1)
		{
			bool flag;
			CellRange.a(A_0, out flag);
			if (flag)
			{
				return false;
			}
			bool flag2;
			CellRange.a(A_1, out flag2);
			return !flag2;
		}

		// Token: 0x060007E3 RID: 2019 RVA: 0x00039DC2 File Offset: 0x00038DC2
		public static string RowColumnToPosition(int row, int column)
		{
			return ExcelColumnCollection.ColumnIndexToName(column) + ExcelRowCollection.RowIndexToName(row);
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x060007E4 RID: 2020 RVA: 0x00039DD5 File Offset: 0x00038DD5
		// (set) Token: 0x060007E5 RID: 2021 RVA: 0x00039DE4 File Offset: 0x00038DE4
		public virtual bool Merged
		{
			get
			{
				return this.MergedRange != null;
			}
			set
			{
				if (!this.Merged)
				{
					if (value)
					{
						base.Parent.ParentExcelFile.a(this.Height, this.Width);
						base.Parent.MergedRanges.c(new d5(this));
						return;
					}
				}
				else if (!value)
				{
					base.Parent.ParentExcelFile.a(this.Height, this.Width);
					base.Parent.MergedRanges.a(this.MergedRange);
				}
			}
		}

		// Token: 0x060007E6 RID: 2022 RVA: 0x00039E64 File Offset: 0x00038E64
		public override bool Equals(object obj)
		{
			CellRange cellRange = (CellRange)obj;
			return this.a == cellRange.a && this.b == cellRange.b && this.c == cellRange.c && this.d == cellRange.d;
		}

		// Token: 0x060007E7 RID: 2023 RVA: 0x00039EB2 File Offset: 0x00038EB2
		public override int GetHashCode()
		{
			return this.a ^ this.b ^ this.c ^ this.d;
		}

		// Token: 0x060007E8 RID: 2024 RVA: 0x00039ED0 File Offset: 0x00038ED0
		public override string ToString()
		{
			if (this.Width <= 1 && this.Height <= 1)
			{
				return ExcelColumnCollection.ColumnIndexToName(this.b) + ExcelRowCollection.RowIndexToName(this.a);
			}
			return string.Concat(new string[]
			{
				ExcelColumnCollection.ColumnIndexToName(this.b),
				ExcelRowCollection.RowIndexToName(this.a),
				":",
				ExcelColumnCollection.ColumnIndexToName(this.d),
				ExcelRowCollection.RowIndexToName(this.c)
			});
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x060007E9 RID: 2025 RVA: 0x00039F58 File Offset: 0x00038F58
		// (set) Token: 0x060007EA RID: 2026 RVA: 0x00039F64 File Offset: 0x00038F64
		public override ExcelComment Comment
		{
			get
			{
				throw new InvalidOperationException("Comment can be assigned only to cell.");
			}
			set
			{
				throw new InvalidOperationException("Comment can be assigned only to cell.");
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x060007EB RID: 2027 RVA: 0x00039F70 File Offset: 0x00038F70
		// (set) Token: 0x060007EC RID: 2028 RVA: 0x00039F98 File Offset: 0x00038F98
		public override string Formula
		{
			get
			{
				d5 d = this.MergedRange;
				if (d != null)
				{
					return d.Formula;
				}
				throw new InvalidOperationException("Cell range has defined formula only if it is merged.");
			}
			set
			{
				d5 d = this.MergedRange;
				if (d != null)
				{
					d.Formula = value;
					return;
				}
				base.Parent.ParentExcelFile.a(this.Height, this.Width);
				foreach (ExcelCell excelCell in this)
				{
					excelCell.Formula = value;
				}
			}
		}

		// Token: 0x060007ED RID: 2029 RVA: 0x0003A010 File Offset: 0x00039010
		public override void SetBorders(MultipleBorders multipleBorders, Color lineColor, LineStyle lineStyle)
		{
			d5 d = this.MergedRange;
			if (d != null)
			{
				d.SetBorders(multipleBorders, lineColor, lineStyle);
				return;
			}
			for (int i = this.a; i <= this.c; i++)
			{
				for (int j = this.b; j <= this.d; j++)
				{
					MultipleBorders multipleBorders2 = multipleBorders;
					if (i < this.c)
					{
						multipleBorders2 &= ~MultipleBorders.Bottom;
					}
					if (i > this.a)
					{
						multipleBorders2 &= ~MultipleBorders.Top;
					}
					if (j < this.d)
					{
						multipleBorders2 &= ~MultipleBorders.Right;
					}
					if (j > this.b)
					{
						multipleBorders2 &= ~MultipleBorders.Left;
					}
					base.Parent.Rows[i].AllocatedCells[j].SetBorders(multipleBorders2, lineColor, lineStyle);
				}
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x060007EE RID: 2030 RVA: 0x0003A0C0 File Offset: 0x000390C0
		// (set) Token: 0x060007EF RID: 2031 RVA: 0x0003A0E8 File Offset: 0x000390E8
		public override object Value
		{
			get
			{
				d5 d = this.MergedRange;
				if (d != null)
				{
					return d.Value;
				}
				throw new InvalidOperationException("Cell range has defined value only if it is merged.");
			}
			set
			{
				d5 d = this.MergedRange;
				if (d != null)
				{
					d.Value = value;
					return;
				}
				base.Parent.ParentExcelFile.a(this.Height, this.Width);
				foreach (ExcelCell excelCell in this)
				{
					excelCell.Value = value;
				}
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x060007F0 RID: 2032 RVA: 0x0003A160 File Offset: 0x00039160
		// (set) Token: 0x060007F1 RID: 2033 RVA: 0x0003A188 File Offset: 0x00039188
		public override CellStyle Style
		{
			get
			{
				d5 d = this.MergedRange;
				if (d != null)
				{
					return d.Style;
				}
				throw new InvalidOperationException("Cell range has defined style only if it is merged.");
			}
			set
			{
				d5 d = this.MergedRange;
				if (d != null)
				{
					d.Style = value;
					return;
				}
				base.Parent.ParentExcelFile.a(this.Height, this.Width);
				foreach (ExcelCell excelCell in this)
				{
					excelCell.Style = value;
				}
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060007F2 RID: 2034 RVA: 0x0003A200 File Offset: 0x00039200
		public override bool IsStyleDefault
		{
			get
			{
				d5 d = this.MergedRange;
				if (d != null)
				{
					return d.IsStyleDefault;
				}
				throw new InvalidOperationException("Cell range has defined style only if it is merged.");
			}
		}

		// Token: 0x060007F3 RID: 2035 RVA: 0x0003A228 File Offset: 0x00039228
		public void Sort(IEnumerable<SortDescription> sortDescriptions)
		{
			if (sortDescriptions == null)
			{
				throw new ArgumentNullException("sortDescriptions");
			}
			a0.a(this, new List<SortDescription>(sortDescriptions));
		}

		// Token: 0x060007F4 RID: 2036 RVA: 0x0003A244 File Offset: 0x00039244
		public void Sort(params SortDescription[] sortDescriptions)
		{
			this.Sort((IEnumerable<SortDescription>)sortDescriptions);
		}

		// Token: 0x060007F5 RID: 2037 RVA: 0x0003A252 File Offset: 0x00039252
		public IEnumerator<ExcelCell> GetEnumerator()
		{
			return new CellRangeEnumerator(this, false);
		}

		// Token: 0x060007F6 RID: 2038 RVA: 0x0003A25B File Offset: 0x0003925B
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x060007F7 RID: 2039 RVA: 0x0003A263 File Offset: 0x00039263
		public CellRangeEnumerator GetReadEnumerator()
		{
			return new CellRangeEnumerator(this, true);
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060007F8 RID: 2040 RVA: 0x0003A26C File Offset: 0x0003926C
		public RangeIndexingMode IndexingMode
		{
			get
			{
				if (this.Height == 1)
				{
					return RangeIndexingMode.Horizontal;
				}
				if (this.Width == 1)
				{
					return RangeIndexingMode.Vertical;
				}
				return RangeIndexingMode.Rectangular;
			}
		}

		// Token: 0x060007F9 RID: 2041 RVA: 0x0003A288 File Offset: 0x00039288
		public CellRange GetSubrangeAbsolute(int firstRow, int firstColumn, int lastRow, int lastColumn)
		{
			if (firstRow < this.a || lastRow > this.c || firstColumn < this.b || lastColumn > this.d)
			{
				throw new ArgumentException("Specified subrange must be within this cell range.");
			}
			return new CellRange(base.Parent, firstRow, firstColumn, lastRow, lastColumn);
		}

		// Token: 0x060007FA RID: 2042 RVA: 0x0003A2D8 File Offset: 0x000392D8
		public CellRange GetSubrangeRelative(int relativeRow, int relativeColumn, int width, int height)
		{
			int num = this.a + relativeRow;
			int num2 = this.b + relativeColumn;
			return this.GetSubrangeAbsolute(num, num2, num + height - 1, num2 + width - 1);
		}

		// Token: 0x060007FB RID: 2043 RVA: 0x0003A30C File Offset: 0x0003930C
		public CellRange GetSubrange(string firstCell, string lastCell)
		{
			int firstRow;
			int firstColumn;
			CellRange.PositionToRowColumn(firstCell, out firstRow, out firstColumn);
			int lastRow;
			int lastColumn;
			CellRange.PositionToRowColumn(lastCell, out lastRow, out lastColumn);
			return this.GetSubrangeAbsolute(firstRow, firstColumn, lastRow, lastColumn);
		}

		// Token: 0x060007FC RID: 2044 RVA: 0x0003A337 File Offset: 0x00039337
		public void CopyTo(int absoluteRow, int absoluteColumn)
		{
			this.CopyTo(base.Parent, absoluteRow, absoluteColumn);
		}

		// Token: 0x060007FD RID: 2045 RVA: 0x0003A348 File Offset: 0x00039348
		public void CopyTo(ExcelWorksheet destinationWorksheet, int absoluteRow, int absoluteColumn)
		{
			CellRange subrangeAbsolute;
			try
			{
				subrangeAbsolute = destinationWorksheet.Cells.GetSubrangeAbsolute(absoluteRow, absoluteColumn, absoluteRow + this.Height - 1, absoluteColumn + this.Width - 1);
			}
			catch (Exception)
			{
				throw new ArgumentException("Destination range is incorrectly specified.");
			}
			if (this.Overlaps(subrangeAbsolute))
			{
				throw new ArgumentException("Destination range can't overlap with source range.");
			}
			if (subrangeAbsolute.IsAnyCellMerged)
			{
				throw new ArgumentException("Destination range can't overlap with existing merged range.");
			}
			int num = absoluteRow - this.a;
			int num2 = absoluteColumn - this.b;
			Hashtable hashtable = new Hashtable();
			CellRangeEnumerator readEnumerator = this.GetReadEnumerator();
			while (readEnumerator.MoveNext())
			{
				ExcelCell excelCell = readEnumerator.Current;
				ExcelCell excelCell2 = destinationWorksheet.Rows[readEnumerator.CurrentRow + num].AllocatedCells[readEnumerator.CurrentColumn + num2];
				excelCell2.Value = excelCell.Value;
				excelCell2.Style = excelCell.Style;
				CellRange mergedRange = excelCell.MergedRange;
				if (mergedRange != null)
				{
					hashtable[mergedRange] = mergedRange;
				}
			}
			foreach (object obj in hashtable.Values)
			{
				d5 d = (d5)obj;
				destinationWorksheet.Cells.GetSubrangeAbsolute(d.a + num, d.b + num2, d.c + num, d.d + num2).Merged = true;
			}
		}

		// Token: 0x060007FE RID: 2046 RVA: 0x0003A4C8 File Offset: 0x000394C8
		public void CopyTo(string topLeftCell)
		{
			this.CopyTo(base.Parent, topLeftCell);
		}

		// Token: 0x060007FF RID: 2047 RVA: 0x0003A4D8 File Offset: 0x000394D8
		public void CopyTo(ExcelWorksheet destinationWorksheet, string topLeftCell)
		{
			int absoluteRow;
			int absoluteColumn;
			CellRange.PositionToRowColumn(topLeftCell, out absoluteRow, out absoluteColumn);
			this.CopyTo(destinationWorksheet, absoluteRow, absoluteColumn);
		}

		// Token: 0x06000800 RID: 2048 RVA: 0x0003A4F8 File Offset: 0x000394F8
		public bool Overlaps(CellRange range)
		{
			return base.Parent == range.Parent && this.a(this.b, this.d, range.b, range.d) && this.a(this.a, this.c, range.a, range.c);
		}

		// Token: 0x06000801 RID: 2049 RVA: 0x0003A554 File Offset: 0x00039554
		public bool FindText(string text, bool matchCase, bool matchEntireCellContents, out int row, out int column)
		{
			CellRangeEnumerator readEnumerator = this.GetReadEnumerator();
			if (!matchCase)
			{
				text = text.ToLower();
			}
			while (readEnumerator.MoveNext())
			{
				ExcelCell excelCell = readEnumerator.Current;
				object value = excelCell.Value;
				if (value != null)
				{
					string text2 = value.ToString();
					if (text2 != null)
					{
						if (!matchCase)
						{
							text2 = text2.ToLower();
						}
						if (matchEntireCellContents)
						{
							if (text2 == text)
							{
								row = readEnumerator.CurrentRow;
								column = readEnumerator.CurrentColumn;
								return true;
							}
						}
						else if (text2.IndexOf(text) != -1)
						{
							row = readEnumerator.CurrentRow;
							column = readEnumerator.CurrentColumn;
							return true;
						}
					}
				}
			}
			row = -1;
			column = -1;
			return false;
		}

		// Token: 0x06000802 RID: 2050 RVA: 0x0003A5E7 File Offset: 0x000395E7
		public void ExportToHtml(string filePath, HtmlExporterOptions options, bool indented)
		{
			CellRange.a(this, filePath, options, indented);
		}

		// Token: 0x06000803 RID: 2051 RVA: 0x0003A5F2 File Offset: 0x000395F2
		public void ExportToHtml(XmlTextWriter writer, HtmlExporterOptions options, bool entirePage)
		{
			CellRange.a(this, writer, options, entirePage);
		}

		// Token: 0x06000804 RID: 2052 RVA: 0x0003A5FD File Offset: 0x000395FD
		internal bool f(int A_0, int A_1)
		{
			return A_0 < this.a || A_0 > this.c || A_1 < this.b || A_1 > this.d;
		}

		// Token: 0x06000805 RID: 2053 RVA: 0x0003A626 File Offset: 0x00039626
		internal void d(int A_0, int A_1)
		{
			if (this.f(A_0, A_1))
			{
				throw new ArgumentException("Row or column index is invalid or out of required range.");
			}
		}

		// Token: 0x06000806 RID: 2054 RVA: 0x0003A63D File Offset: 0x0003963D
		internal void g(int A_0, int A_1)
		{
			this.a = Math.Min(Math.Max(this.a + A_1, A_0), 1048575);
		}

		// Token: 0x06000807 RID: 2055 RVA: 0x0003A65D File Offset: 0x0003965D
		internal void i(int A_0, int A_1)
		{
			this.c = Math.Min(Math.Max(this.c + A_1, A_0 - 1), 1048575);
		}

		// Token: 0x06000808 RID: 2056 RVA: 0x0003A67F File Offset: 0x0003967F
		internal void e(int A_0, int A_1)
		{
			this.b = Math.Min(Math.Max(this.b + A_1, A_0), 16383);
		}

		// Token: 0x06000809 RID: 2057 RVA: 0x0003A69F File Offset: 0x0003969F
		internal void h(int A_0, int A_1)
		{
			this.d = Math.Min(Math.Max(this.d + A_1, A_0 - 1), 16383);
		}

		// Token: 0x0600080A RID: 2058 RVA: 0x0003A6C1 File Offset: 0x000396C1
		private bool a(int A_0, int A_1, int A_2, int A_3)
		{
			return A_1 >= A_2 && A_3 >= A_0;
		}

		// Token: 0x0600080B RID: 2059 RVA: 0x0003A6D4 File Offset: 0x000396D4
		private static HtmlExporterOptions a()
		{
			return new HtmlExporterOptions
			{
				ShowColumnLetters = true,
				ShowRowNumbers = true
			};
		}

		// Token: 0x0600080C RID: 2060 RVA: 0x0003A6F8 File Offset: 0x000396F8
		internal static void a(CellRange A_0, XmlTextWriter A_1, HtmlExporterOptions A_2, bool A_3)
		{
			if (A_0 != null)
			{
				A_0.Parent.Parent.Parent.CellStyleCache.a();
			}
			if (A_2 == null)
			{
				A_2 = CellRange.a();
			}
			if (A_3)
			{
				A_2.MethodPageToHtml(A_2, A_0).WriteTo(A_1);
			}
			else
			{
				A_2.MethodTableToHtml(A_2, A_0).WriteTo(A_1);
			}
			A_1.Flush();
		}

		// Token: 0x0600080D RID: 2061 RVA: 0x0003A760 File Offset: 0x00039760
		internal static void a(CellRange A_0, string A_1, HtmlExporterOptions A_2, bool A_3)
		{
			if (A_2 == null)
			{
				A_2 = CellRange.a();
			}
			if (string.IsNullOrEmpty(A_2.PicturesDirectoryPath))
			{
				string text = Path.GetFileNameWithoutExtension(A_1) + "-Images";
				A_2.PicturesDirectoryPath = Path.Combine(Path.GetDirectoryName(A_1), text);
				A_2.PicturesDirectoryImgSrcPath = text;
			}
			XmlTextWriter xmlTextWriter = new XmlTextWriter(A_1, new UTF8Encoding(false));
			try
			{
				if (A_3)
				{
					xmlTextWriter.Formatting = Formatting.Indented;
				}
				CellRange.a(A_0, xmlTextWriter, A_2, true);
			}
			finally
			{
				xmlTextWriter.Close();
			}
		}

		// Token: 0x04000564 RID: 1380
		private int a;

		// Token: 0x04000565 RID: 1381
		private int b;

		// Token: 0x04000566 RID: 1382
		private new int c;

		// Token: 0x04000567 RID: 1383
		private int d;
	}
}
