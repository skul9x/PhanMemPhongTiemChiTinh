using System;

namespace Janus.Windows.UI.Tab
{
	// Token: 0x02000146 RID: 326
	public class TabEventArgs : EventArgs
	{
		// Token: 0x06001D02 RID: 7426 RVA: 0x000B7D92 File Offset: 0x000B5F92
		public TabEventArgs(UITabPage page)
		{
			this.b = page;
		}

		// Token: 0x06001D03 RID: 7427 RVA: 0x000B7DA1 File Offset: 0x000B5FA1
		internal TabEventArgs(UITabPage prevPage, UITabPage page)
		{
			this.a = prevPage;
			this.b = page;
		}

		// Token: 0x170004ED RID: 1261
		// (get) Token: 0x06001D04 RID: 7428 RVA: 0x000B7DB7 File Offset: 0x000B5FB7
		public UITabPage PreviousPage
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170004EE RID: 1262
		// (get) Token: 0x06001D05 RID: 7429 RVA: 0x000B7DBF File Offset: 0x000B5FBF
		public UITabPage Page
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x04000C51 RID: 3153
		private UITabPage a;

		// Token: 0x04000C52 RID: 3154
		private UITabPage b;
	}
}
