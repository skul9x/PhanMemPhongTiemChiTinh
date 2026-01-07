using System;

namespace Janus.Windows.TimeLine
{
	// Token: 0x020000A0 RID: 160
	public class DraggingItemEventArgs : EventArgs
	{
		// Token: 0x06000B64 RID: 2916 RVA: 0x000462B8 File Offset: 0x000444B8
		internal DraggingItemEventArgs(TimeLineItem item, ItemDragType dragType, DateTime start, DateTime end, TimeLineGroupRow row)
		{
			this.a = item;
			this.a = dragType;
			this.a = start;
			this.b = end;
			this.a = row;
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x06000B65 RID: 2917 RVA: 0x00046306 File Offset: 0x00044506
		public ItemDragType DragType
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x06000B66 RID: 2918 RVA: 0x0004630E File Offset: 0x0004450E
		public TimeLineItem Item
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x06000B67 RID: 2919 RVA: 0x00046316 File Offset: 0x00044516
		public DateTime StartTime
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x06000B68 RID: 2920 RVA: 0x0004631E File Offset: 0x0004451E
		public DateTime EndTime
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x06000B69 RID: 2921 RVA: 0x00046326 File Offset: 0x00044526
		public TimeLineGroupRow GroupRow
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x06000B6A RID: 2922 RVA: 0x0004632E File Offset: 0x0004452E
		// (set) Token: 0x06000B6B RID: 2923 RVA: 0x00046336 File Offset: 0x00044536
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

		// Token: 0x0400055A RID: 1370
		private ItemDragType a;

		// Token: 0x0400055B RID: 1371
		private TimeLineItem a;

		// Token: 0x0400055C RID: 1372
		private DateTime a = DateTime.MinValue;

		// Token: 0x0400055D RID: 1373
		private DateTime b = DateTime.MinValue;

		// Token: 0x0400055E RID: 1374
		private TimeLineGroupRow a;

		// Token: 0x0400055F RID: 1375
		private bool a;
	}
}
