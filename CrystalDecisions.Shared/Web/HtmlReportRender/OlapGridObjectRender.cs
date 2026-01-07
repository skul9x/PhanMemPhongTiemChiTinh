using System;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x02000223 RID: 547
	internal class OlapGridObjectRender : ReportObjectRender
	{
		// Token: 0x06000D03 RID: 3331 RVA: 0x00031BB4 File Offset: 0x00030BB4
		protected override int GetReportObjectTag(ReportObjectInstance reportObject)
		{
			return 501;
		}

		// Token: 0x06000D04 RID: 3332 RVA: 0x00031BCC File Offset: 0x00030BCC
		protected override bool NeedRenderEndTag(ReportObjectInstance reportObject)
		{
			return false;
		}

		// Token: 0x06000D05 RID: 3333 RVA: 0x00031BE0 File Offset: 0x00030BE0
		protected override void RenderContent(ReportObjectInstance reportObject, ReportContentRender topRender, CrystalHtmlTextWriter writer)
		{
			if (!(reportObject is OlapGridObjectInstance))
			{
				throw new ArgumentException(SharedSys.GetString("ID_InvalidReportObject"));
			}
			this.ParentOffsetXInTwips += reportObject.Offset.X;
			this.ParentOffsetYInTwips += reportObject.Offset.Y;
			OlapGridObjectInstance olapGridObjectInstance = (OlapGridObjectInstance)reportObject;
			OlapGridSectionHeadInstance olapSectionHead = olapGridObjectInstance.OlapSectionHead;
			this.RenderObjectInOlapGrid(olapSectionHead, topRender, writer);
			for (int i = 0; i < olapSectionHead.ReportObjectInstances.Count; i++)
			{
				ReportObjectInstance reportObject2 = olapSectionHead.ReportObjectInstances[i];
				this.RenderObjectInOlapGrid(reportObject2, topRender, writer);
			}
			this.RenderObjectInOlapGrid(olapGridObjectInstance.GridObjectInstance, topRender, writer);
		}

		// Token: 0x06000D06 RID: 3334 RVA: 0x00031C9C File Offset: 0x00030C9C
		protected virtual void RenderObjectInOlapGrid(ReportObjectInstance reportObject, ReportContentRender topRender, CrystalHtmlTextWriter writer)
		{
			ReportObjectRender reportObjectRender = ReportContentRender.CreateObjectRender(reportObject, topRender);
			reportObjectRender.RightClipInTwips = this.RightClipInTwips;
			reportObjectRender.BottomClipInTwips = this.BottomClipInTwips;
			reportObjectRender.ParentOffsetXInTwips = this.ParentOffsetXInTwips;
			reportObjectRender.ParentOffsetYInTwips = this.ParentOffsetYInTwips;
			reportObjectRender.Render(reportObject, topRender, writer);
		}
	}
}
