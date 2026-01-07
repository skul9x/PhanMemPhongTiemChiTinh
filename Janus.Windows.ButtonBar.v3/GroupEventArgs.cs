using System;

namespace Janus.Windows.ButtonBar
{
	// Token: 0x0200005D RID: 93
	public class GroupEventArgs : EventArgs
	{
		// Token: 0x060004F4 RID: 1268 RVA: 0x0002353C File Offset: 0x0002173C
		public GroupEventArgs(ButtonBarGroup group)
		{
			this.a = group;
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x060004F5 RID: 1269 RVA: 0x0002354B File Offset: 0x0002174B
		public ButtonBarGroup Group
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x040002E5 RID: 741
		private ButtonBarGroup a;
	}
}
