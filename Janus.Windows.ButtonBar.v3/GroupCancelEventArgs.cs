using System;

namespace Janus.Windows.ButtonBar
{
	// Token: 0x0200005B RID: 91
	public class GroupCancelEventArgs : EventArgs
	{
		// Token: 0x060004E3 RID: 1251 RVA: 0x0002334B File Offset: 0x0002154B
		internal GroupCancelEventArgs(ButtonBarGroup group)
		{
			this.a = group;
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x060004E4 RID: 1252 RVA: 0x0002335A File Offset: 0x0002155A
		public ButtonBarGroup Group
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x060004E5 RID: 1253 RVA: 0x00023362 File Offset: 0x00021562
		// (set) Token: 0x060004E6 RID: 1254 RVA: 0x0002336A File Offset: 0x0002156A
		public bool Cancel
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x040002D9 RID: 729
		private ButtonBarGroup a;

		// Token: 0x040002DA RID: 730
		private bool a;
	}
}
