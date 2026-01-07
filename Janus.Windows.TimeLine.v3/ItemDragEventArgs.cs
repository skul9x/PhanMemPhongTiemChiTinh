using System;

namespace Janus.Windows.TimeLine
{
	// Token: 0x020000A9 RID: 169
	public class ItemDragEventArgs : EventArgs
	{
		// Token: 0x06000B83 RID: 2947 RVA: 0x00046451 File Offset: 0x00044651
		internal ItemDragEventArgs(TimeLineItem item, ItemDragType dragType)
		{
			this.a = item;
			this.a = dragType;
		}

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x06000B84 RID: 2948 RVA: 0x00046467 File Offset: 0x00044667
		public TimeLineItem Item
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x06000B85 RID: 2949 RVA: 0x0004646F File Offset: 0x0004466F
		public ItemDragType DragType
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x06000B86 RID: 2950 RVA: 0x00046477 File Offset: 0x00044677
		// (set) Token: 0x06000B87 RID: 2951 RVA: 0x0004647F File Offset: 0x0004467F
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

		// Token: 0x0400057A RID: 1402
		private TimeLineItem a;

		// Token: 0x0400057B RID: 1403
		private ItemDragType a;

		// Token: 0x0400057C RID: 1404
		private bool a;
	}
}
