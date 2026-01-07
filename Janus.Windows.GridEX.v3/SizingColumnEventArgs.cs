using System;

namespace Janus.Windows.GridEX
{
	// Token: 0x02000141 RID: 321
	public class SizingColumnEventArgs : EventArgs
	{
		// Token: 0x06001937 RID: 6455 RVA: 0x0009A5DE File Offset: 0x000987DE
		internal SizingColumnEventArgs(GridEXColumn column, int proposedWidth, bool cancel)
		{
			this.a = column;
			this.a = proposedWidth;
			this.a = cancel;
		}

		// Token: 0x170004CD RID: 1229
		// (get) Token: 0x06001938 RID: 6456 RVA: 0x0009A5FB File Offset: 0x000987FB
		public GridEXColumn Column
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170004CE RID: 1230
		// (get) Token: 0x06001939 RID: 6457 RVA: 0x0009A603 File Offset: 0x00098803
		// (set) Token: 0x0600193A RID: 6458 RVA: 0x0009A60B File Offset: 0x0009880B
		public int ProposedWidth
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

		// Token: 0x170004CF RID: 1231
		// (get) Token: 0x0600193B RID: 6459 RVA: 0x0009A614 File Offset: 0x00098814
		// (set) Token: 0x0600193C RID: 6460 RVA: 0x0009A61C File Offset: 0x0009881C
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

		// Token: 0x04000A75 RID: 2677
		private readonly GridEXColumn a;

		// Token: 0x04000A76 RID: 2678
		private int a;

		// Token: 0x04000A77 RID: 2679
		private bool a;
	}
}
