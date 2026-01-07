using System;

namespace Janus.Windows.UI.Dock
{
	// Token: 0x02000072 RID: 114
	public class MdiTabClosedEventArgs : EventArgs
	{
		// Token: 0x0600108B RID: 4235 RVA: 0x00063BC7 File Offset: 0x00061DC7
		internal MdiTabClosedEventArgs(UIMdiChildTab tab)
		{
			this.a = tab;
		}

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x0600108C RID: 4236 RVA: 0x00063BD6 File Offset: 0x00061DD6
		public UIMdiChildTab Tab
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x0400061B RID: 1563
		private UIMdiChildTab a;
	}
}
