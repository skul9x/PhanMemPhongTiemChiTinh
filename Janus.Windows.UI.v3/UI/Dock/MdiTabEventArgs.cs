using System;

namespace Janus.Windows.UI.Dock
{
	// Token: 0x02000074 RID: 116
	public class MdiTabEventArgs : EventArgs
	{
		// Token: 0x06001094 RID: 4244 RVA: 0x00063C43 File Offset: 0x00061E43
		internal MdiTabEventArgs(UIMdiChildTab tab)
		{
			this.a = tab;
		}

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x06001095 RID: 4245 RVA: 0x00063C52 File Offset: 0x00061E52
		public UIMdiChildTab Tab
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x04000622 RID: 1570
		private UIMdiChildTab a;
	}
}
