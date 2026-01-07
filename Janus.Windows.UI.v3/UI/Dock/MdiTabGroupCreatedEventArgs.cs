using System;

namespace Janus.Windows.UI.Dock
{
	// Token: 0x02000078 RID: 120
	public class MdiTabGroupCreatedEventArgs : EventArgs
	{
		// Token: 0x060010A0 RID: 4256 RVA: 0x00063C71 File Offset: 0x00061E71
		internal MdiTabGroupCreatedEventArgs(UIMdiTabGroup group, UIMdiChildTab tab)
		{
			this.a = group;
			this.a = tab;
		}

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x060010A1 RID: 4257 RVA: 0x00063C87 File Offset: 0x00061E87
		public UIMdiTabGroup Group
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x060010A2 RID: 4258 RVA: 0x00063C8F File Offset: 0x00061E8F
		public UIMdiChildTab Tab
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x04000624 RID: 1572
		private UIMdiTabGroup a;

		// Token: 0x04000625 RID: 1573
		private UIMdiChildTab a;
	}
}
