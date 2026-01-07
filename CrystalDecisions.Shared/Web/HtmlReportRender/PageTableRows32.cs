using System;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x0200022F RID: 559
	internal class PageTableRows32 : PageTableElements32
	{
		// Token: 0x1700034B RID: 843
		public PageTableRow32 this[int index]
		{
			get
			{
				return (PageTableRow32)this.m_Elements[index];
			}
		}

		// Token: 0x06000D3B RID: 3387 RVA: 0x00033A4F File Offset: 0x00032A4F
		public void Add(PageTableRow32 row)
		{
			this.m_Elements.Add(row);
		}
	}
}
