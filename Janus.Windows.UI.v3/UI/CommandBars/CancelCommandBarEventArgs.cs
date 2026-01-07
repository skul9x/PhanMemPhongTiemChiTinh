using System;

namespace Janus.Windows.UI.CommandBars
{
	// Token: 0x0200013E RID: 318
	public class CancelCommandBarEventArgs : EventArgs
	{
		// Token: 0x06001CCF RID: 7375 RVA: 0x000B711C File Offset: 0x000B531C
		internal CancelCommandBarEventArgs(UICommandBar commandBar)
		{
			this.a = commandBar;
		}

		// Token: 0x170004E5 RID: 1253
		// (get) Token: 0x06001CD0 RID: 7376 RVA: 0x000B712B File Offset: 0x000B532B
		public UICommandBar CommandBar
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170004E6 RID: 1254
		// (get) Token: 0x06001CD1 RID: 7377 RVA: 0x000B7133 File Offset: 0x000B5333
		// (set) Token: 0x06001CD2 RID: 7378 RVA: 0x000B713B File Offset: 0x000B533B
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

		// Token: 0x04000C44 RID: 3140
		private UICommandBar a;

		// Token: 0x04000C45 RID: 3141
		private bool a;
	}
}
