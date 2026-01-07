using System;

namespace Janus.Windows.GridEX
{
	// Token: 0x02000146 RID: 326
	public class CurrentCellChangingEventArgs : EventArgs
	{
		// Token: 0x0600194C RID: 6476 RVA: 0x0009A6D2 File Offset: 0x000988D2
		internal CurrentCellChangingEventArgs(GridEXRow row, GridEXColumn column, bool cancel)
		{
			this.a = row;
			this.a = column;
			this.a = cancel;
		}

		// Token: 0x170004D7 RID: 1239
		// (get) Token: 0x0600194D RID: 6477 RVA: 0x0009A6EF File Offset: 0x000988EF
		public GridEXRow Row
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170004D8 RID: 1240
		// (get) Token: 0x0600194E RID: 6478 RVA: 0x0009A6F7 File Offset: 0x000988F7
		public GridEXColumn Column
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170004D9 RID: 1241
		// (get) Token: 0x0600194F RID: 6479 RVA: 0x0009A6FF File Offset: 0x000988FF
		// (set) Token: 0x06001950 RID: 6480 RVA: 0x0009A707 File Offset: 0x00098907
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

		// Token: 0x04000A7F RID: 2687
		private readonly GridEXRow a;

		// Token: 0x04000A80 RID: 2688
		private readonly GridEXColumn a;

		// Token: 0x04000A81 RID: 2689
		private bool a;
	}
}
