using System;

namespace Janus.Windows.ExplorerBar
{
	// Token: 0x02000030 RID: 48
	public class GroupEventArgs : EventArgs
	{
		// Token: 0x0600049D RID: 1181 RVA: 0x0001C149 File Offset: 0x0001A349
		public GroupEventArgs(ExplorerBarGroup group)
		{
			this.a = group;
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x0600049E RID: 1182 RVA: 0x0001C158 File Offset: 0x0001A358
		public ExplorerBarGroup Group
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x04000239 RID: 569
		private ExplorerBarGroup a;
	}
}
