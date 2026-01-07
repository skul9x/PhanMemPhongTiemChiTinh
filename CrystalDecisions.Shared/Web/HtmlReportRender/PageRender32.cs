using System;
using System.Drawing;
using System.Web.UI;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x02000228 RID: 552
	internal class PageRender32
	{
		// Token: 0x06000D1A RID: 3354 RVA: 0x00032AA9 File Offset: 0x00031AA9
		protected virtual void PreRender(PageObject page, ReportContentRender topRender)
		{
			this.CreateTable(page, topRender);
			this.CreateCells(page, topRender);
		}

		// Token: 0x06000D1B RID: 3355 RVA: 0x00032ABE File Offset: 0x00031ABE
		public virtual void Render(PageObject page, ReportContentRender topRender, CrystalHtmlTextWriter writer)
		{
			this.PreRender(page, topRender);
			PageRender32.RenderTable(this.m_Table, topRender, writer);
		}

		// Token: 0x06000D1C RID: 3356 RVA: 0x00032AD8 File Offset: 0x00031AD8
		protected virtual void CreateTable(PageObject page, ReportContentRender topRender)
		{
			SectionInstances sectionInstances = page.SectionInstances;
			PageTableColumns32 columns = this.m_Table.Columns;
			PageTableRows32 rows = this.m_Table.Rows;
			int num = 0;
			int i = 0;
			int count = sectionInstances.Count;
			while (i < count)
			{
				SectionInstance sectionInstance = sectionInstances[i];
				if (((ReportPageRender)topRender).NeedRenderPageSection)
				{
					goto IL_99;
				}
				if ((page.PageNumber == 1 || sectionInstance.Kind != AreaSectionKind.PageHeader) && (page.LastPage || sectionInstance.Kind != AreaSectionKind.PageFooter))
				{
					goto IL_99;
				}
				num += sectionInstance.Size.Height;
				IL_2D5:
				i++;
				continue;
				IL_99:
				ReportObjectInstances reportObjectInstances = sectionInstance.ReportObjectInstances;
				columns.Add(new PageTableColumn32
				{
					Offset = sectionInstance.OffsetInPage.X
				});
				rows.Add(new PageTableRow32
				{
					Offset = sectionInstance.OffsetInPage.Y + num,
					BackGroundColor = sectionInstance.BackColor
				});
				for (int j = 0; j < reportObjectInstances.Count; j++)
				{
					ReportObjectInstance reportObjectInstance = reportObjectInstances[j];
					bool visible = reportObjectInstance.Visible;
					if (reportObjectInstance.ObjectFormat != null)
					{
						visible = reportObjectInstance.ObjectFormat.Visible;
					}
					if (visible)
					{
						columns.Add(new PageTableColumn32
						{
							Offset = reportObjectInstance.Offset.X + sectionInstance.OffsetInPage.X
						});
						columns.Add(new PageTableColumn32
						{
							Offset = reportObjectInstance.Offset.X + reportObjectInstance.Size.Width + sectionInstance.OffsetInPage.X
						});
						rows.Add(new PageTableRow32
						{
							Offset = reportObjectInstance.Offset.Y + sectionInstance.OffsetInPage.Y + num,
							BackGroundColor = sectionInstance.BackColor
						});
						rows.Add(new PageTableRow32
						{
							Offset = reportObjectInstance.Offset.Y + reportObjectInstance.Size.Height + sectionInstance.OffsetInPage.Y + num,
							BackGroundColor = sectionInstance.BackColor
						});
					}
				}
				columns.Add(new PageTableColumn32
				{
					Offset = sectionInstance.Size.Width + sectionInstance.OffsetInPage.X
				});
				rows.Add(new PageTableRow32
				{
					Offset = sectionInstance.Size.Height + sectionInstance.OffsetInPage.Y + num,
					BackGroundColor = sectionInstance.BackColor
				});
				goto IL_2D5;
			}
			columns.Sort();
			rows.Sort();
		}

		// Token: 0x06000D1D RID: 3357 RVA: 0x00032DE0 File Offset: 0x00031DE0
		protected virtual void CreateCells(PageObject page, ReportContentRender topRender)
		{
			SectionInstances sectionInstances = page.SectionInstances;
			PageTableColumns32 columns = this.m_Table.Columns;
			PageTableRows32 rows = this.m_Table.Rows;
			int num = 0;
			int i = 0;
			int count = sectionInstances.Count;
			while (i < count)
			{
				SectionInstance sectionInstance = sectionInstances[i];
				if (((ReportPageRender)topRender).NeedRenderPageSection)
				{
					goto IL_99;
				}
				if ((page.PageNumber == 1 || sectionInstance.Kind != AreaSectionKind.PageHeader) && (page.LastPage || sectionInstance.Kind != AreaSectionKind.PageFooter))
				{
					goto IL_99;
				}
				num += sectionInstance.Size.Height;
				IL_25F:
				i++;
				continue;
				IL_99:
				ReportObjectInstances reportObjectInstances = sectionInstance.ReportObjectInstances;
				for (int j = 0; j < reportObjectInstances.Count; j++)
				{
					ReportObjectInstance reportObjectInstance = reportObjectInstances[j];
					bool visible = reportObjectInstance.Visible;
					if (reportObjectInstance.ObjectFormat != null)
					{
						visible = reportObjectInstance.ObjectFormat.Visible;
					}
					if (visible)
					{
						int positionIndex = rows.GetPositionIndex(reportObjectInstance.Offset.Y + sectionInstance.OffsetInPage.Y + num);
						int positionIndex2 = rows.GetPositionIndex(reportObjectInstance.Offset.Y + reportObjectInstance.Size.Height + sectionInstance.OffsetInPage.Y + num);
						int positionIndex3 = columns.GetPositionIndex(reportObjectInstance.Offset.X + sectionInstance.OffsetInPage.X);
						int positionIndex4 = columns.GetPositionIndex(reportObjectInstance.Offset.X + reportObjectInstance.Size.Width + sectionInstance.OffsetInPage.X);
						PageTableCell32 pageTableCell = new PageTableCell32();
						pageTableCell.Offset = positionIndex3;
						pageTableCell.ColSpan = positionIndex4 - positionIndex3;
						pageTableCell.RowSpan = positionIndex2 - positionIndex;
						pageTableCell.ReportObject = reportObjectInstance;
						pageTableCell.SectionOffsetInPage = sectionInstance.OffsetInPage;
						PageTableCells32 cells = rows[positionIndex].Cells;
						cells.Add(pageTableCell);
						for (int k = positionIndex; k < positionIndex2 - 1; k++)
						{
							PageTableCells32 cells2 = rows[k + 1].Cells;
							cells2.Add(new PageTableCell32
							{
								Offset = positionIndex3,
								ColSpan = pageTableCell.ColSpan
							});
						}
					}
				}
				goto IL_25F;
			}
			for (i = 0; i < rows.Count; i++)
			{
				rows[i].Cells.Sort();
			}
		}

		// Token: 0x06000D1E RID: 3358 RVA: 0x00033094 File Offset: 0x00032094
		public static void RenderTable(PageLayoutTable32 table, ReportContentRender topRender, CrystalHtmlTextWriter writer)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Border, "0");
			writer.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0");
			writer.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0");
			writer.AddAttribute(HtmlTextWriterAttribute.Width, "100%");
			writer.RenderBeginTag(HtmlTextWriterTag.Table);
			if (table.Columns.Count > 1)
			{
				writer.RenderBeginTag(HtmlTextWriterTag.Tr);
				for (int i = 0; i < table.Columns.Count - 1; i++)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Width, string.Format("{0:f3}", table.Columns[i].Percent) + "%");
					writer.RenderBeginTag(HtmlTextWriterTag.Td);
					writer.RenderEndTag();
				}
				writer.RenderEndTag();
			}
			for (int i = 0; i < table.Rows.Count - 1; i++)
			{
				PageTableCells32 cells = table.Rows[i].Cells;
				if (cells.Count == 0)
				{
					int num = table.Rows[i + 1].Offset - table.Rows[i].Offset;
					if (num >= 120)
					{
						if (ReportObjectRender.HasColor(table.Rows[i].BackGroundColor))
						{
							writer.AddAttribute(HtmlTextWriterAttribute.Bgcolor, ColorTranslator.ToHtml(table.Rows[i].BackGroundColor));
						}
						writer.RenderBeginTag(HtmlTextWriterTag.Tr);
						int num2 = table.Columns.Count - 1;
						writer.writeAttributeInPixels(HtmlTextWriterAttribute.Height, num);
						if (num2 > 1)
						{
							writer.AddAttribute(HtmlTextWriterAttribute.Colspan, num2.ToString());
						}
						writer.RenderBeginTag(HtmlTextWriterTag.Td);
						writer.Write("&nbsp;");
						writer.RenderEndTag();
						writer.RenderEndTag();
					}
				}
				else
				{
					if (ReportObjectRender.HasColor(table.Rows[i].BackGroundColor))
					{
						writer.AddAttribute(HtmlTextWriterAttribute.Bgcolor, ColorTranslator.ToHtml(table.Rows[i].BackGroundColor));
					}
					writer.RenderBeginTag(HtmlTextWriterTag.Tr);
					int num3 = 0;
					for (int j = 0; j < cells.Count; j++)
					{
						PageTableCell32 pageTableCell = (PageTableCell32)cells[j];
						if (pageTableCell.Offset > num3)
						{
							int num4 = pageTableCell.Offset - num3;
							if (num4 > 1)
							{
								writer.AddAttribute(HtmlTextWriterAttribute.Colspan, num4.ToString());
							}
							writer.RenderBeginTag(HtmlTextWriterTag.Td);
							writer.Write("&nbsp;");
							writer.RenderEndTag();
						}
						num3 = pageTableCell.Offset + pageTableCell.ColSpan;
						if (pageTableCell.ReportObject != null)
						{
							ReportObjectRender reportObjectRender = ReportContentRender.CreateObjectRender(pageTableCell.ReportObject, topRender);
							if (reportObjectRender != null)
							{
								reportObjectRender.BeforeRenderObjectTag += pageTableCell.OnBeforeRenderObjectTag;
								reportObjectRender.BeforeRenderDetailTag += pageTableCell.OnBeforeRenderDetailTag;
								reportObjectRender.AfterRenderDetailTag += pageTableCell.OnAfterRenderDetailTag;
								reportObjectRender.SectionOffsetInPage = pageTableCell.SectionOffsetInPage;
								reportObjectRender.Render(pageTableCell.ReportObject, topRender, writer);
							}
						}
					}
					if (num3 < table.Columns.Count - 1)
					{
						int num2 = table.Columns.Count - 1 - num3;
						if (num2 > 1)
						{
							writer.AddAttribute(HtmlTextWriterAttribute.Colspan, num2.ToString());
						}
						writer.RenderBeginTag(HtmlTextWriterTag.Td);
						writer.Write("&nbsp;");
						writer.RenderEndTag();
					}
					writer.RenderEndTag();
				}
			}
			writer.RenderEndTag();
		}

		// Token: 0x040012BD RID: 4797
		private const string ZERO = "0";

		// Token: 0x040012BE RID: 4798
		private const string PERCENT = "%";

		// Token: 0x040012BF RID: 4799
		private const int MINIMAL_HEIGHT = 120;

		// Token: 0x040012C0 RID: 4800
		private PageLayoutTable32 m_Table = new PageLayoutTable32();
	}
}
