using System;

namespace Janus.Windows.TimeLine
{
	// Token: 0x020000AA RID: 170
	public class DroppingItemEventArgs : EventArgs
	{
		// Token: 0x06000B88 RID: 2952 RVA: 0x00046488 File Offset: 0x00044688
		internal DroppingItemEventArgs(TimeLineItem item, DateTime newStart, DateTime newEnd, TimeLineGroupRow groupRow)
		{
			this.a = item;
			this.b = newEnd;
			this.a = newStart;
			this.a = groupRow;
		}

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x06000B89 RID: 2953 RVA: 0x000464C3 File Offset: 0x000446C3
		public DateTime ProposedStartTime
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x06000B8A RID: 2954 RVA: 0x000464CB File Offset: 0x000446CB
		public DateTime ProposedEndTime
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x06000B8B RID: 2955 RVA: 0x000464D3 File Offset: 0x000446D3
		public TimeLineGroupRow ProposedGroupRow
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x06000B8C RID: 2956 RVA: 0x000464DB File Offset: 0x000446DB
		public TimeLineItem Item
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x06000B8D RID: 2957 RVA: 0x000464E3 File Offset: 0x000446E3
		// (set) Token: 0x06000B8E RID: 2958 RVA: 0x000464EB File Offset: 0x000446EB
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

		// Token: 0x0400057D RID: 1405
		private DateTime a = DateTime.MinValue;

		// Token: 0x0400057E RID: 1406
		private DateTime b = DateTime.MinValue;

		// Token: 0x0400057F RID: 1407
		private TimeLineGroupRow a;

		// Token: 0x04000580 RID: 1408
		private TimeLineItem a;

		// Token: 0x04000581 RID: 1409
		private bool a;
	}
}
