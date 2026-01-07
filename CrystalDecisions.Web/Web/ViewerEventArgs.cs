using System;

namespace CrystalDecisions.Web
{
	// Token: 0x0200000E RID: 14
	public class ViewerEventArgs : EventArgs
	{
		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000075 RID: 117 RVA: 0x00003E18 File Offset: 0x00002E18
		// (set) Token: 0x06000076 RID: 118 RVA: 0x00003E30 File Offset: 0x00002E30
		public bool Handled
		{
			get
			{
				return this.m_bHandled;
			}
			set
			{
				this.m_bHandled = value;
			}
		}

		// Token: 0x04000089 RID: 137
		private bool m_bHandled = false;
	}
}
