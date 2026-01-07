using System;
using System.Collections;

namespace GemBox.Spreadsheet
{
	// Token: 0x0200017E RID: 382
	public abstract class ExcelRowColumnCellCollectionBase : IEnumerable
	{
		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06000C4F RID: 3151
		protected abstract ICollection ItemsCore { get; }

		// Token: 0x06000C50 RID: 3152 RVA: 0x000478AF File Offset: 0x000468AF
		internal ExcelRowColumnCellCollectionBase(ExcelWorksheet A_0)
		{
			this.a = A_0;
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06000C51 RID: 3153 RVA: 0x000478BE File Offset: 0x000468BE
		internal ExcelWorksheet Parent
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06000C52 RID: 3154 RVA: 0x000478C6 File Offset: 0x000468C6
		public IEnumerator GetEnumerator()
		{
			return this.ItemsCore.GetEnumerator();
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x06000C53 RID: 3155 RVA: 0x000478D3 File Offset: 0x000468D3
		public int Count
		{
			get
			{
				return this.ItemsCore.Count;
			}
		}

		// Token: 0x0400083F RID: 2111
		private readonly ExcelWorksheet a;
	}
}
