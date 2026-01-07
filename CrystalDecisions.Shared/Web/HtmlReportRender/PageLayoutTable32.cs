using System;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x02000225 RID: 549
	internal class PageLayoutTable32
	{
		// Token: 0x06000D0D RID: 3341 RVA: 0x000322BD File Offset: 0x000312BD
		public PageLayoutTable32()
		{
			this.m_Rows = new PageTableRows32();
			this.m_Columns = new PageTableColumns32();
		}

		// Token: 0x17000340 RID: 832
		// (get) Token: 0x06000D0E RID: 3342 RVA: 0x000322E0 File Offset: 0x000312E0
		public PageTableColumns32 Columns
		{
			get
			{
				return this.m_Columns;
			}
		}

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x06000D0F RID: 3343 RVA: 0x000322F8 File Offset: 0x000312F8
		public PageTableRows32 Rows
		{
			get
			{
				return this.m_Rows;
			}
		}

		// Token: 0x040012BA RID: 4794
		private PageTableRows32 m_Rows;

		// Token: 0x040012BB RID: 4795
		private PageTableColumns32 m_Columns;
	}
}
