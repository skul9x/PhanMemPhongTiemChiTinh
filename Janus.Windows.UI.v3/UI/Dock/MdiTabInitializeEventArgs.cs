using System;

namespace Janus.Windows.UI.Dock
{
	// Token: 0x02000070 RID: 112
	public class MdiTabInitializeEventArgs : EventArgs
	{
		// Token: 0x06001085 RID: 4229 RVA: 0x00063B88 File Offset: 0x00061D88
		internal MdiTabInitializeEventArgs(UIMdiChildTab tab)
		{
			this.a = tab;
		}

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x06001086 RID: 4230 RVA: 0x00063B97 File Offset: 0x00061D97
		public UIMdiChildTab Tab
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x04000618 RID: 1560
		private UIMdiChildTab a;
	}
}
