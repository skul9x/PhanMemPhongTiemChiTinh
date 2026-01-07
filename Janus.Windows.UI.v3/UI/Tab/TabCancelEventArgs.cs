using System;

namespace Janus.Windows.UI.Tab
{
	// Token: 0x02000147 RID: 327
	public class TabCancelEventArgs : EventArgs
	{
		// Token: 0x06001D06 RID: 7430 RVA: 0x000B7DC7 File Offset: 0x000B5FC7
		internal TabCancelEventArgs(UITabPage prevPage, UITabPage page)
		{
			this.a = prevPage;
			this.b = page;
		}

		// Token: 0x170004EF RID: 1263
		// (get) Token: 0x06001D07 RID: 7431 RVA: 0x000B7DDD File Offset: 0x000B5FDD
		public UITabPage PreviousPage
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170004F0 RID: 1264
		// (get) Token: 0x06001D08 RID: 7432 RVA: 0x000B7DE5 File Offset: 0x000B5FE5
		public UITabPage Page
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x170004F1 RID: 1265
		// (get) Token: 0x06001D09 RID: 7433 RVA: 0x000B7DED File Offset: 0x000B5FED
		// (set) Token: 0x06001D0A RID: 7434 RVA: 0x000B7DF5 File Offset: 0x000B5FF5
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

		// Token: 0x04000C53 RID: 3155
		private UITabPage a;

		// Token: 0x04000C54 RID: 3156
		private UITabPage b;

		// Token: 0x04000C55 RID: 3157
		private bool a;
	}
}
