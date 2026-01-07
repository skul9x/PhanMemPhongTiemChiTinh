using System;
using System.Collections;
using System.Text;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x0200023D RID: 573
	internal class SubreportObjectRender32 : SubreportObjectRender
	{
		// Token: 0x06000E0A RID: 3594 RVA: 0x00039B6C File Offset: 0x00038B6C
		protected override int GetReportObjectTag(ReportObjectInstance reportObject)
		{
			return 500;
		}

		// Token: 0x06000E0B RID: 3595 RVA: 0x00039B84 File Offset: 0x00038B84
		protected override bool NeedRenderEndTag(ReportObjectInstance reportObject)
		{
			return true;
		}

		// Token: 0x06000E0C RID: 3596 RVA: 0x00039B98 File Offset: 0x00038B98
		protected override string BuildDrilldownValue(SubreportObjectInstance subreportObject, ReportContentRender topRender)
		{
			ReportPageRender reportPageRender = (ReportPageRender)topRender;
			int value = subreportObject.Offset.X + subreportObject.Size.Width / 2 + this.SectionOffsetInPage.X;
			int value2 = subreportObject.Offset.Y + subreportObject.Size.Height / 2 + this.SectionOffsetInPage.Y;
			string text = subreportObject.DisplayString;
			if (!ReportObjectRender.IsValid(text))
			{
				text = subreportObject.SubreportName;
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("0");
			stringBuilder.Append(":");
			stringBuilder.Append(Convert.ToBase64String(Encoding.UTF8.GetBytes(subreportObject.SubreportName)));
			stringBuilder.Append(":");
			stringBuilder.Append(Convert.ToBase64String(Encoding.UTF8.GetBytes(subreportObject.DataContext)));
			stringBuilder.Append(":");
			stringBuilder.Append(reportPageRender.PageNumber);
			stringBuilder.Append(":");
			stringBuilder.Append(value);
			stringBuilder.Append("-");
			stringBuilder.Append(value2);
			Hashtable hashtable = new Hashtable();
			hashtable["subrpt"] = stringBuilder.ToString();
			hashtable["drillname"] = text;
			return SharedUtils.UrlEncodeDictionary(hashtable);
		}
	}
}
