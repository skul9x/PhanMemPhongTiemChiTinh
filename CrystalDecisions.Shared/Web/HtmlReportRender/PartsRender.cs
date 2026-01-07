using System;
using System.Text;
using System.Web.UI;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x02000246 RID: 582
	internal class PartsRender
	{
		// Token: 0x06000E4D RID: 3661 RVA: 0x0003AA48 File Offset: 0x00039A48
		public virtual void Render(PageObject page, ReportContentRender topRender, CrystalHtmlTextWriter writer)
		{
			if (topRender is ReportPartsRender)
			{
				ReportPartsRender topRender2 = (ReportPartsRender)topRender;
				string value = this.HasBorder ? "1" : "0";
				writer.AddAttribute(HtmlTextWriterAttribute.Border, value);
				writer.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "5");
				writer.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0");
				writer.RenderBeginTag(HtmlTextWriterTag.Table);
				this.RenderTitle(page, topRender2, writer);
				SectionInstances sectionInstances = page.SectionInstances;
				int i = 0;
				int count = sectionInstances.Count;
				while (i < count)
				{
					writer.RenderBeginTag(HtmlTextWriterTag.Tr);
					SectionInstance sectionInstance = sectionInstances[i];
					ReportObjectInstances reportObjectInstances = sectionInstance.ReportObjectInstances;
					bool flag = false;
					int j = 0;
					int count2 = reportObjectInstances.Count;
					while (j < count2)
					{
						ReportObjectInstance reportObjectInstance = reportObjectInstances[j];
						bool visible = reportObjectInstance.Visible;
						if (reportObjectInstance.ObjectFormat != null)
						{
							visible = reportObjectInstance.ObjectFormat.Visible;
						}
						if (visible)
						{
							bool flag2 = false;
							CrystalHtmlTextWriter crystalHtmlTextWriter;
							if (topRender.OutputSchema == HtmlOutputSchema.Html40 && (reportObjectInstance.Kind == ReportObjectInstanceKind.GridObjectInstance || reportObjectInstance.Kind == ReportObjectInstanceKind.OlapGridObjectInstance))
							{
								flag2 = true;
								crystalHtmlTextWriter = new CrystalHtmlTextWriter(HtmlOutputSchema.Html32);
							}
							else
							{
								crystalHtmlTextWriter = writer;
							}
							if (!reportObjectInstance.HasObjectEnded && !flag)
							{
								writer.Write("<td><table width=\"100%\"><tr>");
								flag = true;
							}
							ReportObjectRender reportObjectRender = ReportContentRender.CreateObjectRender(reportObjectInstance, topRender);
							reportObjectRender.BeforeRenderObjectTag += this.OnBeforeRenderObjectTag;
							reportObjectRender.Render(reportObjectInstance, topRender, crystalHtmlTextWriter);
							if (flag2)
							{
								writer.Write(crystalHtmlTextWriter.ToString());
							}
							if (flag && reportObjectInstance.HasObjectEnded)
							{
								writer.Write("</tr></table></td>");
								flag = false;
							}
						}
						j++;
					}
					writer.RenderEndTag();
					i++;
				}
				this.RenderNavigateLinks(page, topRender2, writer);
				writer.RenderEndTag();
			}
		}

		// Token: 0x17000394 RID: 916
		// (get) Token: 0x06000E4E RID: 3662 RVA: 0x0003AC60 File Offset: 0x00039C60
		// (set) Token: 0x06000E4F RID: 3663 RVA: 0x0003AC78 File Offset: 0x00039C78
		public bool HasBorder
		{
			get
			{
				return this.m_bHasBorder;
			}
			set
			{
				this.m_bHasBorder = value;
			}
		}

		// Token: 0x06000E50 RID: 3664 RVA: 0x0003AC82 File Offset: 0x00039C82
		internal virtual void OnBeforeRenderObjectTag(object source, BeforeRenderObjectTagEvent ev)
		{
			ev.NeedPosSizeAttribute = false;
		}

		// Token: 0x06000E51 RID: 3665 RVA: 0x0003AC90 File Offset: 0x00039C90
		private void RenderTitle(PageObject page, ReportPartsRender topRender, CrystalHtmlTextWriter writer)
		{
			if (topRender.IsDisplayTitle)
			{
				SectionInstances sectionInstances = page.SectionInstances;
				int num = 0;
				if (sectionInstances.Count > 0)
				{
					num = sectionInstances[0].ReportObjectInstances.Count;
				}
				string text = null;
				if (page.PageInfo != null)
				{
					text = page.PageInfo.ReportTitle;
				}
				if (text != null && text.Length > 0)
				{
					writer.RenderBeginTag(HtmlTextWriterTag.Tr);
					writer.AddAttribute(HtmlTextWriterAttribute.Align, "center");
					if (num > 1)
					{
						writer.AddAttribute(HtmlTextWriterAttribute.Colspan, num.ToString());
					}
					writer.AddAttribute(HtmlTextWriterAttribute.Border, "0");
					writer.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0");
					writer.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0");
					writer.RenderBeginTag(HtmlTextWriterTag.Td);
					writer.RenderBeginTag(HtmlTextWriterTag.B);
					writer.Write(text);
					writer.RenderEndTag();
					writer.RenderEndTag();
					writer.RenderEndTag();
				}
			}
		}

		// Token: 0x06000E52 RID: 3666 RVA: 0x0003ADA0 File Offset: 0x00039DA0
		private void RenderNavigateLinks(PageObject page, ReportPartsRender topRender, CrystalHtmlTextWriter writer)
		{
			SectionInstances sectionInstances = page.SectionInstances;
			int num = 0;
			if (sectionInstances.Count > 0)
			{
				num = sectionInstances[0].ReportObjectInstances.Count;
			}
			if (topRender.HasPrevButton || topRender.HasNextButton)
			{
				writer.RenderBeginTag(HtmlTextWriterTag.Tr);
				writer.AddAttribute(HtmlTextWriterAttribute.Align, "center");
				if (num > 1)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Colspan, num.ToString());
				}
				writer.AddAttribute(HtmlTextWriterAttribute.Border, "0");
				writer.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0");
				writer.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0");
				writer.RenderBeginTag(HtmlTextWriterTag.Td);
			}
			if (topRender.HasPrevButton)
			{
				this.RenderNavigatePrev(topRender, writer);
			}
			if (topRender.HasNextButton)
			{
				this.RenderNavigateNext(topRender, writer);
			}
			if (topRender.HasPrevButton || topRender.HasNextButton)
			{
				writer.RenderEndTag();
				writer.RenderEndTag();
			}
		}

		// Token: 0x06000E53 RID: 3667 RVA: 0x0003AEAC File Offset: 0x00039EAC
		protected virtual void RenderNavigateNext(ReportPartsRender topRender, CrystalHtmlTextWriter output)
		{
			if (topRender.PageAdapter != null && topRender.PostBackWriter != null)
			{
				topRender.PageAdapter.RenderPostBackEvent(topRender.PostBackWriter, topRender.PostBackControlID, "navnext", "", SharedSys.GetString("ID_NextPage"));
			}
			else
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("<a href=\"");
				stringBuilder.Append(topRender.DrilldownPrefix);
				stringBuilder.Append("navnext");
				stringBuilder.Append(topRender.DrilldownSuffix);
				stringBuilder.Append("\">");
				stringBuilder.Append(" [");
				stringBuilder.Append(SharedSys.GetString("ID_NextPage"));
				stringBuilder.Append("] ");
				stringBuilder.Append("</a>\r\n");
				string text = stringBuilder.ToString().Replace("&", "&amp;");
				output.Write(text);
			}
		}

		// Token: 0x06000E54 RID: 3668 RVA: 0x0003AFA0 File Offset: 0x00039FA0
		protected virtual void RenderNavigatePrev(ReportPartsRender topRender, CrystalHtmlTextWriter output)
		{
			if (topRender.PageAdapter != null && topRender.PostBackWriter != null)
			{
				topRender.PageAdapter.RenderPostBackEvent(topRender.PostBackWriter, topRender.PostBackControlID, "navprev", "", SharedSys.GetString("ID_PrevPage"));
			}
			else
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("<a href=\"");
				stringBuilder.Append(topRender.DrilldownPrefix);
				stringBuilder.Append("navprev");
				stringBuilder.Append(topRender.DrilldownSuffix);
				stringBuilder.Append("\">");
				stringBuilder.Append(" [");
				stringBuilder.Append(SharedSys.GetString("ID_PrevPage"));
				stringBuilder.Append("] ");
				stringBuilder.Append("</a>\r\n");
				string text = stringBuilder.ToString().Replace("&", "&amp;");
				output.Write(text);
			}
		}

		// Token: 0x0400137D RID: 4989
		private const string ZERO = "0";

		// Token: 0x0400137E RID: 4990
		public const string PART_NAVIGATENEXT = "navnext";

		// Token: 0x0400137F RID: 4991
		public const string PART_NAVIGATEPREV = "navprev";

		// Token: 0x04001380 RID: 4992
		private bool m_bHasBorder = false;
	}
}
