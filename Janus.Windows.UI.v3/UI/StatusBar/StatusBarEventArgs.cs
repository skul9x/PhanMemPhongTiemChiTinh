using System;

namespace Janus.Windows.UI.StatusBar
{
	// Token: 0x0200016B RID: 363
	public class StatusBarEventArgs
	{
		// Token: 0x06001DBC RID: 7612 RVA: 0x000B98CF File Offset: 0x000B7ACF
		internal StatusBarEventArgs(UIStatusBarPanel panel)
		{
			this.a = panel;
		}

		// Token: 0x1700050F RID: 1295
		// (get) Token: 0x06001DBD RID: 7613 RVA: 0x000B98DE File Offset: 0x000B7ADE
		public UIStatusBarPanel Panel
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x04000CB9 RID: 3257
		private UIStatusBarPanel a;
	}
}
