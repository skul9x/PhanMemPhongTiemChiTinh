using System;

namespace Janus.Windows.TimeLine
{
	// Token: 0x020000A4 RID: 164
	public class ItemChangeCancelEventArgs : EventArgs
	{
		// Token: 0x06000B75 RID: 2933 RVA: 0x000463AE File Offset: 0x000445AE
		internal ItemChangeCancelEventArgs(TimeLineItem item, ItemChange propertyChanged, object newValue)
		{
			this.a = item;
			this.a = propertyChanged;
			this.a = newValue;
		}

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x06000B76 RID: 2934 RVA: 0x000463CB File Offset: 0x000445CB
		public TimeLineItem Item
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x06000B77 RID: 2935 RVA: 0x000463D3 File Offset: 0x000445D3
		public ItemChange PropertyChanged
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x06000B78 RID: 2936 RVA: 0x000463DB File Offset: 0x000445DB
		// (set) Token: 0x06000B79 RID: 2937 RVA: 0x000463E3 File Offset: 0x000445E3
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

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x06000B7A RID: 2938 RVA: 0x000463EC File Offset: 0x000445EC
		// (set) Token: 0x06000B7B RID: 2939 RVA: 0x000463F4 File Offset: 0x000445F4
		public object ProposedValue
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

		// Token: 0x0400056B RID: 1387
		private TimeLineItem a;

		// Token: 0x0400056C RID: 1388
		private ItemChange a;

		// Token: 0x0400056D RID: 1389
		private bool a;

		// Token: 0x0400056E RID: 1390
		private object a;
	}
}
