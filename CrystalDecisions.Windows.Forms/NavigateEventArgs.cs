using System;

namespace CrystalDecisions.Windows.Forms
{
	// Token: 0x02000017 RID: 23
	public class NavigateEventArgs : ViewerEventArgs
	{
		// Token: 0x06000166 RID: 358 RVA: 0x000086C6 File Offset: 0x000076C6
		public NavigateEventArgs()
		{
		}

		// Token: 0x06000167 RID: 359 RVA: 0x000086DF File Offset: 0x000076DF
		public NavigateEventArgs(int curPageN, int newPageN)
		{
			this.m_nCurPageN = curPageN;
			this.m_nNewPageN = newPageN;
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000168 RID: 360 RVA: 0x00008708 File Offset: 0x00007708
		public int CurrentPageNumber
		{
			get
			{
				return this.m_nCurPageN;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000169 RID: 361 RVA: 0x00008720 File Offset: 0x00007720
		public int NewPageNumber
		{
			get
			{
				return this.m_nNewPageN;
			}
		}

		// Token: 0x04000051 RID: 81
		private int m_nCurPageN = 0;

		// Token: 0x04000052 RID: 82
		private int m_nNewPageN = 0;
	}
}
