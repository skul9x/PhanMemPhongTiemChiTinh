using System;

namespace GemBox.Spreadsheet
{
	// Token: 0x0200018E RID: 398
	public sealed class VerticalPageBreakCollection : PageBreakCollection<VerticalPageBreak>
	{
		// Token: 0x06000CE6 RID: 3302 RVA: 0x00048FDC File Offset: 0x00047FDC
		internal VerticalPageBreakCollection()
		{
		}

		// Token: 0x06000CE7 RID: 3303 RVA: 0x00048FE4 File Offset: 0x00047FE4
		internal VerticalPageBreakCollection(VerticalPageBreakCollection A_0) : base(A_0)
		{
		}

		// Token: 0x06000CE8 RID: 3304 RVA: 0x00048FED File Offset: 0x00047FED
		protected override VerticalPageBreak CreateItem(int breakIndex, int firstLimit, int lastLimit)
		{
			return new VerticalPageBreak(breakIndex, firstLimit, lastLimit);
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x06000CE9 RID: 3305 RVA: 0x00048FF7 File Offset: 0x00047FF7
		protected override int MaxLastLimit
		{
			get
			{
				return 1048575;
			}
		}

		// Token: 0x06000CEA RID: 3306 RVA: 0x00048FFE File Offset: 0x00047FFE
		public new void Add(int column)
		{
			base.Add(column);
		}

		// Token: 0x06000CEB RID: 3307 RVA: 0x00049007 File Offset: 0x00048007
		public new void Add(int column, int firstRow, int lastRow)
		{
			base.Add(column, firstRow, lastRow);
		}

		// Token: 0x17000154 RID: 340
		public new VerticalPageBreak this[int index]
		{
			get
			{
				return base[index];
			}
			set
			{
				base[index] = value;
			}
		}
	}
}
