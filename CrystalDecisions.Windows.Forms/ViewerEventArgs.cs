using System;

namespace CrystalDecisions.Windows.Forms
{
	// Token: 0x02000016 RID: 22
	public class ViewerEventArgs : EventArgs
	{
		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000163 RID: 355 RVA: 0x00008694 File Offset: 0x00007694
		// (set) Token: 0x06000164 RID: 356 RVA: 0x000086AC File Offset: 0x000076AC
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

		// Token: 0x04000050 RID: 80
		private bool m_bHandled = false;
	}
}
