using System;

namespace Janus.Windows.UI.CommandBars
{
	// Token: 0x020000B9 RID: 185
	public class CommandBarEventArgs : EventArgs
	{
		// Token: 0x060016D0 RID: 5840 RVA: 0x00093DC0 File Offset: 0x00091FC0
		internal CommandBarEventArgs(UICommandBar commandBar)
		{
			this.a = commandBar;
		}

		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x060016D1 RID: 5841 RVA: 0x00093DCF File Offset: 0x00091FCF
		public UICommandBar CommandBar
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x040008C6 RID: 2246
		private UICommandBar a;
	}
}
