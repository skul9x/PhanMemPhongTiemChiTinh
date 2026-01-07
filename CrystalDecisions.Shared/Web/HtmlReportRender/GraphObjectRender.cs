using System;
using System.Text;
using System.Web.UI;
using CrystalDecisions.CrystalReports.ViewerObjectModel;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x02000216 RID: 534
	internal class GraphObjectRender : ImageObjectRender
	{
		// Token: 0x06000C9F RID: 3231 RVA: 0x0002EE70 File Offset: 0x0002DE70
		protected override void PreRender(ReportObjectInstance reportObject, ReportContentRender topRender, CrystalHtmlTextWriter writer)
		{
			if (ReportObjectRender.IsNetscape6Up)
			{
				writer.AddStyleAttribute("cursor", "hand");
			}
			else
			{
				writer.AddStyleAttribute("cursor", "pointer");
			}
		}

		// Token: 0x06000CA0 RID: 3232 RVA: 0x0002EEB0 File Offset: 0x0002DEB0
		protected override void RenderContent(ImageObjectInstance imageObject, ReportContentRender topRender, CrystalHtmlTextWriter writer, string imageName)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("map");
			stringBuilder.Append(DateTime.Now.Ticks);
			stringBuilder.Append('_');
			stringBuilder.Append(GraphObjectRender.m_nImageN);
			GraphObjectRender.m_nImageN++;
			string text = stringBuilder.ToString();
			writer.AddAttribute(HtmlTextWriterAttribute.Id, text);
			writer.AddAttribute(HtmlTextWriterAttribute.Name, text);
			writer.RenderBeginTag(HtmlTextWriterTag.Map);
			writer.AddAttribute(515, "rect");
			writer.writeCoordsInPixel(0, 0, imageObject.Size.Width, imageObject.Size.Height);
			if (ReportObjectRender.IsNetscape6Up)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Href, "javascript:");
			}
			string text2 = this.GetOnClickValue(imageObject, topRender);
			if (ReportObjectRender.IsNetscape6Up)
			{
				text2 += ";return false;";
			}
			writer.AddAttribute(HtmlTextWriterAttribute.Onclick, text2);
			if (topRender.EnableToolTips && ReportObjectRender.IsValid(imageObject.ToolTip))
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Alt, imageObject.ToolTip);
			}
			writer.RenderBeginTag(HtmlTextWriterTag.Area);
			writer.RenderEndTag();
			writer.RenderEndTag();
			if (topRender.DesignTimeRender)
			{
				writer.AddAttribute("src", imageName, false);
			}
			else
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Src, imageName);
			}
			writer.writeAttributeInPixels(HtmlTextWriterAttribute.Width, imageObject.Size.Width);
			writer.writeAttributeInPixels(HtmlTextWriterAttribute.Height, imageObject.Size.Height);
			writer.AddAttribute(516, "#" + text);
			if (topRender.EnableToolTips && ReportObjectRender.IsValid(imageObject.ToolTip))
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Alt, imageObject.ToolTip);
			}
			writer.AddAttribute(HtmlTextWriterAttribute.Border, "0");
			writer.RenderBeginTag(HtmlTextWriterTag.Img);
			writer.RenderEndTag();
		}

		// Token: 0x06000CA1 RID: 3233 RVA: 0x0002F09C File Offset: 0x0002E09C
		protected virtual string GetOnClickValue(ImageObjectInstance imageObject, ReportContentRender topRender)
		{
			return string.Empty;
		}

		// Token: 0x0400129A RID: 4762
		protected static int m_nImageN = 0;
	}
}
