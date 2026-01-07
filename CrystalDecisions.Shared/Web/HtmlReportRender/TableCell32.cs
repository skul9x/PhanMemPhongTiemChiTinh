using System;
using System.Web.UI;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x0200021A RID: 538
	internal class TableCell32 : PageTableElement32
	{
		// Token: 0x1700032D RID: 813
		// (get) Token: 0x06000CB6 RID: 3254 RVA: 0x0002FF60 File Offset: 0x0002EF60
		// (set) Token: 0x06000CB7 RID: 3255 RVA: 0x0002FF78 File Offset: 0x0002EF78
		public int RowSpan
		{
			get
			{
				return this.m_nRowSpan;
			}
			set
			{
				this.m_nRowSpan = value;
			}
		}

		// Token: 0x1700032E RID: 814
		// (get) Token: 0x06000CB8 RID: 3256 RVA: 0x0002FF84 File Offset: 0x0002EF84
		// (set) Token: 0x06000CB9 RID: 3257 RVA: 0x0002FF9C File Offset: 0x0002EF9C
		public int ColSpan
		{
			get
			{
				return this.m_nColSpan;
			}
			set
			{
				this.m_nColSpan = value;
			}
		}

		// Token: 0x06000CBA RID: 3258 RVA: 0x0002FFA8 File Offset: 0x0002EFA8
		internal virtual void OnBeforeRenderObjectTag(object source, BeforeRenderObjectTagEvent ev)
		{
			ev.Writer.AddAttribute(HtmlTextWriterAttribute.Nowrap, "true");
			if (this.ColSpan > 1)
			{
				ev.Writer.AddAttribute(HtmlTextWriterAttribute.Colspan, this.ColSpan.ToString());
			}
			if (this.RowSpan > 1)
			{
				ev.Writer.AddAttribute(HtmlTextWriterAttribute.Rowspan, this.RowSpan.ToString());
			}
			ev.NeedIdAttribute = false;
			ev.NeedStyleAttribute = false;
			ev.AlwaysNeedAlignAttribute = true;
			ev.NeedAlignAttributeWhenNoBorders = false;
		}

		// Token: 0x06000CBB RID: 3259 RVA: 0x00030045 File Offset: 0x0002F045
		internal virtual void OnBeforeRenderDetailTag(object source, RenderDetailTagEvent ev)
		{
		}

		// Token: 0x06000CBC RID: 3260 RVA: 0x00030048 File Offset: 0x0002F048
		internal virtual void OnAfterRenderDetailTag(object source, RenderDetailTagEvent ev)
		{
		}

		// Token: 0x0400129E RID: 4766
		private int m_nColSpan = 1;

		// Token: 0x0400129F RID: 4767
		private int m_nRowSpan = 1;
	}
}
