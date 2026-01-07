using System;
using System.Web.UI;
using CrystalDecisions.CrystalReports.ViewerObjectModel;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x02000247 RID: 583
	internal class PartGraphObjectRender : GraphObjectRender
	{
		// Token: 0x06000E56 RID: 3670 RVA: 0x0003B0A0 File Offset: 0x0003A0A0
		protected override void RenderContent(ImageObjectInstance imageObject, ReportContentRender topRender, CrystalHtmlTextWriter writer, string imageName)
		{
			if (!this.IsIE4Up())
			{
				writer.AddStyleAttribute("position", "relative");
			}
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			base.RenderContent(imageObject, topRender, writer, imageName);
			writer.RenderEndTag();
		}

		// Token: 0x06000E57 RID: 3671 RVA: 0x0003B0E8 File Offset: 0x0003A0E8
		protected override string GetOnClickValue(ImageObjectInstance imageObject, ReportContentRender topRender)
		{
			ReportPartBookmark reportPartBookmark = imageObject.ReportPartBookmark;
			string text = null;
			if (reportPartBookmark != null)
			{
				text = reportPartBookmark.ObjectName;
			}
			if (text == null)
			{
				text = string.Empty;
			}
			return string.Format("{0}(event,'{1}','{2}','{3}','{4}','{5}','{6}')", new object[]
			{
				topRender.GraphDrilldownFunctionName,
				imageObject.ObjectName,
				imageObject.DataContext,
				string.Empty,
				string.Empty,
				string.Empty,
				text
			});
		}

		// Token: 0x04001381 RID: 4993
		private const string ONCLICK = "{0}(event,'{1}','{2}','{3}','{4}','{5}','{6}')";
	}
}
