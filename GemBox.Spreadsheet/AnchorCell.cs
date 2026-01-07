using System;

namespace GemBox.Spreadsheet
{
	// Token: 0x02000155 RID: 341
	public class AnchorCell
	{
		// Token: 0x06000B15 RID: 2837 RVA: 0x00043B3B File Offset: 0x00042B3B
		public AnchorCell(ExcelColumn column, ExcelRow row, long columnOffset, long rowOffset)
		{
			this.a = column;
			this.c = row;
			this.b = columnOffset;
			this.d = rowOffset;
		}

		// Token: 0x06000B16 RID: 2838 RVA: 0x00043B60 File Offset: 0x00042B60
		public AnchorCell(ExcelColumn column, ExcelRow row, bool topLeft)
		{
			this.Column = column;
			this.Row = row;
			if (topLeft)
			{
				this.ColumnOffset = 0L;
				this.RowOffset = 0L;
				return;
			}
			this.b = (long)((double)this.Column.Width * 260.044922);
			this.RowOffset = (long)((double)this.Row.Height * 630.5);
		}

		// Token: 0x06000B17 RID: 2839 RVA: 0x00043BCF File Offset: 0x00042BCF
		public AnchorCell(AnchorCell anchorCell)
		{
			this.Column = anchorCell.Column;
			this.ColumnOffset = anchorCell.ColumnOffset;
			this.Row = anchorCell.Row;
			this.RowOffset = anchorCell.RowOffset;
		}

		// Token: 0x06000B18 RID: 2840 RVA: 0x00043C07 File Offset: 0x00042C07
		internal AnchorCell()
		{
		}

		// Token: 0x06000B19 RID: 2841 RVA: 0x00043C10 File Offset: 0x00042C10
		public override bool Equals(object obj)
		{
			AnchorCell anchorCell = (AnchorCell)obj;
			return this.Column == anchorCell.Column && this.ColumnOffset == anchorCell.ColumnOffset && this.Row == anchorCell.Row && this.RowOffset == anchorCell.RowOffset;
		}

		// Token: 0x06000B1A RID: 2842 RVA: 0x00043C5F File Offset: 0x00042C5F
		public override int GetHashCode()
		{
			return this.Column.Index ^ (int)this.ColumnOffset ^ this.Row.Index ^ (int)this.RowOffset;
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000B1B RID: 2843 RVA: 0x00043C88 File Offset: 0x00042C88
		// (set) Token: 0x06000B1C RID: 2844 RVA: 0x00043C90 File Offset: 0x00042C90
		public ExcelColumn Column
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000B1D RID: 2845 RVA: 0x00043C99 File Offset: 0x00042C99
		// (set) Token: 0x06000B1E RID: 2846 RVA: 0x00043CA1 File Offset: 0x00042CA1
		public long ColumnOffset
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b = value;
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000B1F RID: 2847 RVA: 0x00043CAA File Offset: 0x00042CAA
		// (set) Token: 0x06000B20 RID: 2848 RVA: 0x00043CB2 File Offset: 0x00042CB2
		public ExcelRow Row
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

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000B21 RID: 2849 RVA: 0x00043CBB File Offset: 0x00042CBB
		// (set) Token: 0x06000B22 RID: 2850 RVA: 0x00043CC3 File Offset: 0x00042CC3
		public long RowOffset
		{
			get
			{
				return this.d;
			}
			set
			{
				this.d = value;
			}
		}

		// Token: 0x040007A1 RID: 1953
		private ExcelColumn a;

		// Token: 0x040007A2 RID: 1954
		private long b;

		// Token: 0x040007A3 RID: 1955
		private ExcelRow c;

		// Token: 0x040007A4 RID: 1956
		private long d;
	}
}
