using System;
using System.Text;
using System.Web;
using System.Web.UI;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x02000212 RID: 530
	internal class FieldObjectRender : ReportObjectRender
	{
		// Token: 0x06000C72 RID: 3186 RVA: 0x0002DA60 File Offset: 0x0002CA60
		protected override void RenderContent(ReportObjectInstance reportObject, ReportContentRender topRender, CrystalHtmlTextWriter writer)
		{
			if (!(reportObject is FieldObjectInstance))
			{
				throw new ArgumentException(SharedSys.GetString("ID_InvalidReportObject"));
			}
			FieldObjectInstance fieldObjectInstance = (FieldObjectInstance)reportObject;
			int count = fieldObjectInstance.TextLines.Count;
			if (count == 0)
			{
				writer.Write(" ");
			}
			else
			{
				bool flag = ReportObjectRender.HasSomeBorders(fieldObjectInstance.Adornment);
				string styleSheetName = fieldObjectInstance.ObjectFormat.StyleSheetName;
				bool bHasStyleSheet = ReportObjectRender.IsValid(styleSheetName);
				int num = fieldObjectInstance.Size.Width;
				if (flag)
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
				for (int i = 0; i < count; i++)
				{
					writer.RenderBeginTag(HtmlTextWriterTag.Tr);
					writer.RenderBeginTag(HtmlTextWriterTag.Td);
					base.writeTableAndTr(fieldObjectInstance.Size.Width, writer);
					this.addHAlignmentAttribute(fieldObjectInstance.ObjectFormat, bHasStyleSheet, writer);
					this.RenderNthTextLine(fieldObjectInstance, i, topRender, writer);
					base.closeTableAndTr(writer);
					writer.RenderEndTag();
					writer.RenderEndTag();
				}
				writer.RenderEndTag();
				RenderDetailTagEvent ev2 = new RenderDetailTagEvent(writer, true);
				base.OnAfterRenderDetailTag(ev2);
			}
		}

		// Token: 0x06000C73 RID: 3187 RVA: 0x0002DBDC File Offset: 0x0002CBDC
		protected virtual void RenderNthTextLine(FieldObjectInstance fieldObject, int nLineN, ReportContentRender topRender, CrystalHtmlTextWriter writer)
		{
			if (this.IsIE4Up())
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Nowrap, "true");
			}
			writer.RenderBeginTag(HtmlTextWriterTag.Td);
			this.addFontClassAttribute(fieldObject.FontColor, fieldObject.ObjectFormat.StyleSheetName, topRender.FontColorManager, writer);
			writer.RenderBeginTag(HtmlTextWriterTag.Span);
			string link = this.GetLink(fieldObject, topRender);
			if (base.IsPostBackLink(link) && topRender.PageAdapter != null && topRender.PostBackWriter != null)
			{
				string styleSheetName = fieldObject.ObjectFormat.StyleSheetName;
				bool bHasStyleSheet = ReportObjectRender.IsValid(styleSheetName);
				bool flag = this.writeOverrideFontAttributes(fieldObject.FontColor, bHasStyleSheet, writer);
				if (flag)
				{
					writer.RenderBeginTag(HtmlTextWriterTag.Font);
				}
				topRender.PageAdapter.RenderPostBackEvent(topRender.PostBackWriter, topRender.PostBackControlID, link, "", this.GetNthTextLine(fieldObject, nLineN));
				if (flag)
				{
					writer.RenderEndTag();
				}
			}
			else
			{
				if (link != null && link.Length > 0)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Href, link);
					string linkTarget = this.GetLinkTarget(fieldObject, topRender);
					if (linkTarget != null && linkTarget.Length > 0)
					{
						writer.AddAttribute(HtmlTextWriterAttribute.Target, linkTarget);
					}
					writer.RenderBeginTag(HtmlTextWriterTag.A);
					this.addFontClassAttribute(fieldObject.FontColor, fieldObject.ObjectFormat.StyleSheetName, topRender.FontColorManager, writer);
					writer.RenderBeginTag(HtmlTextWriterTag.Span);
				}
				bool bHasStyleSheet = ReportObjectRender.IsValid(fieldObject.ObjectFormat.StyleSheetName);
				bool flag = this.writeOverrideFontAttributes(fieldObject.FontColor, bHasStyleSheet, writer);
				if (flag)
				{
					writer.RenderBeginTag(HtmlTextWriterTag.Font);
				}
				string text = this.GetNthTextLine(fieldObject, nLineN);
				text = HttpUtility.HtmlEncode(text);
				text = text.Replace(" ", "&nbsp;");
				writer.Write(text);
				if (flag)
				{
					writer.RenderEndTag();
				}
				if (link != null && link.Length > 0)
				{
					writer.RenderEndTag();
					writer.RenderEndTag();
				}
			}
			writer.RenderEndTag();
			writer.RenderEndTag();
		}

		// Token: 0x06000C74 RID: 3188 RVA: 0x0002DE24 File Offset: 0x0002CE24
		protected virtual string GetNthTextLine(FieldObjectInstance fieldObject, int nLineN)
		{
			return (string)fieldObject.TextLines[nLineN];
		}

		// Token: 0x06000C75 RID: 3189 RVA: 0x0002DE48 File Offset: 0x0002CE48
		protected virtual string GetLink(FieldObjectInstance fieldObject, ReportContentRender topRenderer)
		{
			bool flag = base.HasHyperLink(fieldObject);
			string result = null;
			if (flag)
			{
				result = this.GetHyperLinkUrl(topRenderer, fieldObject);
			}
			else if (topRenderer.EnableDrilldown && fieldObject.canDrillDown() && ReportObjectRender.IsValid(fieldObject.DataContext) && !ReportObjectRender.isCurrentDataContext(fieldObject, topRenderer))
			{
				string value = this.BuildDrilldownValue(fieldObject);
				BeforeRenderDrilldownEvent beforeRenderDrilldownEvent = new BeforeRenderDrilldownEvent();
				beforeRenderDrilldownEvent.Value = value;
				topRenderer.OnBeforeRenderDrilldown(beforeRenderDrilldownEvent);
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(topRenderer.DrilldownPrefix);
				stringBuilder.Append(beforeRenderDrilldownEvent.Value);
				stringBuilder.Append(topRenderer.DrilldownSuffix);
				result = stringBuilder.ToString();
			}
			return result;
		}

		// Token: 0x06000C76 RID: 3190 RVA: 0x0002DF08 File Offset: 0x0002CF08
		protected virtual string GetLinkTarget(FieldObjectInstance fieldObject, ReportContentRender topRenderer)
		{
			bool flag = base.HasHyperLink(fieldObject);
			string result = null;
			if (flag)
			{
				string hyperlinkTarget = topRenderer.HyperlinkTarget;
				if (hyperlinkTarget != null && hyperlinkTarget.Length > 0 && !fieldObject.HasReportPartBookmark())
				{
					result = hyperlinkTarget;
				}
				else
				{
					result = "_self";
				}
			}
			else if (topRenderer.EnableDrilldown && fieldObject.canDrillDown() && ReportObjectRender.IsValid(fieldObject.DataContext) && !ReportObjectRender.isCurrentDataContext(fieldObject, topRenderer))
			{
				string drilldownTarget = topRenderer.DrilldownTarget;
				if (drilldownTarget != null && drilldownTarget.Length > 0)
				{
					result = drilldownTarget;
				}
				else
				{
					result = "_self";
				}
			}
			return result;
		}
	}
}
