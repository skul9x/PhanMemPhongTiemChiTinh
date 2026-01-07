using System;
using System.Collections;

namespace Janus.Windows.Ribbon
{
	// Token: 0x020000CF RID: 207
	internal class JNSBW : IComparer
	{
		// Token: 0x06000ECB RID: 3787 RVA: 0x00063C33 File Offset: 0x00061E33
		internal JNSBW()
		{
		}

		// Token: 0x06000ECC RID: 3788 RVA: 0x00063C3C File Offset: 0x00061E3C
		public int Compare(object x, object y)
		{
			if (x == null || y == null || x == y)
			{
				return 0;
			}
			RibbonContextualTab ribbonContextualTab = (RibbonContextualTab)x;
			RibbonContextualTab ribbonContextualTab2 = (RibbonContextualTab)y;
			int num = ribbonContextualTab.MergeOrder.CompareTo(ribbonContextualTab2.MergeOrder);
			if (num == 0)
			{
				bool flag = ribbonContextualTab.e();
				bool value = ribbonContextualTab2.e();
				num = flag.CompareTo(value);
				if (num == 0)
				{
					num = ribbonContextualTab.c().CompareTo(ribbonContextualTab2.c());
				}
			}
			return num;
		}
	}
}
