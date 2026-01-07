using System;

namespace Janus.Windows.UI.CommandBars
{
	// Token: 0x0200015F RID: 351
	public class DockStyleCancelEventArgs : EventArgs
	{
		// Token: 0x06001D76 RID: 7542 RVA: 0x000B8FC7 File Offset: 0x000B71C7
		internal DockStyleCancelEventArgs(BarsDockStyle prevDockStyle, BarsDockStyle dockStyle)
		{
			this.a = prevDockStyle;
			this.b = dockStyle;
		}

		// Token: 0x170004FD RID: 1277
		// (get) Token: 0x06001D77 RID: 7543 RVA: 0x000B8FDD File Offset: 0x000B71DD
		public BarsDockStyle PreviousDockStyle
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170004FE RID: 1278
		// (get) Token: 0x06001D78 RID: 7544 RVA: 0x000B8FE5 File Offset: 0x000B71E5
		public BarsDockStyle DockStyle
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x170004FF RID: 1279
		// (get) Token: 0x06001D79 RID: 7545 RVA: 0x000B8FED File Offset: 0x000B71ED
		// (set) Token: 0x06001D7A RID: 7546 RVA: 0x000B8FF5 File Offset: 0x000B71F5
		public bool Cancel
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x04000C98 RID: 3224
		private BarsDockStyle a;

		// Token: 0x04000C99 RID: 3225
		private BarsDockStyle b;

		// Token: 0x04000C9A RID: 3226
		private bool a;
	}
}
