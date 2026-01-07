using System;
using System.Windows.Forms;

namespace Janus.Windows.GridEX
{
	// Token: 0x02000144 RID: 324
	public class RowDragEventArgs : EventArgs
	{
		// Token: 0x06001948 RID: 6472 RVA: 0x0009A6A4 File Offset: 0x000988A4
		internal RowDragEventArgs(MouseButtons button)
		{
			this.a = button;
		}

		// Token: 0x170004D5 RID: 1237
		// (get) Token: 0x06001949 RID: 6473 RVA: 0x0009A6B3 File Offset: 0x000988B3
		public MouseButtons Button
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x04000A7D RID: 2685
		private readonly MouseButtons a;
	}
}
