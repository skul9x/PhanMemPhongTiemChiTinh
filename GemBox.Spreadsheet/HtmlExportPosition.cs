using System;

namespace GemBox.Spreadsheet
{
	// Token: 0x02000172 RID: 370
	public class HtmlExportPosition
	{
		// Token: 0x06000BEA RID: 3050 RVA: 0x0004669E File Offset: 0x0004569E
		public HtmlExportPosition(CellRange range, ExcelRow sheetRow, ExcelColumn sheetColumn, int htmlRowIndex, int htmlColumnIndex)
		{
			this.a = range;
			this.b = sheetRow;
			this.d = sheetColumn;
			this.c = htmlRowIndex;
			this.e = htmlColumnIndex;
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x06000BEB RID: 3051 RVA: 0x000466CB File Offset: 0x000456CB
		public CellRange Range
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x06000BEC RID: 3052 RVA: 0x000466D3 File Offset: 0x000456D3
		public ExcelRow SheetRow
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x06000BED RID: 3053 RVA: 0x000466DB File Offset: 0x000456DB
		public ExcelColumn SheetColumn
		{
			get
			{
				return this.d;
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x06000BEE RID: 3054 RVA: 0x000466E3 File Offset: 0x000456E3
		public int HtmlRowIndex
		{
			get
			{
				return this.c;
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x06000BEF RID: 3055 RVA: 0x000466EB File Offset: 0x000456EB
		public int HtmlColumnIndex
		{
			get
			{
				return this.e;
			}
		}

		// Token: 0x04000823 RID: 2083
		private CellRange a;

		// Token: 0x04000824 RID: 2084
		private ExcelRow b;

		// Token: 0x04000825 RID: 2085
		private int c;

		// Token: 0x04000826 RID: 2086
		internal ExcelColumn d;

		// Token: 0x04000827 RID: 2087
		internal int e;
	}
}
