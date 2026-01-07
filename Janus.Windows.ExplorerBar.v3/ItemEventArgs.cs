using System;

namespace Janus.Windows.ExplorerBar
{
	// Token: 0x02000036 RID: 54
	public class ItemEventArgs : EventArgs
	{
		// Token: 0x060004B9 RID: 1209 RVA: 0x0001C43E File Offset: 0x0001A63E
		public ItemEventArgs(ExplorerBarItem item)
		{
			this.a = item;
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x060004BA RID: 1210 RVA: 0x0001C44D File Offset: 0x0001A64D
		public ExplorerBarItem Item
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x04000251 RID: 593
		private ExplorerBarItem a;
	}
}
