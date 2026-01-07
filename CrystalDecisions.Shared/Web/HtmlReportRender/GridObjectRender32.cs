using System;
using System.Drawing;
using System.Web.UI;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x02000218 RID: 536
	internal class GridObjectRender32 : ReportObjectRender
	{
		// Token: 0x06000CAA RID: 3242 RVA: 0x0002F410 File Offset: 0x0002E410
		protected override void PreRender(ReportObjectInstance reportObject, ReportContentRender topRender, CrystalHtmlTextWriter writer)
		{
			if (!(reportObject is GridObjectInstance))
			{
				throw new ArgumentException(SharedSys.GetString("ID_InvalidReportObject"));
			}
			GridObjectInstance gridObject = (GridObjectInstance)reportObject;
			this.CreateTable(gridObject);
			this.InitCells(gridObject);
			this.MarkFakeCells(gridObject);
		}

		// Token: 0x06000CAB RID: 3243 RVA: 0x0002F45C File Offset: 0x0002E45C
		protected override void RenderContent(ReportObjectInstance reportObject, ReportContentRender topRender, CrystalHtmlTextWriter writer)
		{
			if (!(reportObject is GridObjectInstance))
			{
				throw new ArgumentException(SharedSys.GetString("ID_InvalidReportObject"));
			}
			RenderDetailTagEvent ev = new RenderDetailTagEvent(writer, false);
			base.OnBeforeRenderDetailTag(ev);
			GridObjectInstance gridObjectInstance = (GridObjectInstance)reportObject;
			if (gridObjectInstance.GridLineInstances.Count > 0)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Border, "1");
				writer.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0");
			}
			writer.AddAttribute(HtmlTextWriterAttribute.Width, "100%");
			writer.AddAttribute(HtmlTextWriterAttribute.Height, "100%");
			writer.RenderBeginTag(HtmlTextWriterTag.Table);
			string value = (100f / (float)this.m_Table.Rows.Count).ToString() + "%";
			for (int i = 0; i < this.m_Table.Rows.Count; i++)
			{
				PageTableCells32 cells = this.m_Table.Rows[i].Cells;
				writer.AddAttribute(HtmlTextWriterAttribute.Height, value);
				writer.RenderBeginTag(HtmlTextWriterTag.Tr);
				for (int j = 0; j < cells.Count; j++)
				{
					GridTableCell32 gridTableCell = (GridTableCell32)cells[j];
					if (!gridTableCell.IsSpaned)
					{
						if (!gridTableCell.IsFake)
						{
							if (gridTableCell.ColSpan > 1)
							{
								writer.AddAttribute(HtmlTextWriterAttribute.Colspan, gridTableCell.ColSpan.ToString());
							}
							if (gridTableCell.RowSpan > 1)
							{
								writer.AddAttribute(HtmlTextWriterAttribute.Rowspan, gridTableCell.RowSpan.ToString());
							}
							if (ReportObjectRender.HasColor(gridTableCell.BackGroundColor))
							{
								writer.AddAttribute(HtmlTextWriterAttribute.Bgcolor, ColorTranslator.ToHtml(gridTableCell.BackGroundColor));
							}
						}
						if (gridTableCell.ReportObjects.Count == 0)
						{
							writer.RenderBeginTag(HtmlTextWriterTag.Td);
							writer.RenderEndTag();
						}
						else
						{
							writer.AddAttribute(HtmlTextWriterAttribute.Nowrap, "true");
							writer.RenderBeginTag(HtmlTextWriterTag.Td);
							writer.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0");
							writer.AddAttribute(HtmlTextWriterAttribute.Width, "100%");
							writer.RenderBeginTag(HtmlTextWriterTag.Table);
							for (int k = 0; k < gridTableCell.ReportObjects.Count; k++)
							{
								writer.RenderBeginTag(HtmlTextWriterTag.Tr);
								ReportObjectRender reportObjectRender = ReportContentRender.CreateObjectRender(gridTableCell.ReportObjects[k], topRender);
								if (reportObjectRender != null)
								{
									reportObjectRender.Render(gridTableCell.ReportObjects[k], topRender, writer);
								}
								writer.RenderEndTag();
							}
							writer.RenderEndTag();
							writer.RenderEndTag();
						}
					}
				}
				writer.RenderEndTag();
			}
			writer.RenderEndTag();
			RenderDetailTagEvent ev2 = new RenderDetailTagEvent(writer, false);
			base.OnAfterRenderDetailTag(ev2);
		}

		// Token: 0x06000CAC RID: 3244 RVA: 0x0002F760 File Offset: 0x0002E760
		protected void GetObjectColNandRowN(ReportObjectInstance reportObjectInGrid, out int colN, out int rowN)
		{
			colN = (rowN = 0);
			switch (reportObjectInGrid.Kind)
			{
			case ReportObjectInstanceKind.FieldInstanceInGridObject:
				colN = (int)((FieldInstanceInGridObject)reportObjectInGrid).ColumnNumber;
				rowN = (int)((FieldInstanceInGridObject)reportObjectInGrid).RowNumber;
				break;
			case ReportObjectInstanceKind.NumericFieldInstanceInGridObject:
				colN = ((NumericFieldInstanceInGridObject)reportObjectInGrid).ColumnNumber;
				rowN = ((NumericFieldInstanceInGridObject)reportObjectInGrid).RowNumber;
				break;
			case ReportObjectInstanceKind.TextInstanceInGridObject:
			case ReportObjectInstanceKind.TextFieldInstanceInGridObject:
				colN = (int)((TextInstanceInGridObject)reportObjectInGrid).ColumnNumber;
				rowN = (int)((TextInstanceInGridObject)reportObjectInGrid).RowNumber;
				break;
			}
		}

		// Token: 0x06000CAD RID: 3245 RVA: 0x0002F7FC File Offset: 0x0002E7FC
		private void CreateTable(GridObjectInstance gridObject)
		{
			int num = 0;
			int num2 = 0;
			for (int i = 0; i < gridObject.ReportObjectInstances.Count; i++)
			{
				ReportObjectInstance reportObjectInGrid = gridObject.ReportObjectInstances[i];
				int num3 = 0;
				int num4 = 0;
				this.GetObjectColNandRowN(reportObjectInGrid, out num3, out num4);
				if (num < num3)
				{
					num = num3;
				}
				if (num2 < num4)
				{
					num2 = num4;
				}
			}
			for (int j = 0; j <= num2; j++)
			{
				PageTableRow32 pageTableRow = new PageTableRow32();
				pageTableRow.Offset = j;
				this.m_Table.Rows.Add(pageTableRow);
				for (int k = 0; k <= num; k++)
				{
					GridTableCell32 gridTableCell = new GridTableCell32();
					gridTableCell.Offset = k;
					pageTableRow.Cells.Add(gridTableCell);
				}
			}
		}

		// Token: 0x06000CAE RID: 3246 RVA: 0x0002F8E8 File Offset: 0x0002E8E8
		private void InitCells(GridObjectInstance gridObject)
		{
			PageTableRows32 rows = this.m_Table.Rows;
			for (int i = 0; i < gridObject.ReportObjectInstances.Count; i++)
			{
				ReportObjectInstance reportObjectInstance = gridObject.ReportObjectInstances[i];
				int index = 0;
				int j = 0;
				this.GetObjectColNandRowN(reportObjectInstance, out index, out j);
				GridTableCell32 gridTableCell = (GridTableCell32)rows[j].Cells[index];
				gridTableCell.ReportObjects.Add(reportObjectInstance);
			}
			GridRowColumnAreas rowColumnAreas = gridObject.RowColumnAreas;
			int num = -1;
			int k = 0;
			while (k < rowColumnAreas.Count)
			{
				if (rowColumnAreas[k].IsForRow)
				{
					if (rowColumnAreas[k].GrandTotal)
					{
						num = k;
					}
					else if ((int)rowColumnAreas[k].RowOrColumnNumber < this.m_Table.Rows.Count)
					{
						PageTableRow32 pageTableRow = this.m_Table.Rows[(int)rowColumnAreas[k].RowOrColumnNumber];
						for (int l = 0; l < pageTableRow.Cells.Count; l++)
						{
							pageTableRow.Cells[l].BackGroundColor = rowColumnAreas[k].BackColor;
						}
					}
				}
				IL_153:
				k++;
				continue;
				goto IL_153;
			}
			for (k = 0; k < rowColumnAreas.Count; k++)
			{
				if (!rowColumnAreas[k].IsForRow && ReportObjectRender.HasColor(rowColumnAreas[k].BackColor))
				{
					for (int l = 0; l < this.m_Table.Rows.Count; l++)
					{
						this.m_Table.Rows[l].Cells[(int)rowColumnAreas[k].RowOrColumnNumber].BackGroundColor = rowColumnAreas[k].BackColor;
					}
				}
			}
			if (num > -1)
			{
				if ((int)rowColumnAreas[num].RowOrColumnNumber < this.m_Table.Rows.Count)
				{
					this.m_Table.Rows[(int)rowColumnAreas[num].RowOrColumnNumber].BackGroundColor = rowColumnAreas[num].BackColor;
				}
			}
			for (k = 0; k < rowColumnAreas.Count; k++)
			{
				if (rowColumnAreas[k] is GridRowColumnLabel)
				{
					GridRowColumnLabel gridRowColumnLabel = (GridRowColumnLabel)rowColumnAreas[k];
					if ((int)gridRowColumnLabel.StartRowN < this.m_Table.Rows.Count && (int)gridRowColumnLabel.EndRowN < this.m_Table.Rows.Count && (int)gridRowColumnLabel.StartColumnN < this.m_Table.Rows[(int)gridRowColumnLabel.StartRowN].Cells.Count && (int)gridRowColumnLabel.EndColumnN < this.m_Table.Rows[(int)gridRowColumnLabel.StartRowN].Cells.Count)
					{
						for (int j = (int)gridRowColumnLabel.StartRowN; j <= (int)gridRowColumnLabel.EndRowN; j++)
						{
							for (int l = (int)gridRowColumnLabel.StartColumnN; l <= (int)gridRowColumnLabel.EndColumnN; l++)
							{
								this.m_Table.Rows[j].Cells[l].BackGroundColor = gridRowColumnLabel.BackColor;
								((GridTableCell32)this.m_Table.Rows[j].Cells[l]).IsSpaned = true;
							}
						}
						this.m_Table.Rows[(int)gridRowColumnLabel.StartRowN].Cells[(int)gridRowColumnLabel.StartColumnN].RowSpan = (int)(gridRowColumnLabel.EndRowN - gridRowColumnLabel.StartRowN + 1);
						this.m_Table.Rows[(int)gridRowColumnLabel.StartRowN].Cells[(int)gridRowColumnLabel.StartColumnN].ColSpan = (int)(gridRowColumnLabel.EndColumnN - gridRowColumnLabel.StartColumnN + 1);
						((GridTableCell32)this.m_Table.Rows[(int)gridRowColumnLabel.StartRowN].Cells[(int)gridRowColumnLabel.StartColumnN]).IsSpaned = false;
					}
				}
			}
		}

		// Token: 0x06000CAF RID: 3247 RVA: 0x0002FDD0 File Offset: 0x0002EDD0
		private void MarkFakeCells(GridObjectInstance gridObject)
		{
			GridRowColumnAreas rowColumnAreas = gridObject.RowColumnAreas;
			int num = 10000;
			int num2 = 10000;
			for (int i = 0; i < rowColumnAreas.Count; i++)
			{
				if (rowColumnAreas[i] is GridRowColumnLabel)
				{
					GridRowColumnLabel gridRowColumnLabel = (GridRowColumnLabel)rowColumnAreas[i];
					if ((int)gridRowColumnLabel.StartColumnN < num)
					{
						num = (int)gridRowColumnLabel.StartColumnN;
					}
					if ((int)gridRowColumnLabel.StartRowN < num2)
					{
						num2 = (int)gridRowColumnLabel.StartRowN;
					}
				}
			}
			if (num == 10000)
			{
				num = 0;
			}
			if (num2 == 10000)
			{
				num2 = 0;
			}
			for (int i = 0; i < num2; i++)
			{
				for (int j = 0; j < num; j++)
				{
					((GridTableCell32)this.m_Table.Rows[i].Cells[j]).IsFake = true;
				}
			}
		}

		// Token: 0x0400129B RID: 4763
		private PageLayoutTable32 m_Table = new PageLayoutTable32();
	}
}
