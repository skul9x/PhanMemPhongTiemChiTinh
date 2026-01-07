using System;
using System.Collections;

namespace Janus.Windows.Ribbon
{
	// Token: 0x020000D0 RID: 208
	internal class JNSBZ : IComparer
	{
		// Token: 0x06000ECD RID: 3789 RVA: 0x00063CAF File Offset: 0x00061EAF
		internal JNSBZ()
		{
		}

		// Token: 0x06000ECE RID: 3790 RVA: 0x00063CB8 File Offset: 0x00061EB8
		public int Compare(object x, object y)
		{
			if (x == null || y == null || x == y)
			{
				return 0;
			}
			RibbonContextualTab ribbonContextualTab = (RibbonContextualTab)x;
			RibbonContextualTab ribbonContextualTab2 = (RibbonContextualTab)y;
			int num = ribbonContextualTab.g().CompareTo(ribbonContextualTab2.g());
			if (num == 0)
			{
				num = ribbonContextualTab.c().CompareTo(ribbonContextualTab2.c());
			}
			return num;
		}
	}
}
