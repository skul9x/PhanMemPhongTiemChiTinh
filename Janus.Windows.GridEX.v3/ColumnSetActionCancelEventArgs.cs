using System;

namespace Janus.Windows.GridEX
{
	// Token: 0x0200013D RID: 317
	public class ColumnSetActionCancelEventArgs : EventArgs
	{
		// Token: 0x06001929 RID: 6441 RVA: 0x0009A539 File Offset: 0x00098739
		internal ColumnSetActionCancelEventArgs(GridEXColumnSet columnSet, bool cancel)
		{
			this.a = columnSet;
			this.a = cancel;
		}

		// Token: 0x170004C6 RID: 1222
		// (get) Token: 0x0600192A RID: 6442 RVA: 0x0009A54F File Offset: 0x0009874F
		public GridEXColumnSet ColumnSet
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170004C7 RID: 1223
		// (get) Token: 0x0600192B RID: 6443 RVA: 0x0009A557 File Offset: 0x00098757
		// (set) Token: 0x0600192C RID: 6444 RVA: 0x0009A55F File Offset: 0x0009875F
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

		// Token: 0x04000A57 RID: 2647
		private readonly GridEXColumnSet a;

		// Token: 0x04000A58 RID: 2648
		private bool a;
	}
}
