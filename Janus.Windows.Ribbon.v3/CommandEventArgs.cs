using System;

namespace Janus.Windows.Ribbon
{
	// Token: 0x0200000D RID: 13
	public class CommandEventArgs : EventArgs
	{
		// Token: 0x0600039D RID: 925 RVA: 0x00011381 File Offset: 0x0000F581
		public CommandEventArgs(CommandBase command)
		{
			this.a = command;
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x0600039E RID: 926 RVA: 0x00011390 File Offset: 0x0000F590
		public CommandBase Command
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x04000122 RID: 290
		private CommandBase a;
	}
}
