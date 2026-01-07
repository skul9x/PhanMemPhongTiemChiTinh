using System;
using System.Collections;

namespace Janus.Windows.Ribbon
{
	// Token: 0x020000DC RID: 220
	internal class JNSBY : IComparer
	{
		// Token: 0x06000F33 RID: 3891 RVA: 0x0006735F File Offset: 0x0006555F
		internal JNSBY()
		{
		}

		// Token: 0x06000F34 RID: 3892 RVA: 0x00067368 File Offset: 0x00065568
		public int Compare(object x, object y)
		{
			if (x == null || y == null || x == y)
			{
				return 0;
			}
			RibbonTab ribbonTab = (RibbonTab)x;
			RibbonTab ribbonTab2 = (RibbonTab)y;
			int num = ribbonTab.c().CompareTo(ribbonTab2.c());
			if (num == 0)
			{
				num = ribbonTab.b().CompareTo(ribbonTab2.b());
			}
			return num;
		}
	}
}
