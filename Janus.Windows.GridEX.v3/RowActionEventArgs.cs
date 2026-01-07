using System;

namespace Janus.Windows.GridEX
{
	// Token: 0x02000145 RID: 325
	public class RowActionEventArgs : EventArgs
	{
		// Token: 0x0600194A RID: 6474 RVA: 0x0009A6BB File Offset: 0x000988BB
		internal RowActionEventArgs(GridEXRow row)
		{
			this.a = row;
		}

		// Token: 0x170004D6 RID: 1238
		// (get) Token: 0x0600194B RID: 6475 RVA: 0x0009A6CA File Offset: 0x000988CA
		public GridEXRow Row
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x04000A7E RID: 2686
		private readonly GridEXRow a;
	}
}
