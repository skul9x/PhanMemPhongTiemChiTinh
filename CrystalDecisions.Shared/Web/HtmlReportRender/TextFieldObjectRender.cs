using System;
using System.Text;
using CrystalDecisions.CrystalReports.ViewerObjectModel;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x02000235 RID: 565
	internal class TextFieldObjectRender : TextObjectRender
	{
		// Token: 0x06000D94 RID: 3476 RVA: 0x00035D58 File Offset: 0x00034D58
		protected override string GetHyperLinkUrl(ReportContentRender topRender, ReportObjectInstance reportObj)
		{
			string result = null;
			if (base.HasHyperLink(reportObj))
			{
				result = base.GetHyperLinkUrl(topRender, reportObj);
			}
			else if (topRender.EnableDrilldown && reportObj.canDrillDown() && ReportObjectRender.IsValid(reportObj.DataContext) && !ReportObjectRender.isCurrentDataContext(reportObj, topRender))
			{
				string value = this.BuildDrilldownValue(reportObj);
				BeforeRenderDrilldownEvent beforeRenderDrilldownEvent = new BeforeRenderDrilldownEvent();
				beforeRenderDrilldownEvent.Value = value;
				topRender.OnBeforeRenderDrilldown(beforeRenderDrilldownEvent);
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(topRender.DrilldownPrefix);
				stringBuilder.Append(beforeRenderDrilldownEvent.Value);
				stringBuilder.Append(topRender.DrilldownSuffix);
				result = stringBuilder.ToString();
			}
			return result;
		}
	}
}
