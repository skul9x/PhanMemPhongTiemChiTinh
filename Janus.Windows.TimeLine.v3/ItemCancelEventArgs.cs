using System;

namespace Janus.Windows.TimeLine
{
	// Token: 0x020000A3 RID: 163
	public class ItemCancelEventArgs : EventArgs
	{
		// Token: 0x06000B71 RID: 2929 RVA: 0x00046386 File Offset: 0x00044586
		internal ItemCancelEventArgs(TimeLineItem item)
		{
			this.a = item;
		}

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x06000B72 RID: 2930 RVA: 0x00046395 File Offset: 0x00044595
		public TimeLineItem Item
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x06000B73 RID: 2931 RVA: 0x0004639D File Offset: 0x0004459D
		// (set) Token: 0x06000B74 RID: 2932 RVA: 0x000463A5 File Offset: 0x000445A5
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

		// Token: 0x04000569 RID: 1385
		private TimeLineItem a;

		// Token: 0x0400056A RID: 1386
		private bool a;
	}
}
