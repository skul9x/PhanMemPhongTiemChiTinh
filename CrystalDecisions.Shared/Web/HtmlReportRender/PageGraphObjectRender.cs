using System;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x02000236 RID: 566
	internal class PageGraphObjectRender : GraphObjectRender
	{
		// Token: 0x06000D96 RID: 3478 RVA: 0x00035E1C File Offset: 0x00034E1C
		protected override string GetOnClickValue(ImageObjectInstance imageObject, ReportContentRender topRender)
		{
			string text = string.Empty;
			PageInfo pageInfo = ((ReportPageRender)topRender).PageInfo;
			string result;
			if (pageInfo != null)
			{
				TotallerNodeID drillDownInfo = pageInfo.DrillDownInfo;
				if (drillDownInfo != null)
				{
					text = SharedUtils.ConvertIntArrayToString(drillDownInfo.GroupPath);
				}
				else
				{
					text = imageObject.DataContext;
				}
				int value = 0;
				int value2 = 0;
				if (!((ReportPageRender)topRender).IsForReportParts)
				{
					value = imageObject.Offset.X + this.SectionOffsetInPage.X;
					value2 = imageObject.Offset.Y + this.SectionOffsetInPage.Y;
				}
				ReportPartBookmark reportPartBookmark = imageObject.ReportPartBookmark;
				string text2 = null;
				if (reportPartBookmark != null)
				{
					text2 = reportPartBookmark.ObjectName;
				}
				if (text2 == null)
				{
					text2 = string.Empty;
				}
				result = string.Format("{0}(event,'{1}','{2}','{3}','{4}','{5}','{6}')", new object[]
				{
					topRender.GraphDrilldownFunctionName,
					imageObject.ObjectName,
					text,
					Convert.ToString(value),
					Convert.ToString(value2),
					((ReportPageRender)topRender).PageNumber,
					text2
				});
			}
			else
			{
				result = string.Empty;
			}
			return result;
		}

		// Token: 0x040012E6 RID: 4838
		private const string ONCLICK = "{0}(event,'{1}','{2}','{3}','{4}','{5}','{6}')";
	}
}
