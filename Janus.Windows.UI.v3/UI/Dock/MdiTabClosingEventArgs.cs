using System;

namespace Janus.Windows.UI.Dock
{
	// Token: 0x02000071 RID: 113
	public class MdiTabClosingEventArgs : EventArgs
	{
		// Token: 0x06001087 RID: 4231 RVA: 0x00063B9F File Offset: 0x00061D9F
		internal MdiTabClosingEventArgs(UIMdiChildTab tab)
		{
			this.a = tab;
		}

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x06001088 RID: 4232 RVA: 0x00063BAE File Offset: 0x00061DAE
		public UIMdiChildTab Tab
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x06001089 RID: 4233 RVA: 0x00063BB6 File Offset: 0x00061DB6
		// (set) Token: 0x0600108A RID: 4234 RVA: 0x00063BBE File Offset: 0x00061DBE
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

		// Token: 0x04000619 RID: 1561
		private UIMdiChildTab a;

		// Token: 0x0400061A RID: 1562
		private bool a;
	}
}
