using System;

namespace Janus.Windows.GridEX
{
	// Token: 0x02000138 RID: 312
	public class GroupsChangedEventArgs : EventArgs
	{
		// Token: 0x0600191C RID: 6428 RVA: 0x0009A497 File Offset: 0x00098697
		internal GroupsChangedEventArgs(GridEXTable table)
		{
			this.a = table;
		}

		// Token: 0x170004BE RID: 1214
		// (get) Token: 0x0600191D RID: 6429 RVA: 0x0009A4A6 File Offset: 0x000986A6
		public GridEXTable Table
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x04000A4B RID: 2635
		private readonly GridEXTable a;
	}
}
