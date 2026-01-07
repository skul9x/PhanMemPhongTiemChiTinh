using System;

namespace CrystalDecisions.Web
{
	// Token: 0x0200000F RID: 15
	public class NavigateEventArgs : ViewerEventArgs
	{
		// Token: 0x06000078 RID: 120 RVA: 0x00003E4A File Offset: 0x00002E4A
		public NavigateEventArgs()
		{
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00003E6E File Offset: 0x00002E6E
		internal NavigateEventArgs(int curPageN, int newPageN, string sGroupPath)
		{
			this.m_nCurPageN = curPageN;
			this.m_nNewPageN = newPageN;
			this.m_sGroupPath = sGroupPath;
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600007A RID: 122 RVA: 0x00003EA8 File Offset: 0x00002EA8
		public int CurrentPageNumber
		{
			get
			{
				return this.m_nCurPageN;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600007B RID: 123 RVA: 0x00003EC0 File Offset: 0x00002EC0
		public int NewPageNumber
		{
			get
			{
				return this.m_nNewPageN;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600007C RID: 124 RVA: 0x00003ED8 File Offset: 0x00002ED8
		public string GroupPath
		{
			get
			{
				return this.m_sGroupPath;
			}
		}

		// Token: 0x0400008A RID: 138
		private int m_nCurPageN = 0;

		// Token: 0x0400008B RID: 139
		private int m_nNewPageN = 0;

		// Token: 0x0400008C RID: 140
		private string m_sGroupPath = string.Empty;
	}
}
