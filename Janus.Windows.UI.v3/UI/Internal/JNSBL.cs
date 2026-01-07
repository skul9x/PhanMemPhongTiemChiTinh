using System;
using System.Collections;
using Janus.Windows.UI.CommandBars;

namespace Janus.Windows.UI.Internal
{
	// Token: 0x02000110 RID: 272
	internal class JNSBL : IComparer
	{
		// Token: 0x06001B58 RID: 7000 RVA: 0x000AF8C3 File Offset: 0x000ADAC3
		internal JNSBL(UICommandCollection ownerCollection)
		{
			this.a = ownerCollection;
		}

		// Token: 0x06001B59 RID: 7001 RVA: 0x000AF8D4 File Offset: 0x000ADAD4
		public int Compare(object x, object y)
		{
			if (x == null || y == null || x == y)
			{
				return 0;
			}
			UICommand uicommand = (UICommand)x;
			UICommand uicommand2 = (UICommand)y;
			int num = 0;
			if (num == 0)
			{
				num = uicommand.MergeOrder.CompareTo(uicommand2.MergeOrder);
				if (num == 0)
				{
					bool flag = uicommand.l();
					bool value = uicommand2.l();
					num = flag.CompareTo(value);
					if (num == 0)
					{
						num = uicommand.Q().CompareTo(uicommand2.Q());
					}
				}
			}
			return num;
		}

		// Token: 0x04000B5E RID: 2910
		private UICommandCollection a;
	}
}
