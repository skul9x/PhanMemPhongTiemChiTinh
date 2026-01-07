using System;

namespace Janus.Windows.GridEX
{
	// Token: 0x020000E2 RID: 226
	public class RowLoadEventArgs : EventArgs
	{
		// Token: 0x060016B1 RID: 5809 RVA: 0x0008C627 File Offset: 0x0008A827
		internal RowLoadEventArgs(GridEXRow row)
		{
			this.a = row;
		}

		// Token: 0x1700043D RID: 1085
		// (get) Token: 0x060016B2 RID: 5810 RVA: 0x0008C636 File Offset: 0x0008A836
		public GridEXRow Row
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x04000875 RID: 2165
		private readonly GridEXRow a;
	}
}
