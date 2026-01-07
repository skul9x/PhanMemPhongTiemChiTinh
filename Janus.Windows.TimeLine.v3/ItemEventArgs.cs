using System;

namespace Janus.Windows.TimeLine
{
	// Token: 0x020000A7 RID: 167
	public class ItemEventArgs : EventArgs
	{
		// Token: 0x06000B7F RID: 2943 RVA: 0x00046423 File Offset: 0x00044623
		internal ItemEventArgs(TimeLineItem item)
		{
			this.a = item;
		}

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x06000B80 RID: 2944 RVA: 0x00046432 File Offset: 0x00044632
		public TimeLineItem Item
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x04000578 RID: 1400
		private TimeLineItem a;
	}
}
