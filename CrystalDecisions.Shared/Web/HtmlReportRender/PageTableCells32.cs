using System;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x0200022B RID: 555
	internal class PageTableCells32 : PageTableElements32
	{
		// Token: 0x17000347 RID: 839
		public TableCell32 this[int index]
		{
			get
			{
				return (TableCell32)this.m_Elements[index];
			}
		}

		// Token: 0x06000D2F RID: 3375 RVA: 0x000338E7 File Offset: 0x000328E7
		public void Add(TableCell32 cell)
		{
			this.m_Elements.Add(cell);
		}
	}
}
