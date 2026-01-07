using System;

namespace Janus.Windows.Ribbon
{
	// Token: 0x0200004B RID: 75
	public class CommandCancelEventArgs : EventArgs
	{
		// Token: 0x060008BE RID: 2238 RVA: 0x0003B575 File Offset: 0x00039775
		public CommandCancelEventArgs(CommandBase command)
		{
			this.a = command;
		}

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x060008BF RID: 2239 RVA: 0x0003B584 File Offset: 0x00039784
		public CommandBase Command
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x060008C0 RID: 2240 RVA: 0x0003B58C File Offset: 0x0003978C
		// (set) Token: 0x060008C1 RID: 2241 RVA: 0x0003B594 File Offset: 0x00039794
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

		// Token: 0x04000507 RID: 1287
		private CommandBase a;

		// Token: 0x04000508 RID: 1288
		private bool a;
	}
}
