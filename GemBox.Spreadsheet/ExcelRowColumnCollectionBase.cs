using System;

namespace GemBox.Spreadsheet
{
	// Token: 0x02000182 RID: 386
	public abstract class ExcelRowColumnCollectionBase : ExcelRowColumnCellCollectionBase
	{
		// Token: 0x06000C7A RID: 3194 RVA: 0x00047DCE File Offset: 0x00046DCE
		internal ExcelRowColumnCollectionBase(ExcelWorksheet A_0) : base(A_0)
		{
		}

		// Token: 0x06000C7B RID: 3195
		protected abstract void DeleteInternalCore(int index);

		// Token: 0x06000C7C RID: 3196 RVA: 0x00047DD7 File Offset: 0x00046DD7
		internal void b(int A_0)
		{
			this.DeleteInternalCore(A_0);
		}

		// Token: 0x06000C7D RID: 3197 RVA: 0x00047DE0 File Offset: 0x00046DE0
		internal void a(int A_0, int A_1, int A_2, bool A_3, int A_4, int A_5, bool A_6, bool A_7, CellStyle A_8)
		{
			if (A_3 || A_5 != 0 || A_6 || A_7 || A_8 != null)
			{
				if (A_1 > A_2)
				{
					A_1 = A_2;
				}
				for (int i = A_0; i <= A_1; i++)
				{
					this.GetItem(i).a(A_3, A_4, A_5, A_6, A_7, A_8);
				}
			}
		}

		// Token: 0x06000C7E RID: 3198
		internal abstract ExcelColumnRowBase GetItem(int index);

		// Token: 0x0400084B RID: 2123
		internal int a;
	}
}
