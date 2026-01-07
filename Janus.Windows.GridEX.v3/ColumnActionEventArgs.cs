using System;

namespace Janus.Windows.GridEX
{
	// Token: 0x02000136 RID: 310
	public class ColumnActionEventArgs : EventArgs
	{
		// Token: 0x0600191A RID: 6426 RVA: 0x0009A480 File Offset: 0x00098680
		internal ColumnActionEventArgs(GridEXColumn column)
		{
			this.a = column;
		}

		// Token: 0x170004BD RID: 1213
		// (get) Token: 0x0600191B RID: 6427 RVA: 0x0009A48F File Offset: 0x0009868F
		public GridEXColumn Column
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x04000A45 RID: 2629
		private readonly GridEXColumn a;
	}
}
