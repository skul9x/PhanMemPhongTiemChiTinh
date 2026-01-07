using System;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x020001BC RID: 444
	public class TabStop
	{
		// Token: 0x17000259 RID: 601
		// (get) Token: 0x0600093B RID: 2363 RVA: 0x000201F0 File Offset: 0x0001F1F0
		// (set) Token: 0x0600093C RID: 2364 RVA: 0x00020208 File Offset: 0x0001F208
		public Alignment Alignment
		{
			get
			{
				return this.m_Alignment;
			}
			set
			{
				this.m_Alignment = value;
			}
		}

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x0600093D RID: 2365 RVA: 0x00020214 File Offset: 0x0001F214
		// (set) Token: 0x0600093E RID: 2366 RVA: 0x0002022C File Offset: 0x0001F22C
		public int XOffset
		{
			get
			{
				return this.m_XOffset;
			}
			set
			{
				this.m_XOffset = value;
			}
		}

		// Token: 0x04001087 RID: 4231
		private Alignment m_Alignment = Alignment.LeftAlign;

		// Token: 0x04001088 RID: 4232
		private int m_XOffset = 0;
	}
}
