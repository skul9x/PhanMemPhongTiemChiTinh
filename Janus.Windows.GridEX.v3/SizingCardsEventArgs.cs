using System;

namespace Janus.Windows.GridEX
{
	// Token: 0x02000143 RID: 323
	public class SizingCardsEventArgs : EventArgs
	{
		// Token: 0x06001943 RID: 6467 RVA: 0x0009A66C File Offset: 0x0009886C
		internal SizingCardsEventArgs(int proposedWidth, bool cancel)
		{
			this.a = proposedWidth;
			this.a = cancel;
		}

		// Token: 0x170004D3 RID: 1235
		// (get) Token: 0x06001944 RID: 6468 RVA: 0x0009A682 File Offset: 0x00098882
		// (set) Token: 0x06001945 RID: 6469 RVA: 0x0009A68A File Offset: 0x0009888A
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

		// Token: 0x170004D4 RID: 1236
		// (get) Token: 0x06001946 RID: 6470 RVA: 0x0009A693 File Offset: 0x00098893
		// (set) Token: 0x06001947 RID: 6471 RVA: 0x0009A69B File Offset: 0x0009889B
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

		// Token: 0x04000A7B RID: 2683
		private int a;

		// Token: 0x04000A7C RID: 2684
		private bool a;
	}
}
