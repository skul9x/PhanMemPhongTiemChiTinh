using System;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x0200022E RID: 558
	internal class PageTableRow32 : PageTableElement32
	{
		// Token: 0x1700034A RID: 842
		// (get) Token: 0x06000D38 RID: 3384 RVA: 0x00033A08 File Offset: 0x00032A08
		public PageTableCells32 Cells
		{
			get
			{
				return this.m_Cells;
			}
		}

		// Token: 0x040012C5 RID: 4805
		private PageTableCells32 m_Cells = new PageTableCells32();
	}
}
