using System;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x02000240 RID: 576
	public class StyleSheetManager
	{
		// Token: 0x06000E17 RID: 3607 RVA: 0x0003A0F4 File Offset: 0x000390F4
		public StyleSheetManager()
		{
			if (this.m_fontColorManager == null)
			{
				this.m_fontColorManager = new FontColorManager();
			}
			if (this.m_adornmentManager == null)
			{
				this.m_adornmentManager = new AdornmentManager();
			}
		}

		// Token: 0x06000E18 RID: 3608 RVA: 0x0003A158 File Offset: 0x00039158
		public StyleSheetManager(int styleKind)
		{
			if ((styleKind & 1) != 0)
			{
				this.m_fontColorManager = new FontColorManager();
			}
			if ((styleKind & 2) != 0)
			{
				this.m_adornmentManager = new AdornmentManager();
			}
		}

		// Token: 0x17000385 RID: 901
		// (get) Token: 0x06000E19 RID: 3609 RVA: 0x0003A1B0 File Offset: 0x000391B0
		public FontColorManager FontColorManager
		{
			get
			{
				return this.m_fontColorManager;
			}
		}

		// Token: 0x17000386 RID: 902
		// (get) Token: 0x06000E1A RID: 3610 RVA: 0x0003A1C8 File Offset: 0x000391C8
		public AdornmentManager AdornmentManager
		{
			get
			{
				return this.m_adornmentManager;
			}
		}

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x06000E1B RID: 3611 RVA: 0x0003A1E0 File Offset: 0x000391E0
		// (set) Token: 0x06000E1C RID: 3612 RVA: 0x0003A1F8 File Offset: 0x000391F8
		public bool FirstStyleSheet
		{
			get
			{
				return this.m_firstStyleSheet;
			}
			set
			{
				this.m_firstStyleSheet = value;
			}
		}

		// Token: 0x06000E1D RID: 3613 RVA: 0x0003A204 File Offset: 0x00039204
		public void BuildStyleSheet(object reportContent)
		{
			if (this.m_fontColorManager != null)
			{
				this.m_fontColorManager.Reset();
			}
			if (this.m_adornmentManager != null)
			{
				this.m_adornmentManager.Reset();
			}
			if (reportContent is PageObject)
			{
				PageObject pageObject = (PageObject)reportContent;
				if (this.m_fontColorManager != null)
				{
					this.m_fontColorManager.PageNumber = pageObject.PageNumber;
				}
				if (this.m_adornmentManager != null)
				{
					this.m_adornmentManager.PageNumber = pageObject.PageNumber;
				}
				this.BuildStyleSheetFromPageObject(pageObject);
			}
			else if (reportContent is SectionInstance)
			{
				SectionInstance section = (SectionInstance)reportContent;
				this.BuildStyleSheetFromSection(section);
			}
			else if (reportContent is ReportObjectInstance)
			{
				ReportObjectInstance reportObject = (ReportObjectInstance)reportContent;
				this.BuildStyleSheetFromReportObject(reportObject);
			}
		}

		// Token: 0x06000E1E RID: 3614 RVA: 0x0003A2EC File Offset: 0x000392EC
		protected void BuildStyleSheetFromPageObject(PageObject pageObject)
		{
			for (int i = 0; i < pageObject.SectionInstances.Count; i++)
			{
				SectionInstance section = pageObject.SectionInstances[i];
				this.BuildStyleSheetFromSection(section);
			}
		}

		// Token: 0x06000E1F RID: 3615 RVA: 0x0003A32C File Offset: 0x0003932C
		protected void BuildStyleSheetFromSection(SectionInstance section)
		{
			for (int i = 0; i < section.ReportObjectInstances.Count; i++)
			{
				ReportObjectInstance reportObject = section.ReportObjectInstances[i];
				this.BuildStyleSheetFromReportObject(reportObject);
			}
		}

		// Token: 0x06000E20 RID: 3616 RVA: 0x0003A36C File Offset: 0x0003936C
		protected void BuildStyleSheetFromReportObject(ReportObjectInstance reportObject)
		{
			if (this.m_adornmentManager != null && reportObject.Adornment != null)
			{
				this.m_adornmentManager.AddAdornment(reportObject.Adornment);
			}
			switch (reportObject.Kind)
			{
			case ReportObjectInstanceKind.FieldObjectInstance:
			case ReportObjectInstanceKind.FieldInstanceInGridObject:
			case ReportObjectInstanceKind.NumericFieldObjectInstance:
			case ReportObjectInstanceKind.NumericFieldInstanceInGridObject:
			{
				FieldObjectInstance fieldObjectInstance = (FieldObjectInstance)reportObject;
				if (this.m_fontColorManager != null)
				{
					this.m_fontColorManager.AddFontColor(fieldObjectInstance.FontColor);
				}
				break;
			}
			case ReportObjectInstanceKind.TextObjectInstance:
			case ReportObjectInstanceKind.TextInstanceInGridObject:
			case ReportObjectInstanceKind.TextFieldObjectInstance:
			case ReportObjectInstanceKind.TextFieldInstanceInGridObject:
			{
				TextObjectInstance textObjectInstance = (TextObjectInstance)reportObject;
				for (int i = 0; i < textObjectInstance.Paragraphs.Count; i++)
				{
					Paragraph paragraph = textObjectInstance.Paragraphs[i];
					for (int j = 0; j < paragraph.TextLines.Count; j++)
					{
						TextLine textLine = paragraph.TextLines[j];
						for (int k = 0; k < textLine.ParagraphElements.Count; k++)
						{
							if (this.m_fontColorManager != null)
							{
								this.m_fontColorManager.AddFontColor(textLine.ParagraphElements[k].FontColor);
							}
						}
						for (int l = 0; l < textLine.TabUnits.Count; l++)
						{
							TabUnit tabUnit = textLine.TabUnits[l];
							for (int k = 0; k < tabUnit.ParagraphElements.Count; k++)
							{
								if (this.m_fontColorManager != null)
								{
									this.m_fontColorManager.AddFontColor(tabUnit.ParagraphElements[k].FontColor);
								}
							}
						}
					}
				}
				break;
			}
			case ReportObjectInstanceKind.SubreportObjectInstance:
			{
				SubreportObjectInstance subreportObjectInstance = (SubreportObjectInstance)reportObject;
				if (this.m_fontColorManager != null)
				{
					this.m_fontColorManager.AddFontColor(subreportObjectInstance.FontColor);
				}
				if (subreportObjectInstance.SubreportPage != null)
				{
					this.BuildStyleSheetFromPageObject(subreportObjectInstance.SubreportPage);
				}
				break;
			}
			case ReportObjectInstanceKind.GridObjectInstance:
			{
				GridObjectInstance gridObjectInstance = (GridObjectInstance)reportObject;
				for (int m = 0; m < gridObjectInstance.ReportObjectInstances.Count; m++)
				{
					ReportObjectInstance reportObject2 = gridObjectInstance.ReportObjectInstances[m];
					this.BuildStyleSheetFromReportObject(reportObject2);
				}
				break;
			}
			case ReportObjectInstanceKind.OlapGridObjectInstance:
			{
				OlapGridObjectInstance olapGridObjectInstance = (OlapGridObjectInstance)reportObject;
				OlapGridSectionHeadInstance olapSectionHead = olapGridObjectInstance.OlapSectionHead;
				this.BuildStyleSheetFromReportObject(olapSectionHead);
				for (int n = 0; n < olapSectionHead.ReportObjectInstances.Count; n++)
				{
					ReportObjectInstance reportObject3 = olapSectionHead.ReportObjectInstances[n];
					this.BuildStyleSheetFromReportObject(reportObject3);
				}
				this.BuildStyleSheetFromReportObject(olapGridObjectInstance.GridObjectInstance);
				break;
			}
			}
		}

		// Token: 0x06000E21 RID: 3617 RVA: 0x0003A678 File Offset: 0x00039678
		public void RenderStyleSheet(CrystalHtmlTextWriter writer)
		{
			if (this.m_fontColorManager != null)
			{
				this.m_fontColorManager.RenderStyleSheet(writer);
			}
			if (this.m_adornmentManager != null)
			{
				this.m_adornmentManager.RenderStyleSheet(writer);
			}
		}

		// Token: 0x0400136C RID: 4972
		protected FontColorManager m_fontColorManager = null;

		// Token: 0x0400136D RID: 4973
		protected AdornmentManager m_adornmentManager = null;

		// Token: 0x0400136E RID: 4974
		protected bool m_firstStyleSheet = true;
	}
}
