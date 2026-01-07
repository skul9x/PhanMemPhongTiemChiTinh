using System;
using System.Collections;

namespace Janus.Windows.Ribbon
{
	// Token: 0x020000DB RID: 219
	internal class JNSBV : IComparer
	{
		// Token: 0x06000F31 RID: 3889 RVA: 0x000672E4 File Offset: 0x000654E4
		internal JNSBV()
		{
		}

		// Token: 0x06000F32 RID: 3890 RVA: 0x000672EC File Offset: 0x000654EC
		public int Compare(object x, object y)
		{
			if (x == null || y == null || x == y)
			{
				return 0;
			}
			RibbonTab ribbonTab = (RibbonTab)x;
			RibbonTab ribbonTab2 = (RibbonTab)y;
			int num = ribbonTab.MergeOrder.CompareTo(ribbonTab2.MergeOrder);
			if (num == 0)
			{
				bool flag = ribbonTab.a();
				bool value = ribbonTab2.a();
				num = flag.CompareTo(value);
				if (num == 0)
				{
					num = ribbonTab.b().CompareTo(ribbonTab2.b());
				}
			}
			return num;
		}
	}
}
