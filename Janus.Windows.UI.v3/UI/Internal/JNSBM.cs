using System;
using System.Collections;
using Janus.Windows.UI.CommandBars;

namespace Janus.Windows.UI.Internal
{
	// Token: 0x02000112 RID: 274
	internal class JNSBM : IComparer
	{
		// Token: 0x06001B5C RID: 7004 RVA: 0x000AFA34 File Offset: 0x000ADC34
		internal JNSBM(UICommandCollection ownerCollection)
		{
			this.a = ownerCollection;
		}

		// Token: 0x06001B5D RID: 7005 RVA: 0x000AFA44 File Offset: 0x000ADC44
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
			int num3 = uicommand.Q();
			int num4 = uicommand2.Q();
			int num5 = 0;
			if (num != -1)
			{
				if (num2 != -1)
				{
					num5 = num.CompareTo(num2);
				}
				else
				{
					int value = uicommand2.Q();
					num5 = num.CompareTo(value);
					if (num5 == 0)
					{
						return 1;
					}
					if (num5 < 0 && num3 < num)
					{
						return 1;
					}
				}
			}
			else if (num2 != -1)
			{
				num5 = uicommand.Q().CompareTo(num2);
				if (num5 == 0)
				{
					return -1;
				}
				if (num5 > 0 && num4 < num2)
				{
					return 1;
				}
			}
			if (num5 == 0)
			{
				num5 = uicommand.MergeOrder.CompareTo(uicommand2.MergeOrder);
				if (num5 == 0)
				{
					bool flag = uicommand.l();
					bool value2 = uicommand2.l();
					num5 = flag.CompareTo(value2);
					if (num5 == 0)
					{
						num5 = uicommand.Q().CompareTo(uicommand2.Q());
					}
				}
			}
			return num5;
		}

		// Token: 0x04000B60 RID: 2912
		private UICommandCollection a;
	}
}
