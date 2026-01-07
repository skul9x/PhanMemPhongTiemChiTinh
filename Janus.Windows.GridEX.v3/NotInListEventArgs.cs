using System;

namespace Janus.Windows.GridEX
{
	// Token: 0x02000150 RID: 336
	public class NotInListEventArgs : EventArgs
	{
		// Token: 0x0600197C RID: 6524 RVA: 0x0009A917 File Offset: 0x00098B17
		internal NotInListEventArgs(GridEXColumn column, string text, bool cancel)
		{
			this.a = column;
			this.a = text;
			this.a = cancel;
		}

		// Token: 0x170004F3 RID: 1267
		// (get) Token: 0x0600197D RID: 6525 RVA: 0x0009A934 File Offset: 0x00098B34
		public GridEXColumn Column
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170004F4 RID: 1268
		// (get) Token: 0x0600197E RID: 6526 RVA: 0x0009A93C File Offset: 0x00098B3C
		public string Text
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170004F5 RID: 1269
		// (get) Token: 0x0600197F RID: 6527 RVA: 0x0009A944 File Offset: 0x00098B44
		// (set) Token: 0x06001980 RID: 6528 RVA: 0x0009A94C File Offset: 0x00098B4C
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

		// Token: 0x04000AA6 RID: 2726
		private readonly GridEXColumn a;

		// Token: 0x04000AA7 RID: 2727
		private readonly string a;

		// Token: 0x04000AA8 RID: 2728
		private bool a;
	}
}
