using System;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x0200022C RID: 556
	internal class PageTableColumn32 : PageTableElement32
	{
		// Token: 0x17000348 RID: 840
		// (get) Token: 0x06000D31 RID: 3377 RVA: 0x00033914 File Offset: 0x00032914
		// (set) Token: 0x06000D32 RID: 3378 RVA: 0x0003392C File Offset: 0x0003292C
		public double Percent
		{
			get
			{
				return this.m_lPercent;
			}
			set
			{
				this.m_lPercent = value;
			}
		}

		// Token: 0x040012C4 RID: 4804
		private double m_lPercent = 0.0;
	}
}
