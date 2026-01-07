using System;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x02000226 RID: 550
	internal class PageRender
	{
		// Token: 0x17000342 RID: 834
		// (get) Token: 0x06000D11 RID: 3345 RVA: 0x00032324 File Offset: 0x00031324
		// (set) Token: 0x06000D12 RID: 3346 RVA: 0x0003233C File Offset: 0x0003133C
		public virtual int RenderedPageHeight
		{
			get
			{
				return this.m_renderedPageHeight;
			}
			set
			{
				this.m_renderedPageHeight = value;
			}
		}

		// Token: 0x06000D13 RID: 3347 RVA: 0x00032348 File Offset: 0x00031348
		public void Render(PageObject page, ReportContentRender topRender, CrystalHtmlTextWriter writer)
		{
			if (topRender is ReportPageRender)
			{
				this.RenderedPageHeight = 0;
				int pageXOffset = ((ReportPageRender)topRender).PageXOffset;
				int pageYOffset = ((ReportPageRender)topRender).PageYOffset;
				int topMargin = 0;
				int bottomMargin = 0;
				if (!((ReportPageRender)topRender).NeedRenderPageSection)
				{
					this.getPageSectionOffset(page, ref topMargin, ref bottomMargin);
				}
				BoxObjectRender boxObjectRender = new BoxObjectRender();
				boxObjectRender.ParentOffsetXInTwips = pageXOffset;
				boxObjectRender.ParentOffsetYInTwips = pageYOffset;
				boxObjectRender.RightClipInTwips = pageXOffset + page.Size.Width;
				boxObjectRender.BottomClipInTwips = pageYOffset + page.Size.Height;
				int i = 0;
				int num = page.boxInstancesN;
				while (i < num)
				{
					BoxObjectInstance boxObjectInstance = page.getBoxObjectInstance(i);
					if (boxObjectInstance != null)
					{
						bool flag = false;
						int y = boxObjectInstance.TopLeft.Y;
						int y2 = boxObjectInstance.BottomRight.Y;
						if (!((ReportPageRender)topRender).NeedRenderPageSection)
						{
							this.getAdjustBoxY(boxObjectInstance, topMargin, bottomMargin, ref y, ref y2, ref flag);
						}
						if (!flag)
						{
							int y3 = boxObjectInstance.TopLeft.Y;
							int y4 = boxObjectInstance.BottomRight.Y;
							boxObjectInstance.TopLeft = new TwipPoint(boxObjectInstance.TopLeft.X, y);
							boxObjectInstance.BottomRight = new TwipPoint(boxObjectInstance.BottomRight.X, y2);
							boxObjectRender.Render(boxObjectInstance, topRender, writer);
							boxObjectInstance.TopLeft = new TwipPoint(boxObjectInstance.TopLeft.X, y3);
							boxObjectInstance.BottomRight = new TwipPoint(boxObjectInstance.BottomRight.X, y4);
						}
					}
					i++;
				}
				LineObjectRender lineObjectRender = new LineObjectRender();
				lineObjectRender.ParentOffsetXInTwips = pageXOffset;
				lineObjectRender.ParentOffsetYInTwips = pageYOffset;
				lineObjectRender.RightClipInTwips = pageXOffset + page.Size.Width;
				lineObjectRender.BottomClipInTwips = pageYOffset + page.Size.Height;
				i = 0;
				num = page.lineInstancesN;
				while (i < num)
				{
					LineObjectInstance lineObjectInstance = page.getLineObjectInstance(i);
					if (lineObjectInstance != null)
					{
						bool flag = false;
						int y = lineObjectInstance.TopLeft.Y;
						int y2 = lineObjectInstance.BottomRight.Y;
						if (!((ReportPageRender)topRender).NeedRenderPageSection)
						{
							this.getAdjustLineY(lineObjectInstance, topMargin, bottomMargin, ref y, ref y2, ref flag);
						}
						if (!flag)
						{
							int y3 = lineObjectInstance.TopLeft.Y;
							int y4 = lineObjectInstance.BottomRight.Y;
							lineObjectInstance.TopLeft = new TwipPoint(lineObjectInstance.TopLeft.X, y);
							lineObjectInstance.BottomRight = new TwipPoint(lineObjectInstance.BottomRight.X, y2);
							lineObjectRender.Render(lineObjectInstance, topRender, writer);
							lineObjectInstance.TopLeft = new TwipPoint(lineObjectInstance.TopLeft.X, y3);
							lineObjectInstance.BottomRight = new TwipPoint(lineObjectInstance.BottomRight.X, y4);
						}
					}
					i++;
				}
				SectionInstances sectionInstances = page.SectionInstances;
				int num2 = 0;
				SectionRender sectionRender = new SectionRender();
				if (sectionInstances.Count > 0)
				{
					((ReportPageRender)topRender).HtmlPageWidth += sectionInstances[0].Size.Width;
				}
				int num3 = 0;
				i = 0;
				num = sectionInstances.Count;
				while (i < num)
				{
					SectionInstance sectionInstance = sectionInstances[i];
					if (((ReportPageRender)topRender).NeedRenderPageSection)
					{
						goto IL_3F2;
					}
					if ((page.PageNumber == 1 || sectionInstance.Kind != AreaSectionKind.PageHeader) && (page.LastPage || sectionInstance.Kind != AreaSectionKind.PageFooter))
					{
						goto IL_3F2;
					}
					num2 += sectionInstance.Size.Height;
					IL_458:
					i++;
					continue;
					IL_3F2:
					if (num3 < sectionInstance.Size.Height + sectionInstance.OffsetInPage.Y)
					{
						num3 = sectionInstance.Size.Height + sectionInstance.OffsetInPage.Y - num2;
						this.RenderedPageHeight = num3;
					}
					sectionRender.OffsetAdjustY = num2;
					sectionRender.Render(sectionInstance, topRender, writer);
					goto IL_458;
				}
				((ReportPageRender)topRender).HtmlPageHeight += this.RenderedPageHeight;
			}
		}

		// Token: 0x06000D14 RID: 3348 RVA: 0x000327DC File Offset: 0x000317DC
		protected virtual void getAdjustLineY(LineObjectInstance line, int topMargin, int bottomMargin, ref int newTopY, ref int newBottomY, ref bool bSkip)
		{
			if (line != null)
			{
				newTopY = line.TopLeft.Y - topMargin;
				newBottomY = line.BottomRight.Y - topMargin;
				if (line.TopLeft.Y == line.BottomRight.Y)
				{
					if ((line.TopLeft.Y <= topMargin && line.BottomRight.Y <= topMargin) || (line.TopLeft.Y >= bottomMargin && line.BottomRight.Y >= bottomMargin))
					{
						bSkip = true;
					}
					else
					{
						bSkip = false;
					}
				}
				else
				{
					bSkip = false;
					if (line.TopLeft.Y <= topMargin)
					{
						newTopY = 0;
					}
					if (line.BottomRight.Y >= bottomMargin)
					{
						newBottomY = -topMargin + bottomMargin;
					}
				}
			}
		}

		// Token: 0x06000D15 RID: 3349 RVA: 0x000328C8 File Offset: 0x000318C8
		protected virtual void getAdjustBoxY(BoxObjectInstance box, int topMargin, int bottomMargin, ref int newTopY, ref int newBottomY, ref bool bSkip)
		{
			if (box != null)
			{
				newTopY = box.TopLeft.Y - topMargin;
				newBottomY = box.BottomRight.Y - topMargin;
				if ((box.TopLeft.Y <= topMargin && box.BottomRight.Y <= topMargin) || (box.TopLeft.Y >= bottomMargin && box.BottomRight.Y >= bottomMargin))
				{
					bSkip = true;
				}
				else
				{
					bSkip = false;
					if (box.TopLeft.Y <= topMargin)
					{
						newTopY = 0;
					}
					if (box.BottomRight.Y >= bottomMargin)
					{
						newBottomY = -topMargin + bottomMargin;
					}
				}
			}
		}

		// Token: 0x06000D16 RID: 3350 RVA: 0x0003298C File Offset: 0x0003198C
		protected virtual void getPageSectionOffset(PageObject page, ref int pageTotalTopOffset, ref int pageTotalBottomOffset)
		{
			pageTotalTopOffset = 0;
			pageTotalBottomOffset = 0;
			int num = 0;
			SectionInstances sectionInstances = page.SectionInstances;
			int i = 0;
			int count = sectionInstances.Count;
			while (i < count)
			{
				SectionInstance sectionInstance = sectionInstances[i];
				if (page.PageNumber != 1 && sectionInstance.Kind == AreaSectionKind.PageHeader)
				{
					pageTotalTopOffset += sectionInstance.Size.Height;
				}
				else if (sectionInstance.Kind != AreaSectionKind.PageFooter && !sectionInstance.IsUnderlaySection)
				{
					num += sectionInstance.Size.Height;
				}
				i++;
			}
			if (page.LastPage)
			{
				SectionInstance sectionInstance = sectionInstances[sectionInstances.Count - 1];
				pageTotalBottomOffset = sectionInstance.OffsetInPage.Y + sectionInstance.Size.Height;
			}
			else
			{
				pageTotalBottomOffset = pageTotalTopOffset + num;
			}
		}

		// Token: 0x040012BC RID: 4796
		private int m_renderedPageHeight = 0;
	}
}
