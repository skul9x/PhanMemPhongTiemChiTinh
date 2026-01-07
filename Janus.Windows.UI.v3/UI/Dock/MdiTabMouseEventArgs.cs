using System;
using System.Windows.Forms;

namespace Janus.Windows.UI.Dock
{
	// Token: 0x02000073 RID: 115
	public class MdiTabMouseEventArgs : EventArgs
	{
		// Token: 0x0600108D RID: 4237 RVA: 0x00063BDE File Offset: 0x00061DDE
		internal MdiTabMouseEventArgs(MouseButtons button, int clicks, int x, int y, int delta, UIMdiChildTab tab)
		{
			this.a = tab;
			this.a = button;
			this.a = clicks;
			this.c = x;
			this.d = y;
			this.b = delta;
		}

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x0600108E RID: 4238 RVA: 0x00063C13 File Offset: 0x00061E13
		public int Clicks
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x0600108F RID: 4239 RVA: 0x00063C1B File Offset: 0x00061E1B
		public int Delta
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x06001090 RID: 4240 RVA: 0x00063C23 File Offset: 0x00061E23
		public MouseButtons Button
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x06001091 RID: 4241 RVA: 0x00063C2B File Offset: 0x00061E2B
		public int X
		{
			get
			{
				return this.c;
			}
		}

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x06001092 RID: 4242 RVA: 0x00063C33 File Offset: 0x00061E33
		public int Y
		{
			get
			{
				return this.d;
			}
		}

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x06001093 RID: 4243 RVA: 0x00063C3B File Offset: 0x00061E3B
		public UIMdiChildTab Tab
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x0400061C RID: 1564
		private UIMdiChildTab a;

		// Token: 0x0400061D RID: 1565
		private int a;

		// Token: 0x0400061E RID: 1566
		private int b;

		// Token: 0x0400061F RID: 1567
		private MouseButtons a;

		// Token: 0x04000620 RID: 1568
		private int c;

		// Token: 0x04000621 RID: 1569
		private int d;
	}
}
