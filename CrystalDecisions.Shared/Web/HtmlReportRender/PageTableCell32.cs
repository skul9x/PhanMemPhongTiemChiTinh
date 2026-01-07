using System;
using System.Drawing;
using System.Web.UI;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x02000229 RID: 553
	internal class PageTableCell32 : TableCell32
	{
		// Token: 0x17000344 RID: 836
		// (get) Token: 0x06000D20 RID: 3360 RVA: 0x000334A4 File Offset: 0x000324A4
		// (set) Token: 0x06000D21 RID: 3361 RVA: 0x000334BC File Offset: 0x000324BC
		public ReportObjectInstance ReportObject
		{
			get
			{
				return this.m_ReportObect;
			}
			set
			{
				this.m_ReportObect = value;
			}
		}

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x06000D22 RID: 3362 RVA: 0x000334C8 File Offset: 0x000324C8
		// (set) Token: 0x06000D23 RID: 3363 RVA: 0x000334E0 File Offset: 0x000324E0
		public TwipPoint SectionOffsetInPage
		{
			get
			{
				return this.m_lSectionOffsetInPageInTwip;
			}
			set
			{
				this.m_lSectionOffsetInPageInTwip = value;
			}
		}

		// Token: 0x06000D24 RID: 3364 RVA: 0x000334EC File Offset: 0x000324EC
		internal override void OnBeforeRenderDetailTag(object source, RenderDetailTagEvent ev)
		{
			bool flag = ReportObjectRender.HasSomeBorders(this.ReportObject.Adornment);
			bool flag2 = ReportObjectRender.HasColor(this.ReportObject.Adornment.BackColor);
			if (flag || flag2)
			{
				ev.Writer.writeAttributeInPixels(HtmlTextWriterAttribute.Height, this.ReportObject.Size.Height);
				if (flag)
				{
					ev.Writer.writeAttributeInPixels(HtmlTextWriterAttribute.Border, this.ReportObject.Adornment.LineWidth);
					ev.Writer.AddAttribute(HtmlTextWriterAttribute.Bordercolor, ColorTranslator.ToHtml(this.ReportObject.Adornment.ForeColor));
				}
				if (flag2)
				{
					ev.Writer.AddAttribute(HtmlTextWriterAttribute.Bgcolor, ColorTranslator.ToHtml(this.ReportObject.Adornment.BackColor));
				}
				if (!ev.CanSupportAdornment)
				{
					ev.Writer.writeAttributeInPixels(HtmlTextWriterAttribute.Width, this.ReportObject.Size.Width);
					ev.Writer.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0");
					ev.Writer.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0");
					ev.Writer.RenderBeginTag(HtmlTextWriterTag.Table);
					ev.Writer.RenderBeginTag(HtmlTextWriterTag.Tr);
					ev.Writer.RenderBeginTag(HtmlTextWriterTag.Td);
				}
			}
		}

		// Token: 0x06000D25 RID: 3365 RVA: 0x00033640 File Offset: 0x00032640
		internal override void OnAfterRenderDetailTag(object source, RenderDetailTagEvent ev)
		{
			bool flag = ReportObjectRender.HasSomeBorders(this.ReportObject.Adornment);
			bool flag2 = ReportObjectRender.HasColor(this.ReportObject.Adornment.BackColor);
			if (flag || flag2)
			{
				if (!ev.CanSupportAdornment)
				{
					ev.Writer.RenderEndTag();
					ev.Writer.RenderEndTag();
					ev.Writer.RenderEndTag();
				}
			}
		}

		// Token: 0x040012C1 RID: 4801
		private ReportObjectInstance m_ReportObect = null;

		// Token: 0x040012C2 RID: 4802
		private TwipPoint m_lSectionOffsetInPageInTwip;
	}
}
