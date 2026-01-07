using System;
using System.Text;
using System.Web.UI;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x02000233 RID: 563
	internal class SubreportObjectRender : ReportObjectRender
	{
		// Token: 0x06000D7E RID: 3454 RVA: 0x00034848 File Offset: 0x00033848
		protected override int GetReportObjectTag(ReportObjectInstance reportObject)
		{
			SubreportObjectInstance subreportObjectInstance = (SubreportObjectInstance)reportObject;
			int result;
			if (subreportObjectInstance.IsOnDemandSubreport)
			{
				result = 500;
			}
			else
			{
				result = 501;
			}
			return result;
		}

		// Token: 0x06000D7F RID: 3455 RVA: 0x0003487C File Offset: 0x0003387C
		protected override bool NeedRenderEndTag(ReportObjectInstance reportObject)
		{
			SubreportObjectInstance subreportObjectInstance = (SubreportObjectInstance)reportObject;
			return subreportObjectInstance.IsOnDemandSubreport;
		}

		// Token: 0x06000D80 RID: 3456 RVA: 0x0003489B File Offset: 0x0003389B
		protected override void PreRender(ReportObjectInstance reportObject, ReportContentRender topRender, CrystalHtmlTextWriter writer)
		{
		}

		// Token: 0x06000D81 RID: 3457 RVA: 0x000348A0 File Offset: 0x000338A0
		protected override void RenderContent(ReportObjectInstance reportObject, ReportContentRender topRender, CrystalHtmlTextWriter writer)
		{
			if (!(reportObject is SubreportObjectInstance))
			{
				throw new ArgumentException(SharedSys.GetString("ID_InvalidReportObject"));
			}
			SubreportObjectInstance subreportObjectInstance = (SubreportObjectInstance)reportObject;
			if (subreportObjectInstance.IsOnDemandSubreport)
			{
				string styleSheetName = subreportObjectInstance.ObjectFormat.StyleSheetName;
				bool bHasStyleSheet = ReportObjectRender.IsValid(styleSheetName);
				int num = subreportObjectInstance.Size.Width;
				if (ReportObjectRender.HasSomeBorders(subreportObjectInstance.Adornment))
				{
					num -= 75;
				}
				RenderDetailTagEvent ev = new RenderDetailTagEvent(writer, true);
				base.OnBeforeRenderDetailTag(ev);
				writer.writeAttributeInPixels(519, num);
				writer.AddAttribute(518, "0");
				writer.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0");
				writer.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0");
				writer.RenderBeginTag(HtmlTextWriterTag.Table);
				writer.RenderBeginTag(HtmlTextWriterTag.Tr);
				this.addFontClassAttribute(subreportObjectInstance.FontColor, styleSheetName, topRender.FontColorManager, writer);
				this.addHAlignmentAttribute(subreportObjectInstance.ObjectFormat, bHasStyleSheet, writer);
				writer.RenderBeginTag(HtmlTextWriterTag.Td);
				if (topRender.EnableDrilldown)
				{
					string value = this.BuildDrilldownValue(subreportObjectInstance, topRender);
					BeforeRenderDrilldownEvent beforeRenderDrilldownEvent = new BeforeRenderDrilldownEvent();
					beforeRenderDrilldownEvent.Value = value;
					topRender.OnBeforeRenderDrilldown(beforeRenderDrilldownEvent);
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append(topRender.SubreportDrilldownPrefix);
					stringBuilder.Append(beforeRenderDrilldownEvent.Value);
					stringBuilder.Append(topRender.SubreportDrilldownSuffix);
					writer.AddAttribute(HtmlTextWriterAttribute.Href, stringBuilder.ToString());
					this.addFontClassAttribute(subreportObjectInstance.FontColor, styleSheetName, topRender.FontColorManager, writer);
					writer.RenderBeginTag(HtmlTextWriterTag.A);
				}
				string text = subreportObjectInstance.DisplayString;
				if (!ReportObjectRender.IsValid(text))
				{
					text = subreportObjectInstance.SubreportName;
				}
				writer.Write(text);
				if (topRender.EnableDrilldown)
				{
					writer.RenderEndTag();
				}
				writer.RenderEndTag();
				writer.RenderEndTag();
				writer.RenderEndTag();
				RenderDetailTagEvent ev2 = new RenderDetailTagEvent(writer, true);
				base.OnAfterRenderDetailTag(ev2);
			}
			else
			{
				subreportObjectInstance.SubreportPage.Size = subreportObjectInstance.Size;
				if (topRender.OutputSchema == HtmlOutputSchema.Html40)
				{
					SubreportPageRender subreportPageRender = new SubreportPageRender();
					this.BeforeSubreportPageRender(subreportObjectInstance, topRender);
					bool enableDrilldown = topRender.EnableDrilldown;
					if (enableDrilldown && !ReportObjectRender.IsNetscape4)
					{
						RenderDetailTagEvent ev = new RenderDetailTagEvent(writer, true);
						base.OnBeforeRenderDetailTag(ev);
						writer.AddAttribute(HtmlTextWriterAttribute.Onclick, this.GetDrilldownString(subreportObjectInstance, topRender));
						if (ReportObjectRender.IsIELessThan6)
						{
							writer.AddStyleAttribute("cursor", "hand");
						}
						else
						{
							writer.AddStyleAttribute("cursor", "pointer");
						}
						writer.RenderBeginTag(HtmlTextWriterTag.Div);
					}
					topRender.EnableDrilldown = false;
					subreportPageRender.Render(subreportObjectInstance.SubreportPage, topRender, writer);
					topRender.EnableDrilldown = enableDrilldown;
					if (enableDrilldown && !ReportObjectRender.IsNetscape4)
					{
						writer.RenderEndTag();
						RenderDetailTagEvent ev2 = new RenderDetailTagEvent(writer, true);
						base.OnAfterRenderDetailTag(ev2);
					}
					this.AfterSubreportPageRender(subreportObjectInstance, topRender);
				}
				else
				{
					PageRender32 pageRender = new PageRender32();
					pageRender.Render(subreportObjectInstance.SubreportPage, topRender, writer);
				}
			}
		}

		// Token: 0x06000D82 RID: 3458 RVA: 0x00034BDC File Offset: 0x00033BDC
		protected virtual string GetDrilldownString(SubreportObjectInstance rptObj, ReportContentRender topRender)
		{
			string value = this.BuildDrilldownValue(rptObj, topRender);
			BeforeRenderDrilldownEvent beforeRenderDrilldownEvent = new BeforeRenderDrilldownEvent();
			beforeRenderDrilldownEvent.Value = value;
			topRender.OnBeforeRenderDrilldown(beforeRenderDrilldownEvent);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(topRender.SubreportDrilldownPrefix);
			stringBuilder.Append(beforeRenderDrilldownEvent.Value);
			stringBuilder.Append(topRender.SubreportDrilldownSuffix);
			return stringBuilder.ToString();
		}

		// Token: 0x06000D83 RID: 3459 RVA: 0x00034C40 File Offset: 0x00033C40
		protected virtual void BeforeSubreportPageRender(SubreportObjectInstance subreportObject, ReportContentRender topRender)
		{
		}

		// Token: 0x06000D84 RID: 3460 RVA: 0x00034C43 File Offset: 0x00033C43
		protected virtual void AfterSubreportPageRender(SubreportObjectInstance subreportObject, ReportContentRender topRender)
		{
		}

		// Token: 0x06000D85 RID: 3461 RVA: 0x00034C48 File Offset: 0x00033C48
		protected virtual string BuildDrilldownValue(SubreportObjectInstance subreportObject, ReportContentRender topRender)
		{
			return string.Empty;
		}
	}
}
