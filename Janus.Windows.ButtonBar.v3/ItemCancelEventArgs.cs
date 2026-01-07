using System;

namespace Janus.Windows.ButtonBar
{
	// Token: 0x0200005A RID: 90
	public class ItemCancelEventArgs : EventArgs
	{
		// Token: 0x060004DF RID: 1247 RVA: 0x0002331A File Offset: 0x0002151A
		internal ItemCancelEventArgs(ButtonBarItem item)
		{
			this.a = item;
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x060004E0 RID: 1248 RVA: 0x00023329 File Offset: 0x00021529
		public ButtonBarItem Item
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x060004E1 RID: 1249 RVA: 0x00023331 File Offset: 0x00021531
		// (set) Token: 0x060004E2 RID: 1250 RVA: 0x00023339 File Offset: 0x00021539
		public bool Cancel
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
				}
			}
		}

		// Token: 0x040002D7 RID: 727
		private ButtonBarItem a;

		// Token: 0x040002D8 RID: 728
		private bool a;
	}
}
