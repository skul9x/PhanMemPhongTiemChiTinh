using System;
using System.Collections;
using Janus.Windows.UI.CommandBars;

namespace Janus.Windows.UI.Internal
{
	// Token: 0x02000111 RID: 273
	internal class JNSBK : IComparer
	{
		// Token: 0x06001B5A RID: 7002 RVA: 0x000AF94C File Offset: 0x000ADB4C
		internal JNSBK(UICommandCollection ownerCollection)
		{
			this.a = ownerCollection;
		}

		// Token: 0x06001B5B RID: 7003 RVA: 0x000AF95C File Offset: 0x000ADB5C
		public int Compare(object x, object y)
		{
			if (x == null || y == null || x == y)
			{
				return 0;
			}
			UICommand uicommand = (UICommand)x;
			UICommand uicommand2 = (UICommand)y;
			int num = uicommand.h();
			int num2 = uicommand2.h();
			int num3 = 0;
			if (num != -1)
			{
				if (num2 != -1)
				{
					num3 = num.CompareTo(num2);
				}
				else
				{
					int value = uicommand2.Q();
					num3 = num.CompareTo(value);
					if (num3 == 0)
					{
						return 1;
					}
				}
			}
			else if (num2 != -1)
			{
				num3 = uicommand.Q().CompareTo(num2);
				if (num3 == 0)
				{
					return 1;
				}
			}
			if (num3 == 0)
			{
				num3 = uicommand.MergeOrder.CompareTo(uicommand2.MergeOrder);
				if (num3 == 0)
				{
					bool flag = uicommand.l();
					bool value2 = uicommand2.l();
					num3 = flag.CompareTo(value2);
					if (num3 == 0)
					{
						num3 = uicommand.Q().CompareTo(uicommand2.Q());
					}
				}
			}
			return num3;
		}

		// Token: 0x04000B5F RID: 2911
		private UICommandCollection a;
	}
}
