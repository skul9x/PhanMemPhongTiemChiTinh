using System;

namespace Janus.Windows.ButtonBar
{
	// Token: 0x0200004F RID: 79
	public class ItemEventArgs : EventArgs
	{
		// Token: 0x06000485 RID: 1157 RVA: 0x000211B8 File Offset: 0x0001F3B8
		public ItemEventArgs(ButtonBarItem item)
		{
			this.a = item;
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x06000486 RID: 1158 RVA: 0x000211C7 File Offset: 0x0001F3C7
		public ButtonBarItem Item
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x040002B8 RID: 696
		private ButtonBarItem a;
	}
}
