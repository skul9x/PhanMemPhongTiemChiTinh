using System;
using System.Collections;
using Janus.Windows.UI.CommandBars;

namespace Janus.Windows.UI.Internal
{
	// Token: 0x02000113 RID: 275
	internal class JNSBN : IComparer
	{
		// Token: 0x06001B5E RID: 7006 RVA: 0x000AFB44 File Offset: 0x000ADD44
		internal JNSBN()
		{
		}

		// Token: 0x06001B5F RID: 7007 RVA: 0x000AFB4C File Offset: 0x000ADD4C
		public int Compare(object x, object y)
		{
			if (x == null || y == null)
			{
				return 0;
			}
			UICommand uicommand = (UICommand)x;
			UICommand uicommand2 = (UICommand)y;
			CommandAlignment commandAlignment = uicommand.K();
			CommandAlignment commandAlignment2 = uicommand2.K();
			if (commandAlignment == commandAlignment2)
			{
				return uicommand.Q().CompareTo(uicommand2.Q());
			}
			if (commandAlignment == CommandAlignment.Near)
			{
				return -1;
			}
			return 1;
		}
	}
}
