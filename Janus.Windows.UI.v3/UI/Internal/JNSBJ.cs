using System;
using System.Collections;
using Janus.Windows.UI.CommandBars;

namespace Janus.Windows.UI.Internal
{
	// Token: 0x02000114 RID: 276
	internal class JNSBJ : IComparer
	{
		// Token: 0x06001B60 RID: 7008 RVA: 0x000AFB9E File Offset: 0x000ADD9E
		internal JNSBJ(UICommandCollection ownerCollection)
		{
			this.a = ownerCollection;
		}

		// Token: 0x06001B61 RID: 7009 RVA: 0x000AFBB0 File Offset: 0x000ADDB0
		public int Compare(object x, object y)
		{
			if (x == null || y == null)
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
				}
			}
			else if (num2 != -1)
			{
				num3 = uicommand.Q().CompareTo(num2);
			}
			if (num3 == 0)
			{
				if (uicommand.i() >= 0 && uicommand2.i() >= 0)
				{
					num3 = uicommand.i().CompareTo(uicommand2.i());
				}
				if (num3 == 0)
				{
					num3 = uicommand.Q().CompareTo(uicommand2.Q());
				}
			}
			return num3;
		}

		// Token: 0x04000B61 RID: 2913
		private UICommandCollection a;
	}
}
