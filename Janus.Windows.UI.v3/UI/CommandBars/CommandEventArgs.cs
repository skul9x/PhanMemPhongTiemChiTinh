using System;

namespace Janus.Windows.UI.CommandBars
{
	// Token: 0x02000013 RID: 19
	public class CommandEventArgs : EventArgs
	{
		// Token: 0x0600070F RID: 1807 RVA: 0x00022991 File Offset: 0x00020B91
		public CommandEventArgs(UICommand command)
		{
			this.a = command;
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x06000710 RID: 1808 RVA: 0x000229A0 File Offset: 0x00020BA0
		public UICommand Command
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x040001BC RID: 444
		private UICommand a;
	}
}
