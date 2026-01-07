using System;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Windows.Forms
{
	// Token: 0x02000018 RID: 24
	public class SearchEventArgs : ViewerEventArgs
	{
		// Token: 0x0600016A RID: 362 RVA: 0x00008738 File Offset: 0x00007738
		public SearchEventArgs()
		{
		}

		// Token: 0x0600016B RID: 363 RVA: 0x0000875F File Offset: 0x0000775F
		public SearchEventArgs(string textToSearch, int pageN)
		{
			this.m_sTextToSearch = textToSearch;
			this.m_nPageN = pageN;
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x0600016C RID: 364 RVA: 0x00008794 File Offset: 0x00007794
		// (set) Token: 0x0600016D RID: 365 RVA: 0x000087AC File Offset: 0x000077AC
		public string TextToSearch
		{
			get
			{
				return this.m_sTextToSearch;
			}
			set
			{
				this.m_sTextToSearch = value;
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x0600016E RID: 366 RVA: 0x000087B8 File Offset: 0x000077B8
		// (set) Token: 0x0600016F RID: 367 RVA: 0x000087D0 File Offset: 0x000077D0
		public int PageNumberToBeginSearch
		{
			get
			{
				return this.m_nPageN;
			}
			set
			{
				this.m_nPageN = value;
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000170 RID: 368 RVA: 0x000087DC File Offset: 0x000077DC
		// (set) Token: 0x06000171 RID: 369 RVA: 0x000087F4 File Offset: 0x000077F4
		public SearchDirection Direction
		{
			get
			{
				return this.m_Direction;
			}
			set
			{
				this.m_Direction = value;
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000172 RID: 370 RVA: 0x00008800 File Offset: 0x00007800
		// (set) Token: 0x06000173 RID: 371 RVA: 0x00008818 File Offset: 0x00007818
		internal bool SearchEnd
		{
			get
			{
				return this.m_bSearchEnd;
			}
			set
			{
				this.m_bSearchEnd = value;
			}
		}

		// Token: 0x04000053 RID: 83
		private string m_sTextToSearch = null;

		// Token: 0x04000054 RID: 84
		private int m_nPageN = 0;

		// Token: 0x04000055 RID: 85
		private SearchDirection m_Direction = SearchDirection.Forward;

		// Token: 0x04000056 RID: 86
		private bool m_bSearchEnd = false;
	}
}
