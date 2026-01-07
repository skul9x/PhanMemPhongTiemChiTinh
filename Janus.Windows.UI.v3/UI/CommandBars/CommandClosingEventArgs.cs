using System;

namespace Janus.Windows.UI.CommandBars
{
	// Token: 0x02000015 RID: 21
	public class CommandClosingEventArgs : EventArgs
	{
		// Token: 0x06000714 RID: 1812 RVA: 0x000229CE File Offset: 0x00020BCE
		public CommandClosingEventArgs(UICommand command, CommandCloseReason closeReason)
		{
			this.a = command;
			this.a = closeReason;
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x06000715 RID: 1813 RVA: 0x000229E4 File Offset: 0x00020BE4
		public UICommand Command
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x06000716 RID: 1814 RVA: 0x000229EC File Offset: 0x00020BEC
		// (set) Token: 0x06000717 RID: 1815 RVA: 0x000229F4 File Offset: 0x00020BF4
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

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x06000718 RID: 1816 RVA: 0x000229FD File Offset: 0x00020BFD
		public CommandCloseReason CloseReason
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x040001BF RID: 447
		private UICommand a;

		// Token: 0x040001C0 RID: 448
		private bool a;

		// Token: 0x040001C1 RID: 449
		private CommandCloseReason a;
	}
}
