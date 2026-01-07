using System;

namespace Janus.Windows.Ribbon
{
	// Token: 0x0200004A RID: 74
	public class DropDownClosingEventArgs : EventArgs
	{
		// Token: 0x060008B9 RID: 2233 RVA: 0x0003B52F File Offset: 0x0003972F
		public DropDownClosingEventArgs(DropDownCommand command, CommandCloseReason closeReason)
		{
			this.a = command;
			this.a = closeReason;
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x060008BA RID: 2234 RVA: 0x0003B545 File Offset: 0x00039745
		public DropDownCommand Command
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x060008BB RID: 2235 RVA: 0x0003B54D File Offset: 0x0003974D
		// (set) Token: 0x060008BC RID: 2236 RVA: 0x0003B555 File Offset: 0x00039755
		public bool Cancel
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value && this.CloseReason == CommandCloseReason.AppFocusChange)
				{
					value = false;
				}
				this.a = value;
			}
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x060008BD RID: 2237 RVA: 0x0003B56D File Offset: 0x0003976D
		public CommandCloseReason CloseReason
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x04000504 RID: 1284
		private DropDownCommand a;

		// Token: 0x04000505 RID: 1285
		private bool a;

		// Token: 0x04000506 RID: 1286
		private CommandCloseReason a;
	}
}
