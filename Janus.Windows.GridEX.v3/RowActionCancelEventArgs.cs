using System;

namespace Janus.Windows.GridEX
{
	// Token: 0x0200014B RID: 331
	public class RowActionCancelEventArgs : EventArgs
	{
		// Token: 0x06001962 RID: 6498 RVA: 0x0009A7DC File Offset: 0x000989DC
		internal RowActionCancelEventArgs(GridEXRow row)
		{
			this.a = row;
		}

		// Token: 0x170004E5 RID: 1253
		// (get) Token: 0x06001963 RID: 6499 RVA: 0x0009A7EB File Offset: 0x000989EB
		public GridEXRow Row
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170004E6 RID: 1254
		// (get) Token: 0x06001964 RID: 6500 RVA: 0x0009A7F3 File Offset: 0x000989F3
		// (set) Token: 0x06001965 RID: 6501 RVA: 0x0009A7FB File Offset: 0x000989FB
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

		// Token: 0x04000A90 RID: 2704
		private readonly GridEXRow a;

		// Token: 0x04000A91 RID: 2705
		private bool a;
	}
}
