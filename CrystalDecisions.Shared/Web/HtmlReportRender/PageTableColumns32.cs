using System;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x0200022D RID: 557
	internal class PageTableColumns32 : PageTableElements32
	{
		// Token: 0x17000349 RID: 841
		public PageTableColumn32 this[int index]
		{
			get
			{
				return (PageTableColumn32)this.m_Elements[index];
			}
		}

		// Token: 0x06000D35 RID: 3381 RVA: 0x00033967 File Offset: 0x00032967
		public void Add(PageTableColumn32 col)
		{
			this.m_Elements.Add(col);
		}

		// Token: 0x06000D36 RID: 3382 RVA: 0x00033978 File Offset: 0x00032978
		public override void Sort()
		{
			base.Sort();
			double num = (double)this[base.Count - 1].Offset;
			for (int i = 0; i < base.Count - 1; i++)
			{
				this[i].Percent = (double)(this[i + 1].Offset - this[i].Offset) * 100.0 / num;
			}
		}
	}
}
