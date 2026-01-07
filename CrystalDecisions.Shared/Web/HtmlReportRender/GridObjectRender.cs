using System;
using System.Drawing;
using System.Web.UI;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x02000217 RID: 535
	internal class GridObjectRender : ReportObjectRender
	{
		// Token: 0x06000CA4 RID: 3236 RVA: 0x0002F0C8 File Offset: 0x0002E0C8
		protected override int GetReportObjectTag(ReportObjectInstance reportObject)
		{
			return 501;
		}

		// Token: 0x06000CA5 RID: 3237 RVA: 0x0002F0E0 File Offset: 0x0002E0E0
		protected override bool NeedRenderEndTag(ReportObjectInstance reportObject)
		{
			return false;
		}

		// Token: 0x06000CA6 RID: 3238 RVA: 0x0002F0F3 File Offset: 0x0002E0F3
		protected override void PreRender(ReportObjectInstance reportObject, ReportContentRender topRender, CrystalHtmlTextWriter writer)
		{
			this.Z_Index = 15;
		}

		// Token: 0x06000CA7 RID: 3239 RVA: 0x0002F100 File Offset: 0x0002E100
		protected override void RenderContent(ReportObjectInstance reportObject, ReportContentRender topRender, CrystalHtmlTextWriter writer)
		{
			if (!(reportObject is GridObjectInstance))
			{
				throw new ArgumentException(SharedSys.GetString("ID_InvalidReportObject"));
			}
			GridObjectInstance gridObjectInstance = (GridObjectInstance)reportObject;
			for (int i = 0; i < gridObjectInstance.RowColumnAreas.Count; i++)
			{
				GridRowColumnArea gridRowColumnArea = gridObjectInstance.RowColumnAreas[i];
				this.RenderGridRowColumnArea(gridRowColumnArea, gridObjectInstance.Offset, writer);
			}
			for (int j = 0; j < gridObjectInstance.ReportObjectInstances.Count; j++)
			{
				ReportObjectInstance reportObjectInstance = gridObjectInstance.ReportObjectInstances[j];
				ReportObjectRender reportObjectRender = ReportContentRender.CreateObjectRender(reportObjectInstance, topRender);
				reportObjectRender.RightClipInTwips = this.RightClipInTwips;
				reportObjectRender.BottomClipInTwips = this.BottomClipInTwips;
				reportObjectRender.ParentOffsetXInTwips = this.ParentOffsetXInTwips + gridObjectInstance.Offset.X;
				reportObjectRender.ParentOffsetYInTwips = this.ParentOffsetYInTwips + gridObjectInstance.Offset.Y;
				reportObjectRender.Render(reportObjectInstance, topRender, writer);
			}
			for (int k = 0; k < gridObjectInstance.GridLineInstances.Count; k++)
			{
				LineObjectInstance lineObject = gridObjectInstance.GridLineInstances[k];
				new LineObjectRender
				{
					Z_Index = 30,
					RightClipInTwips = this.RightClipInTwips,
					BottomClipInTwips = this.BottomClipInTwips,
					ParentOffsetXInTwips = this.ParentOffsetXInTwips + gridObjectInstance.Offset.X,
					ParentOffsetYInTwips = this.ParentOffsetYInTwips + gridObjectInstance.Offset.Y
				}.Render(lineObject, topRender, writer);
			}
		}

		// Token: 0x06000CA8 RID: 3240 RVA: 0x0002F2A8 File Offset: 0x0002E2A8
		protected virtual void RenderGridRowColumnArea(GridRowColumnArea gridRowColumnArea, TwipPoint offset, CrystalHtmlTextWriter writer)
		{
			if (ReportObjectRender.HasColor(gridRowColumnArea.BackColor))
			{
				if (gridRowColumnArea.GrandTotal)
				{
					if (gridRowColumnArea.IsForRow)
					{
						writer.AddStyleAttribute(500, (this.Z_Index + 3).ToString());
					}
					else
					{
						writer.AddStyleAttribute(500, (this.Z_Index + 3).ToString());
					}
				}
				else
				{
					writer.AddStyleAttribute(500, (this.Z_Index + 2).ToString());
				}
				int leftInTwips = gridRowColumnArea.Offset.X + this.ParentOffsetXInTwips + offset.X;
				int topInTwips = gridRowColumnArea.Offset.Y + this.ParentOffsetYInTwips + offset.Y;
				writer.writeTwipsClipRect(0, 0, gridRowColumnArea.Size.Height, gridRowColumnArea.Size.Width);
				writer.writeTwipsPosition(topInTwips, leftInTwips);
				writer.writeTwipsSize(gridRowColumnArea.Size.Width, gridRowColumnArea.Size.Height);
				writer.AddStyleAttribute(HtmlTextWriterStyle.BackgroundColor, ColorTranslator.ToHtml(gridRowColumnArea.BackColor));
				writer.AddStyleAttribute(519, ColorTranslator.ToHtml(gridRowColumnArea.BackColor));
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				writer.RenderEndTag();
			}
		}
	}
}
