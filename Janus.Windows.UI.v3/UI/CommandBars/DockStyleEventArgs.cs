using System;

namespace Janus.Windows.UI.CommandBars
{
	// Token: 0x02000160 RID: 352
	public class DockStyleEventArgs : EventArgs
	{
		// Token: 0x06001D7B RID: 7547 RVA: 0x000B8FFE File Offset: 0x000B71FE
		internal DockStyleEventArgs(BarsDockStyle prevDockStyle, BarsDockStyle dockStyle)
		{
			this.a = prevDockStyle;
			this.b = dockStyle;
		}

		// Token: 0x17000500 RID: 1280
		// (get) Token: 0x06001D7C RID: 7548 RVA: 0x000B9014 File Offset: 0x000B7214
		public BarsDockStyle PreviousDockStyle
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000501 RID: 1281
		// (get) Token: 0x06001D7D RID: 7549 RVA: 0x000B901C File Offset: 0x000B721C
		public BarsDockStyle DockStyle
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x04000C9B RID: 3227
		private BarsDockStyle a;

		// Token: 0x04000C9C RID: 3228
		private BarsDockStyle b;
	}
}
