using System;

namespace Janus.Windows.GridEX
{
	// Token: 0x02000142 RID: 322
	public class SizingColumnSetEventArgs : EventArgs
	{
		// Token: 0x0600193D RID: 6461 RVA: 0x0009A625 File Offset: 0x00098825
		internal SizingColumnSetEventArgs(GridEXColumnSet columnSet, int proposedWidth, bool cancel)
		{
			this.a = columnSet;
			this.a = proposedWidth;
			this.a = cancel;
		}

		// Token: 0x170004D0 RID: 1232
		// (get) Token: 0x0600193E RID: 6462 RVA: 0x0009A642 File Offset: 0x00098842
		public GridEXColumnSet ColumnSet
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170004D1 RID: 1233
		// (get) Token: 0x0600193F RID: 6463 RVA: 0x0009A64A File Offset: 0x0009884A
		// (set) Token: 0x06001940 RID: 6464 RVA: 0x0009A652 File Offset: 0x00098852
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

		// Token: 0x170004D2 RID: 1234
		// (get) Token: 0x06001941 RID: 6465 RVA: 0x0009A65B File Offset: 0x0009885B
		// (set) Token: 0x06001942 RID: 6466 RVA: 0x0009A663 File Offset: 0x00098863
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

		// Token: 0x04000A78 RID: 2680
		private readonly GridEXColumnSet a;

		// Token: 0x04000A79 RID: 2681
		private int a;

		// Token: 0x04000A7A RID: 2682
		private bool a;
	}
}
