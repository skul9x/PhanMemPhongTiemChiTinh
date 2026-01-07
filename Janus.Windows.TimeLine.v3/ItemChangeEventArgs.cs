using System;

namespace Janus.Windows.TimeLine
{
	// Token: 0x020000A6 RID: 166
	public class ItemChangeEventArgs : EventArgs
	{
		// Token: 0x06000B7C RID: 2940 RVA: 0x000463FD File Offset: 0x000445FD
		internal ItemChangeEventArgs(TimeLineItem item, ItemChange propertyChanged)
		{
			this.a = item;
			this.a = propertyChanged;
		}

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x06000B7D RID: 2941 RVA: 0x00046413 File Offset: 0x00044613
		public TimeLineItem Item
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x06000B7E RID: 2942 RVA: 0x0004641B File Offset: 0x0004461B
		public ItemChange PropertyChanged
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x04000576 RID: 1398
		private TimeLineItem a;

		// Token: 0x04000577 RID: 1399
		private ItemChange a;
	}
}
