using System;

namespace Janus.Windows.GridEX
{
	// Token: 0x0200013E RID: 318
	public class GroupActionCancelEventArgs : EventArgs
	{
		// Token: 0x0600192D RID: 6445 RVA: 0x0009A568 File Offset: 0x00098768
		internal GroupActionCancelEventArgs(GridEXGroup group, bool cancel)
		{
			this.a = group;
			this.a = cancel;
		}

		// Token: 0x170004C8 RID: 1224
		// (get) Token: 0x0600192E RID: 6446 RVA: 0x0009A57E File Offset: 0x0009877E
		public GridEXGroup Group
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170004C9 RID: 1225
		// (get) Token: 0x0600192F RID: 6447 RVA: 0x0009A586 File Offset: 0x00098786
		// (set) Token: 0x06001930 RID: 6448 RVA: 0x0009A58E File Offset: 0x0009878E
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

		// Token: 0x04000A59 RID: 2649
		private readonly GridEXGroup a;

		// Token: 0x04000A5A RID: 2650
		private bool a;
	}
}
