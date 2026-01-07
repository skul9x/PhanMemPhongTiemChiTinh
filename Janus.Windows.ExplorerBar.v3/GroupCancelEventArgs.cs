using System;

namespace Janus.Windows.ExplorerBar
{
	// Token: 0x02000035 RID: 53
	public class GroupCancelEventArgs : EventArgs
	{
		// Token: 0x060004B5 RID: 1205 RVA: 0x0001C416 File Offset: 0x0001A616
		internal GroupCancelEventArgs(ExplorerBarGroup group)
		{
			this.a = group;
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x060004B6 RID: 1206 RVA: 0x0001C425 File Offset: 0x0001A625
		public ExplorerBarGroup Group
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x060004B7 RID: 1207 RVA: 0x0001C42D File Offset: 0x0001A62D
		// (set) Token: 0x060004B8 RID: 1208 RVA: 0x0001C435 File Offset: 0x0001A635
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

		// Token: 0x0400024F RID: 591
		private ExplorerBarGroup a;

		// Token: 0x04000250 RID: 592
		private bool a;
	}
}
