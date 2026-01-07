using System;

namespace Janus.Windows.GridEX
{
	// Token: 0x0200013C RID: 316
	public class ColumnActionCancelEventArgs : EventArgs
	{
		// Token: 0x06001925 RID: 6437 RVA: 0x0009A50A File Offset: 0x0009870A
		internal ColumnActionCancelEventArgs(GridEXColumn column, bool cancel)
		{
			this.a = column;
			this.a = cancel;
		}

		// Token: 0x170004C4 RID: 1220
		// (get) Token: 0x06001926 RID: 6438 RVA: 0x0009A520 File Offset: 0x00098720
		public GridEXColumn Column
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170004C5 RID: 1221
		// (get) Token: 0x06001927 RID: 6439 RVA: 0x0009A528 File Offset: 0x00098728
		// (set) Token: 0x06001928 RID: 6440 RVA: 0x0009A530 File Offset: 0x00098730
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

		// Token: 0x04000A55 RID: 2645
		private readonly GridEXColumn a;

		// Token: 0x04000A56 RID: 2646
		private bool a;
	}
}
