using System;

namespace Janus.Windows.TimeLine
{
	// Token: 0x020000A2 RID: 162
	public class ValidatingItemTextEventArgs : EventArgs
	{
		// Token: 0x06000B6C RID: 2924 RVA: 0x0004633F File Offset: 0x0004453F
		internal ValidatingItemTextEventArgs(TimeLineItem item, string newValue)
		{
			this.a = item;
			this.a = newValue;
		}

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x06000B6D RID: 2925 RVA: 0x00046365 File Offset: 0x00044565
		public string ProposedValue
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x06000B6E RID: 2926 RVA: 0x0004636D File Offset: 0x0004456D
		public TimeLineItem Item
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x06000B6F RID: 2927 RVA: 0x00046375 File Offset: 0x00044575
		// (set) Token: 0x06000B70 RID: 2928 RVA: 0x0004637D File Offset: 0x0004457D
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

		// Token: 0x04000566 RID: 1382
		private string a = global::a.a("");

		// Token: 0x04000567 RID: 1383
		private TimeLineItem a;

		// Token: 0x04000568 RID: 1384
		private bool a;
	}
}
