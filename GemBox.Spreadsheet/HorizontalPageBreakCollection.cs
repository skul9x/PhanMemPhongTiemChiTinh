using System;

namespace GemBox.Spreadsheet
{
	// Token: 0x0200018D RID: 397
	public sealed class HorizontalPageBreakCollection : PageBreakCollection<HorizontalPageBreak>
	{
		// Token: 0x06000CDE RID: 3294 RVA: 0x00048F93 File Offset: 0x00047F93
		internal HorizontalPageBreakCollection()
		{
		}

		// Token: 0x06000CDF RID: 3295 RVA: 0x00048F9B File Offset: 0x00047F9B
		internal HorizontalPageBreakCollection(HorizontalPageBreakCollection A_0) : base(A_0)
		{
		}

		// Token: 0x06000CE0 RID: 3296 RVA: 0x00048FA4 File Offset: 0x00047FA4
		protected override HorizontalPageBreak CreateItem(int breakIndex, int firstLimit, int lastLimit)
		{
			return new HorizontalPageBreak(breakIndex, firstLimit, lastLimit);
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x06000CE1 RID: 3297 RVA: 0x00048FAE File Offset: 0x00047FAE
		protected override int MaxLastLimit
		{
			get
			{
				return 16383;
			}
		}

		// Token: 0x06000CE2 RID: 3298 RVA: 0x00048FB5 File Offset: 0x00047FB5
		public new void Add(int row)
		{
			base.Add(row);
		}

		// Token: 0x06000CE3 RID: 3299 RVA: 0x00048FBE File Offset: 0x00047FBE
		public new void Add(int row, int firstColumn, int lastColumn)
		{
			base.Add(row, firstColumn, lastColumn);
		}

		// Token: 0x17000152 RID: 338
		public new HorizontalPageBreak this[int index]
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
