using System;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Web
{
	// Token: 0x02000010 RID: 16
	public class SearchEventArgs : ViewerEventArgs
	{
		// Token: 0x0600007D RID: 125 RVA: 0x00003EF0 File Offset: 0x00002EF0
		public SearchEventArgs()
		{
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00003F17 File Offset: 0x00002F17
		internal SearchEventArgs(string textToSearch, int pageN)
		{
			this.m_sTextToSearch = textToSearch;
			this.m_nPageN = pageN;
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x0600007F RID: 127 RVA: 0x00003F4C File Offset: 0x00002F4C
		public string TextToSearch
		{
			get
			{
				return this.m_sTextToSearch;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000080 RID: 128 RVA: 0x00003F64 File Offset: 0x00002F64
		public int PageNumberToBeginSearch
		{
			get
			{
				return this.m_nPageN;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000081 RID: 129 RVA: 0x00003F7C File Offset: 0x00002F7C
		public SearchDirection Direction
		{
			get
			{
				return this.m_Direction;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000082 RID: 130 RVA: 0x00003F94 File Offset: 0x00002F94
		internal bool SearchEnd
		{
			get
			{
				return this.m_bSearchEnd;
			}
		}

		// Token: 0x0400008D RID: 141
		private string m_sTextToSearch = null;

		// Token: 0x0400008E RID: 142
		private int m_nPageN = 0;

		// Token: 0x0400008F RID: 143
		private SearchDirection m_Direction = SearchDirection.Forward;

		// Token: 0x04000090 RID: 144
		private bool m_bSearchEnd = false;
	}
}
