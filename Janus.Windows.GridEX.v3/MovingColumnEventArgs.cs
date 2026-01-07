using System;

namespace Janus.Windows.GridEX
{
	// Token: 0x0200013F RID: 319
	public class MovingColumnEventArgs : EventArgs
	{
		// Token: 0x06001931 RID: 6449 RVA: 0x0009A597 File Offset: 0x00098797
		internal MovingColumnEventArgs(GridEXColumn column, int proposedPosition)
		{
			this.a = column;
			this.a = proposedPosition;
			this.a = false;
		}

		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x06001932 RID: 6450 RVA: 0x0009A5B4 File Offset: 0x000987B4
		// (set) Token: 0x06001933 RID: 6451 RVA: 0x0009A5BC File Offset: 0x000987BC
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

		// Token: 0x170004CB RID: 1227
		// (get) Token: 0x06001934 RID: 6452 RVA: 0x0009A5C5 File Offset: 0x000987C5
		public GridEXColumn Column
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170004CC RID: 1228
		// (get) Token: 0x06001935 RID: 6453 RVA: 0x0009A5CD File Offset: 0x000987CD
		// (set) Token: 0x06001936 RID: 6454 RVA: 0x0009A5D5 File Offset: 0x000987D5
		public int ProposedPosition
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

		// Token: 0x04000A5B RID: 2651
		private bool a;

		// Token: 0x04000A5C RID: 2652
		private readonly GridEXColumn a;

		// Token: 0x04000A5D RID: 2653
		private int a;
	}
}
