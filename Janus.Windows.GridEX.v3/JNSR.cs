using System;
using System.Collections;

namespace Janus.Windows.GridEX
{
	// Token: 0x020000AB RID: 171
	internal class JNSR : IComparer
	{
		// Token: 0x0600134E RID: 4942 RVA: 0x0007AE0C File Offset: 0x0007900C
		internal JNSR(int objectType, HeaderOrder order)
		{
			this.a = objectType;
			this.a = order;
		}

		// Token: 0x0600134F RID: 4943 RVA: 0x0007AE24 File Offset: 0x00079024
		int IComparer.Compare(object x, object y)
		{
			if (this.a == 0)
			{
				GridEXColumn gridEXColumn = (GridEXColumn)x;
				GridEXColumn gridEXColumn2 = (GridEXColumn)y;
				switch (this.a)
				{
				case HeaderOrder.Position:
					return gridEXColumn.Position.CompareTo(gridEXColumn2.Position);
				case HeaderOrder.Alphabetical:
					return string.Compare(gridEXColumn.Caption, gridEXColumn2.Caption, true);
				case HeaderOrder.Index:
					return gridEXColumn.Index.CompareTo(gridEXColumn2.Index);
				}
			}
			else
			{
				GridEXColumnSet gridEXColumnSet = (GridEXColumnSet)x;
				GridEXColumnSet gridEXColumnSet2 = (GridEXColumnSet)y;
				switch (this.a)
				{
				case HeaderOrder.Position:
					return gridEXColumnSet.Position.CompareTo(gridEXColumnSet2.Position);
				case HeaderOrder.Alphabetical:
					return string.Compare(gridEXColumnSet.Caption, gridEXColumnSet2.Caption, true);
				case HeaderOrder.Index:
					return gridEXColumnSet.Index.CompareTo(gridEXColumnSet2.Index);
				}
			}
			return 0;
		}

		// Token: 0x040006D2 RID: 1746
		internal const int _Deleted;

		// Token: 0x040006D3 RID: 1747
		internal const int $FD$188;

		// Token: 0x040006D4 RID: 1748
		private int a;

		// Token: 0x040006D5 RID: 1749
		private HeaderOrder a;
	}
}
