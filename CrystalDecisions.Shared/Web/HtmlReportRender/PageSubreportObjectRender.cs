using System;
using System.Collections;
using System.Text;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x02000237 RID: 567
	internal class PageSubreportObjectRender : SubreportObjectRender
	{
		// Token: 0x06000D98 RID: 3480 RVA: 0x00035F80 File Offset: 0x00034F80
		protected override void BeforeSubreportPageRender(SubreportObjectInstance subreportObject, ReportContentRender topRender)
		{
			ReportPageRender reportPageRender = (ReportPageRender)topRender;
			this.m_nOriOffsetX = reportPageRender.PageXOffset;
			this.m_nOriOffsetY = reportPageRender.PageYOffset;
			this.m_bOriNeedRenderPageSection = reportPageRender.NeedRenderPageSection;
			reportPageRender.PageXOffset = this.ParentOffsetXInTwips + subreportObject.Offset.X;
			reportPageRender.PageYOffset = this.ParentOffsetYInTwips + subreportObject.Offset.Y;
			reportPageRender.NeedRenderPageSection = true;
		}

		// Token: 0x06000D99 RID: 3481 RVA: 0x00035FF4 File Offset: 0x00034FF4
		protected override void AfterSubreportPageRender(SubreportObjectInstance subreportObject, ReportContentRender topRender)
		{
			ReportPageRender reportPageRender = (ReportPageRender)topRender;
			reportPageRender.PageXOffset = this.m_nOriOffsetX;
			reportPageRender.PageYOffset = this.m_nOriOffsetY;
			reportPageRender.NeedRenderPageSection = this.m_bOriNeedRenderPageSection;
		}

		// Token: 0x06000D9A RID: 3482 RVA: 0x00036030 File Offset: 0x00035030
		protected override string BuildDrilldownValue(SubreportObjectInstance subreportObject, ReportContentRender topRender)
		{
			ReportPageRender reportPageRender = (ReportPageRender)topRender;
			int value = subreportObject.Offset.X + this.SectionOffsetInPage.X;
			int value2 = subreportObject.Offset.Y + this.SectionOffsetInPage.Y;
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

		// Token: 0x040012E7 RID: 4839
		protected int m_nOriOffsetX = 0;

		// Token: 0x040012E8 RID: 4840
		protected int m_nOriOffsetY = 0;

		// Token: 0x040012E9 RID: 4841
		private bool m_bOriNeedRenderPageSection = true;
	}
}
