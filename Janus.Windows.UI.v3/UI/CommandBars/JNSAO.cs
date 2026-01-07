using System;
using System.Windows.Forms;
using Janus.Windows.UI.Internal;

namespace Janus.Windows.UI.CommandBars
{
	// Token: 0x0200011F RID: 287
	internal interface JNSAO
	{
		// Token: 0x170004CF RID: 1231
		// (get) Token: 0x06001C2D RID: 7213
		Control Control { get; }

		// Token: 0x170004D0 RID: 1232
		// (get) Token: 0x06001C2E RID: 7214
		UICommandCollection Commands { get; }

		// Token: 0x170004D1 RID: 1233
		// (get) Token: 0x06001C2F RID: 7215
		JNSCE LayoutItems { get; }

		// Token: 0x170004D2 RID: 1234
		// (get) Token: 0x06001C30 RID: 7216
		// (set) Token: 0x06001C31 RID: 7217
		UICommand SelectedCommand { get; set; }
	}
}
