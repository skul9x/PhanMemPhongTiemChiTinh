using System;
using System.Web.UI;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x02000224 RID: 548
	internal class OlapGridObjectRender32 : GridObjectRender32
	{
		// Token: 0x06000D08 RID: 3336 RVA: 0x00031D08 File Offset: 0x00030D08
		protected override void PreRender(ReportObjectInstance reportObject, ReportContentRender topRender, CrystalHtmlTextWriter writer)
		{
			if (!(reportObject is OlapGridObjectInstance))
			{
				throw new ArgumentException(SharedSys.GetString("ID_InvalidReportObject"));
			}
			OlapGridObjectInstance olapGridObjectInstance = (OlapGridObjectInstance)reportObject;
			this.CreateHeadingTable(olapGridObjectInstance);
			this.CreateHeadingTableCells(olapGridObjectInstance);
			base.PreRender(olapGridObjectInstance.GridObjectInstance, topRender, writer);
		}

		// Token: 0x06000D09 RID: 3337 RVA: 0x00031D5C File Offset: 0x00030D5C
		protected override void RenderContent(ReportObjectInstance reportObject, ReportContentRender topRender, CrystalHtmlTextWriter writer)
		{
			if (!(reportObject is OlapGridObjectInstance))
			{
				throw new ArgumentException(SharedSys.GetString("ID_InvalidReportObject"));
			}
			RenderDetailTagEvent ev = new RenderDetailTagEvent(writer, false);
			base.OnBeforeRenderDetailTag(ev);
			bool flag = this.IsHeadingInSameRow(reportObject);
			writer.AddAttribute(HtmlTextWriterAttribute.Border, "0");
			writer.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0");
			writer.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0");
			writer.AddAttribute(HtmlTextWriterAttribute.Width, "100%");
			writer.RenderBeginTag(HtmlTextWriterTag.Table);
			writer.AddAttribute(HtmlTextWriterAttribute.Align, "left");
			writer.RenderBeginTag(HtmlTextWriterTag.Tr);
			writer.RenderBeginTag(HtmlTextWriterTag.Td);
			PageRender32.RenderTable(this.m_HeadingTable, topRender, writer);
			writer.RenderEndTag();
			if (!flag)
			{
				writer.RenderEndTag();
				writer.AddAttribute(HtmlTextWriterAttribute.Align, "left");
				writer.RenderBeginTag(HtmlTextWriterTag.Tr);
			}
			writer.RenderBeginTag(HtmlTextWriterTag.Td);
			OlapGridObjectInstance olapGridObjectInstance = (OlapGridObjectInstance)reportObject;
			base.RenderContent(olapGridObjectInstance.GridObjectInstance, topRender, writer);
			writer.RenderEndTag();
			writer.RenderEndTag();
			writer.RenderEndTag();
			RenderDetailTagEvent ev2 = new RenderDetailTagEvent(writer, false);
			base.OnAfterRenderDetailTag(ev2);
		}

		// Token: 0x06000D0A RID: 3338 RVA: 0x00031E80 File Offset: 0x00030E80
		private void CreateHeadingTable(OlapGridObjectInstance gridObject)
		{
			OlapGridSectionHeadInstance olapSectionHead = gridObject.OlapSectionHead;
			PageTableColumns32 columns = this.m_HeadingTable.Columns;
			PageTableRows32 rows = this.m_HeadingTable.Rows;
			columns.Add(new PageTableColumn32
			{
				Offset = 0
			});
			rows.Add(new PageTableRow32
			{
				Offset = 0,
				BackGroundColor = olapSectionHead.Adornment.BackColor
			});
			for (int i = 0; i < olapSectionHead.ReportObjectInstances.Count; i++)
			{
				ReportObjectInstance reportObjectInstance = olapSectionHead.ReportObjectInstances[i];
				bool visible = reportObjectInstance.Visible;
				if (reportObjectInstance.ObjectFormat != null)
				{
					visible = reportObjectInstance.ObjectFormat.Visible;
				}
				if (visible)
				{
					columns.Add(new PageTableColumn32
					{
						Offset = reportObjectInstance.Offset.X
					});
					columns.Add(new PageTableColumn32
					{
						Offset = reportObjectInstance.Offset.X + reportObjectInstance.Size.Width
					});
					rows.Add(new PageTableRow32
					{
						Offset = reportObjectInstance.Offset.Y - olapSectionHead.Offset.Y,
						BackGroundColor = olapSectionHead.Adornment.BackColor
					});
					rows.Add(new PageTableRow32
					{
						Offset = reportObjectInstance.Offset.Y + reportObjectInstance.Size.Height,
						BackGroundColor = olapSectionHead.Adornment.BackColor
					});
				}
			}
			columns.Add(new PageTableColumn32
			{
				Offset = olapSectionHead.Size.Width
			});
			rows.Add(new PageTableRow32
			{
				Offset = olapSectionHead.Size.Height,
				BackGroundColor = olapSectionHead.Adornment.BackColor
			});
			columns.Sort();
			rows.Sort();
		}

		// Token: 0x06000D0B RID: 3339 RVA: 0x000320A0 File Offset: 0x000310A0
		private void CreateHeadingTableCells(OlapGridObjectInstance gridObject)
		{
			OlapGridSectionHeadInstance olapSectionHead = gridObject.OlapSectionHead;
			PageTableColumns32 columns = this.m_HeadingTable.Columns;
			PageTableRows32 rows = this.m_HeadingTable.Rows;
			for (int i = 0; i < olapSectionHead.ReportObjectInstances.Count; i++)
			{
				ReportObjectInstance reportObjectInstance = olapSectionHead.ReportObjectInstances[i];
				bool visible = reportObjectInstance.Visible;
				if (reportObjectInstance.ObjectFormat != null)
				{
					visible = reportObjectInstance.ObjectFormat.Visible;
				}
				if (visible)
				{
					int positionIndex = rows.GetPositionIndex(reportObjectInstance.Offset.Y);
					int positionIndex2 = rows.GetPositionIndex(reportObjectInstance.Offset.Y + reportObjectInstance.Size.Height);
					int positionIndex3 = columns.GetPositionIndex(reportObjectInstance.Offset.X);
					int positionIndex4 = columns.GetPositionIndex(reportObjectInstance.Offset.X + reportObjectInstance.Size.Width);
					PageTableCell32 pageTableCell = new PageTableCell32();
					pageTableCell.Offset = positionIndex3;
					pageTableCell.ColSpan = positionIndex4 - positionIndex3;
					pageTableCell.RowSpan = positionIndex2 - positionIndex;
					pageTableCell.ReportObject = reportObjectInstance;
					PageTableCells32 cells = rows[positionIndex].Cells;
					cells.Add(pageTableCell);
					for (int j = positionIndex; j < positionIndex2 - 1; j++)
					{
						PageTableCells32 cells2 = rows[j + 1].Cells;
						cells2.Add(new PageTableCell32
						{
							Offset = positionIndex3,
							ColSpan = pageTableCell.ColSpan
						});
					}
				}
			}
			for (int k = 0; k < rows.Count; k++)
			{
				rows[k].Cells.Sort();
			}
		}

		// Token: 0x06000D0C RID: 3340 RVA: 0x00032274 File Offset: 0x00031274
		private bool IsHeadingInSameRow(ReportObjectInstance reportObject)
		{
			if (!(reportObject is OlapGridObjectInstance))
			{
				throw new ArgumentException(SharedSys.GetString("ID_InvalidReportObject"));
			}
			OlapGridObjectInstance olapGridObjectInstance = (OlapGridObjectInstance)reportObject;
			return olapGridObjectInstance.GridObjectInstance.Offset.Y == 0;
		}

		// Token: 0x040012B9 RID: 4793
		private PageLayoutTable32 m_HeadingTable = new PageLayoutTable32();
	}
}
