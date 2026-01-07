using System;
using CrystalDecisions.CrystalReports.ViewerObjectModel;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x02000231 RID: 561
	public class ReportPageRender : ReportContentRender
	{
		// Token: 0x06000D62 RID: 3426 RVA: 0x000341E8 File Offset: 0x000331E8
		public ReportPageRender()
		{
		}

		// Token: 0x06000D63 RID: 3427 RVA: 0x00034240 File Offset: 0x00033240
		public ReportPageRender(StyleSheetManager StyleSheetMgr)
		{
			this.m_styleSheetManager = StyleSheetMgr;
		}

		// Token: 0x1700035C RID: 860
		// (get) Token: 0x06000D64 RID: 3428 RVA: 0x0003429C File Offset: 0x0003329C
		// (set) Token: 0x06000D65 RID: 3429 RVA: 0x000342B4 File Offset: 0x000332B4
		public new bool IsForReportParts
		{
			get
			{
				return this.m_bIsForReportParts;
			}
			set
			{
				this.m_bIsForReportParts = value;
			}
		}

		// Token: 0x1700035D RID: 861
		// (get) Token: 0x06000D66 RID: 3430 RVA: 0x000342C0 File Offset: 0x000332C0
		// (set) Token: 0x06000D67 RID: 3431 RVA: 0x000342D8 File Offset: 0x000332D8
		public virtual bool NeedRenderPageSection
		{
			get
			{
				return this.m_bNeedRenderPageSection;
			}
			set
			{
				this.m_bNeedRenderPageSection = value;
			}
		}

		// Token: 0x1700035E RID: 862
		// (get) Token: 0x06000D68 RID: 3432 RVA: 0x000342E4 File Offset: 0x000332E4
		// (set) Token: 0x06000D69 RID: 3433 RVA: 0x000342FC File Offset: 0x000332FC
		public virtual int PageXOffset
		{
			get
			{
				return this.m_lPageXOffset;
			}
			set
			{
				this.m_lPageXOffset = value;
			}
		}

		// Token: 0x1700035F RID: 863
		// (get) Token: 0x06000D6A RID: 3434 RVA: 0x00034308 File Offset: 0x00033308
		// (set) Token: 0x06000D6B RID: 3435 RVA: 0x00034320 File Offset: 0x00033320
		public virtual int PageYOffset
		{
			get
			{
				return this.m_lPageYOffset;
			}
			set
			{
				this.m_lPageYOffset = value;
			}
		}

		// Token: 0x17000360 RID: 864
		// (get) Token: 0x06000D6C RID: 3436 RVA: 0x0003432C File Offset: 0x0003332C
		// (set) Token: 0x06000D6D RID: 3437 RVA: 0x00034344 File Offset: 0x00033344
		public virtual int HtmlPageHeight
		{
			get
			{
				return this.m_lHtmlPageHeight;
			}
			set
			{
				this.m_lHtmlPageHeight = value;
			}
		}

		// Token: 0x17000361 RID: 865
		// (get) Token: 0x06000D6E RID: 3438 RVA: 0x00034350 File Offset: 0x00033350
		// (set) Token: 0x06000D6F RID: 3439 RVA: 0x00034368 File Offset: 0x00033368
		public virtual int HtmlPageWidth
		{
			get
			{
				return this.m_lHtmlPageWidth;
			}
			set
			{
				this.m_lHtmlPageWidth = value;
			}
		}

		// Token: 0x17000362 RID: 866
		// (get) Token: 0x06000D70 RID: 3440 RVA: 0x00034374 File Offset: 0x00033374
		public virtual PageInfo PageInfo
		{
			get
			{
				return this.m_PageInfo;
			}
		}

		// Token: 0x17000363 RID: 867
		// (get) Token: 0x06000D71 RID: 3441 RVA: 0x0003438C File Offset: 0x0003338C
		public virtual int PageNumber
		{
			get
			{
				return this.m_nPageNumber;
			}
		}

		// Token: 0x17000364 RID: 868
		// (get) Token: 0x06000D72 RID: 3442 RVA: 0x000343A4 File Offset: 0x000333A4
		// (set) Token: 0x06000D73 RID: 3443 RVA: 0x000343BC File Offset: 0x000333BC
		public virtual string DataContext
		{
			get
			{
				return this.m_dataContext;
			}
			set
			{
				this.m_dataContext = value;
			}
		}

		// Token: 0x17000365 RID: 869
		// (get) Token: 0x06000D74 RID: 3444 RVA: 0x000343C8 File Offset: 0x000333C8
		// (set) Token: 0x06000D75 RID: 3445 RVA: 0x000343E0 File Offset: 0x000333E0
		public bool ShowAllPageIds
		{
			get
			{
				return this.m_bShowAllPageIds;
			}
			set
			{
				this.m_bShowAllPageIds = value;
			}
		}

		// Token: 0x06000D76 RID: 3446 RVA: 0x000343EC File Offset: 0x000333EC
		protected internal override void RenderContent(object reportContent, CrystalHtmlTextWriter writer)
		{
			if (reportContent is PageObject)
			{
				double zoomFactor = writer.ZoomFactor;
				writer.ZoomFactor = base.ZoomFactor;
				PageObject pageObject = (PageObject)reportContent;
				this.m_PageInfo = pageObject.PageInfo;
				this.m_nPageNumber = pageObject.PageNumber;
				if (this.OutputSchema == HtmlOutputSchema.Html40)
				{
					this.OnBeforeRenderObject(new BeforeRenderObjectEvent
					{
						Object = reportContent
					});
					PageRender pageRender = new PageRender();
					pageRender.Render(pageObject, this, writer);
					this.OnAfterRenderObject(new AfterRenderObjectEvent
					{
						Object = reportContent
					});
				}
				else if (this.OutputSchema == HtmlOutputSchema.Html32)
				{
					PageRender32 pageRender2 = new PageRender32();
					pageRender2.Render(pageObject, this, writer);
				}
				writer.ZoomFactor = zoomFactor;
			}
		}

		// Token: 0x040012D7 RID: 4823
		private bool m_bNeedRenderPageSection = true;

		// Token: 0x040012D8 RID: 4824
		private int m_lPageXOffset = 0;

		// Token: 0x040012D9 RID: 4825
		private int m_lPageYOffset = 0;

		// Token: 0x040012DA RID: 4826
		private int m_lHtmlPageHeight = 0;

		// Token: 0x040012DB RID: 4827
		private int m_lHtmlPageWidth = 0;

		// Token: 0x040012DC RID: 4828
		private PageInfo m_PageInfo = null;

		// Token: 0x040012DD RID: 4829
		private int m_nPageNumber = 0;

		// Token: 0x040012DE RID: 4830
		private bool m_bIsForReportParts = false;

		// Token: 0x040012DF RID: 4831
		private string m_dataContext;

		// Token: 0x040012E0 RID: 4832
		private bool m_bShowAllPageIds = false;
	}
}
