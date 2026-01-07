using System;
using Janus.Windows.UI.CommandBars;

namespace Janus.Windows.UI.Internal
{
	// Token: 0x02000154 RID: 340
	internal class JNSBE
	{
		// Token: 0x06001D37 RID: 7479 RVA: 0x000B8345 File Offset: 0x000B6545
		public JNSBE(UICommandBar commandBar, int rowIndex)
		{
			this.a = commandBar;
			this.a = rowIndex;
		}

		// Token: 0x04000C7B RID: 3195
		public UICommandBar a;

		// Token: 0x04000C7C RID: 3196
		public int a = -1;
	}
}
