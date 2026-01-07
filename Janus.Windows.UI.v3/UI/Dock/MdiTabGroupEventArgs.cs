using System;

namespace Janus.Windows.UI.Dock
{
	// Token: 0x02000076 RID: 118
	public class MdiTabGroupEventArgs : EventArgs
	{
		// Token: 0x0600109A RID: 4250 RVA: 0x00063C5A File Offset: 0x00061E5A
		internal MdiTabGroupEventArgs(UIMdiTabGroup group)
		{
			this.a = group;
		}

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x0600109B RID: 4251 RVA: 0x00063C69 File Offset: 0x00061E69
		public UIMdiTabGroup Group
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x04000623 RID: 1571
		private UIMdiTabGroup a;
	}
}
