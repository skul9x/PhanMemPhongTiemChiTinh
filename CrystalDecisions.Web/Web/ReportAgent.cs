using System;
using System.Collections;
using System.Drawing;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Web.UI.WebControls;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.CrystalReports.EPFPageObjectFactory;
using CrystalDecisions.CrystalReports.ETFTotallerTreeFactory;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;
using CrystalDecisions.Web.HtmlReportRender;

namespace CrystalDecisions.Web
{
	// Token: 0x0200002A RID: 42
	public class ReportAgent : ReportAgentBase
	{
		// Token: 0x060002D4 RID: 724 RVA: 0x00012560 File Offset: 0x00011560
		internal ReportAgent(ReportAgent agent) : base(agent)
		{
			this.m_RptContentWidth = agent.m_RptContentWidth;
			this.m_RptContentHeight = agent.m_RptContentHeight;
			this.m_bEnableNavigation = agent.m_bEnableNavigation;
			this.m_bEnableDrillDown = agent.m_bEnableDrillDown;
			this.m_bIsLastPageNumberKnown = agent.m_bIsLastPageNumberKnown;
			this.m_nLastPageNumber = agent.m_nLastPageNumber;
			this.m_sDisplayPathName = agent.m_sDisplayPathName;
			this.m_sDrilldownTarget = agent.m_sDrilldownTarget;
			if (agent.m_PageRequestContext != null)
			{
				this.m_PageRequestContext = agent.m_PageRequestContext;
			}
			if (agent.m_Pages != null)
			{
				this.m_Pages = agent.m_Pages;
			}
			if (agent.m_PrinterInfo != null)
			{
				this.m_PrinterInfo = agent.m_PrinterInfo;
			}
			if (agent.m_Totaller != null)
			{
				this.m_Totaller = agent.m_Totaller;
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x060002D5 RID: 725 RVA: 0x000126C8 File Offset: 0x000116C8
		internal Unit ReportContentWidth
		{
			get
			{
				return this.m_RptContentWidth;
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x060002D6 RID: 726 RVA: 0x000126E0 File Offset: 0x000116E0
		internal Unit ReportContentHeight
		{
			get
			{
				return this.m_RptContentHeight;
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x060002D7 RID: 727 RVA: 0x000126F8 File Offset: 0x000116F8
		// (set) Token: 0x060002D8 RID: 728 RVA: 0x00012710 File Offset: 0x00011710
		internal bool EnableNavigation
		{
			get
			{
				return this.m_bEnableNavigation;
			}
			set
			{
				this.m_bEnableNavigation = value;
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x060002D9 RID: 729 RVA: 0x0001271C File Offset: 0x0001171C
		// (set) Token: 0x060002DA RID: 730 RVA: 0x00012734 File Offset: 0x00011734
		internal bool EnableDrillDown
		{
			get
			{
				return this.m_bEnableDrillDown;
			}
			set
			{
				this.m_bEnableDrillDown = value;
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x060002DB RID: 731 RVA: 0x00012740 File Offset: 0x00011740
		// (set) Token: 0x060002DC RID: 732 RVA: 0x00012758 File Offset: 0x00011758
		internal string DrilldownTarget
		{
			get
			{
				return this.m_sDrilldownTarget;
			}
			set
			{
				this.m_sDrilldownTarget = value;
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x060002DD RID: 733 RVA: 0x00012764 File Offset: 0x00011764
		// (set) Token: 0x060002DE RID: 734 RVA: 0x0001277C File Offset: 0x0001177C
		public override object ReportSource
		{
			get
			{
				return base.ReportSource;
			}
			set
			{
				this.ResetLastPageNumber();
				base.ReportSource = value;
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x060002DF RID: 735 RVA: 0x00012790 File Offset: 0x00011790
		internal int MaxLastPageNumberKnown
		{
			get
			{
				return this.m_nLastPageNumber;
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x060002E0 RID: 736 RVA: 0x000127A8 File Offset: 0x000117A8
		internal virtual int LastPageNumber
		{
			get
			{
				if (!this.m_bIsLastPageNumberKnown && this.m_IReportSource != null)
				{
					PageRequestContext pageRequestContext = new PageRequestContext(this.PageRequestContext);
					base.FillReportState(pageRequestContext);
					if (base.RequiresRefresh)
					{
						this.m_IReportSource.Refresh(pageRequestContext);
					}
					this.m_nLastPageNumber = this.m_IReportSource.GetLastPageNumber(pageRequestContext);
					base.RequiresRefresh = false;
					this.m_bIsLastPageNumberKnown = (this.m_nLastPageNumber > 0);
				}
				return this.m_nLastPageNumber;
			}
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x00012834 File Offset: 0x00011834
		internal bool IsLastPageNumberKnown()
		{
			return this.m_bIsLastPageNumberKnown;
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x0001284C File Offset: 0x0001184C
		internal ReportAgent()
		{
			this.m_PageRequestContext = (PageRequestContext)this.CreateRequestContext();
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x060002E3 RID: 739 RVA: 0x00012900 File Offset: 0x00011900
		// (set) Token: 0x060002E4 RID: 740 RVA: 0x00012918 File Offset: 0x00011918
		public override RequestContext RequestContext
		{
			get
			{
				return this.m_PageRequestContext;
			}
			set
			{
				if (value is PageRequestContext)
				{
					this.m_PageRequestContext = (PageRequestContext)value;
					return;
				}
				throw new CrystalReportsException("Programming Error");
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x060002E5 RID: 741 RVA: 0x00012950 File Offset: 0x00011950
		internal PageRequestContext PageRequestContext
		{
			get
			{
				return this.RequestContext as PageRequestContext;
			}
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x00012970 File Offset: 0x00011970
		protected override RequestContext CreateRequestContext()
		{
			return new PageRequestContext
			{
				PageNumber = 1
			};
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x00012994 File Offset: 0x00011994
		public override void LoadViewState(object viewState, bool bRptSourceChangedByNavigation)
		{
			base.LoadViewState(viewState, bRptSourceChangedByNavigation);
			if (viewState != null)
			{
				Hashtable hashtable = (Hashtable)viewState;
				Hashtable hashtable2 = (Hashtable)hashtable["PageRequestContext"];
				Hashtable hashtable3 = (Hashtable)hashtable2["SubreportContext"];
				if (hashtable3 != null)
				{
					if (this.PageRequestContext.SubreportContext == null)
					{
						this.PageRequestContext.SubreportContext = new SubreportContext();
					}
					if (hashtable3.ContainsKey("SubreportName"))
					{
						this.PageRequestContext.SubreportContext.SubreportName = (string)SharedUtils.Decode(hashtable3["SubreportName"]);
					}
					this.PageRequestContext.SubreportContext.PageNumber = (int)hashtable3["PageNumber"];
					int x = (int)hashtable3["PositionX"];
					int y = (int)hashtable3["PositionY"];
					this.PageRequestContext.SubreportContext.Position = new Point(x, y);
					Hashtable hashtable4 = (Hashtable)hashtable3["ContainingGroupInfo"];
					if (hashtable4 != null)
					{
						if (this.PageRequestContext.SubreportContext.ContainingGroupInfo == null)
						{
							this.PageRequestContext.SubreportContext.ContainingGroupInfo = new TotallerNodeID();
						}
						this.PageRequestContext.SubreportContext.ContainingGroupInfo.GroupLevel = (short)((int)hashtable4["GroupLevel"]);
						if (hashtable4.ContainsKey("GroupName"))
						{
							this.PageRequestContext.SubreportContext.ContainingGroupInfo.GroupName = (string)SharedUtils.Decode(hashtable4["GroupName"]);
						}
						if (hashtable4.ContainsKey("GroupPath"))
						{
							this.PageRequestContext.SubreportContext.ContainingGroupInfo.GroupPath = ViewerGlobal.ConvertStringToIntArray((string)SharedUtils.Decode(hashtable4["GroupPath"]));
						}
					}
				}
				Hashtable hashtable5 = (Hashtable)hashtable2["ViewContext"];
				if (hashtable5 != null)
				{
					if (this.PageRequestContext.ViewContext == null)
					{
						this.PageRequestContext.ViewContext = new TotallerNodeID();
					}
					this.PageRequestContext.ViewContext.GroupLevel = (short)((int)hashtable5["GroupLevel"]);
					if (hashtable5.ContainsKey("GroupName"))
					{
						this.PageRequestContext.ViewContext.GroupName = (string)SharedUtils.Decode(hashtable5["GroupName"]);
					}
					if (hashtable5.ContainsKey("GroupPath"))
					{
						this.PageRequestContext.ViewContext.GroupPath = ViewerGlobal.ConvertStringToIntArray((string)SharedUtils.Decode(hashtable5["GroupPath"]));
					}
					if (hashtable5.ContainsKey("GroupNamePath"))
					{
						this.PageRequestContext.ViewContext.GroupNamePath = (string)SharedUtils.Decode(hashtable5["GroupNamePath"]);
					}
				}
				this.PageRequestContext.PageNumber = (int)hashtable2["PageNumber"];
				this.m_nLastPageNumber = (int)hashtable2["LastPageNumber"];
				this.m_bIsLastPageNumberKnown = (bool)hashtable2["IsLastPageNumberKnown"];
			}
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x00012D24 File Offset: 0x00011D24
		public override object SaveViewState()
		{
			Hashtable hashtable = (Hashtable)base.SaveViewState();
			this.SaveViewStateInternal(hashtable);
			return hashtable;
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x00012D4C File Offset: 0x00011D4C
		protected override object SaveViewStateForPrinting()
		{
			Hashtable hashtable = (Hashtable)base.SaveViewStateForPrinting();
			this.SaveViewStateInternal(hashtable);
			return hashtable;
		}

		// Token: 0x060002EA RID: 746 RVA: 0x00012D74 File Offset: 0x00011D74
		private void SaveViewStateInternal(Hashtable reportViewStateTable)
		{
			if (this.PageRequestContext != null)
			{
				Hashtable hashtable = (Hashtable)reportViewStateTable["PageRequestContext"];
				hashtable["PageNumber"] = this.PageRequestContext.PageNumber;
				hashtable["LastPageNumber"] = this.m_nLastPageNumber;
				hashtable["IsLastPageNumberKnown"] = this.m_bIsLastPageNumberKnown;
				if (this.PageRequestContext.SubreportContext != null)
				{
					Hashtable hashtable2 = new Hashtable();
					string subreportName = this.PageRequestContext.SubreportContext.SubreportName;
					if (subreportName != null && !subreportName.Equals(string.Empty))
					{
						hashtable2["SubreportName"] = SharedUtils.Encode(subreportName);
					}
					hashtable2["PageNumber"] = this.PageRequestContext.SubreportContext.PageNumber;
					hashtable2["PositionX"] = this.PageRequestContext.SubreportContext.Position.X;
					hashtable2["PositionY"] = this.PageRequestContext.SubreportContext.Position.Y;
					if (this.PageRequestContext.SubreportContext.ContainingGroupInfo != null)
					{
						Hashtable hashtable3 = new Hashtable();
						hashtable3["GroupLevel"] = (int)this.PageRequestContext.SubreportContext.ContainingGroupInfo.GroupLevel;
						string groupName = this.PageRequestContext.SubreportContext.ContainingGroupInfo.GroupName;
						if (groupName != null && !groupName.Equals(string.Empty))
						{
							hashtable3["GroupName"] = SharedUtils.Encode(groupName);
						}
						string text = SharedUtils.ConvertIntArrayToString(this.PageRequestContext.SubreportContext.ContainingGroupInfo.GroupPath);
						if (text != null && !text.Equals(string.Empty))
						{
							hashtable3["GroupPath"] = SharedUtils.Encode(text);
						}
						hashtable2["ContainingGroupInfo"] = hashtable3;
					}
					hashtable["SubreportContext"] = hashtable2;
				}
				if (this.PageRequestContext.ViewContext != null)
				{
					Hashtable hashtable4 = new Hashtable();
					hashtable4["GroupLevel"] = (int)this.PageRequestContext.ViewContext.GroupLevel;
					string groupName = this.PageRequestContext.ViewContext.GroupName;
					if (groupName != null && !groupName.Equals(string.Empty))
					{
						hashtable4["GroupName"] = SharedUtils.Encode(groupName);
					}
					string text = SharedUtils.ConvertIntArrayToString(this.PageRequestContext.ViewContext.GroupPath);
					if (text != null && !text.Equals(string.Empty))
					{
						hashtable4["GroupPath"] = SharedUtils.Encode(text);
					}
					string groupNamePath = this.PageRequestContext.ViewContext.GroupNamePath;
					if (groupNamePath != null && !groupNamePath.Equals(string.Empty))
					{
						hashtable4["GroupNamePath"] = SharedUtils.Encode(groupNamePath);
					}
					hashtable["ViewContext"] = hashtable4;
				}
			}
		}

		// Token: 0x060002EB RID: 747 RVA: 0x000130C8 File Offset: 0x000120C8
		internal bool FindText(int nPageNumberToBeginSearch, string sTextToSearch, SearchDirection direction)
		{
			FindTextRequestContext findTextRequestContext = new FindTextRequestContext(sTextToSearch, new PageRequestContext(this.PageRequestContext)
			{
				PageNumber = nPageNumberToBeginSearch
			});
			base.FillReportState(findTextRequestContext);
			if (base.RequiresRefresh)
			{
				this.m_IReportSource.Refresh(findTextRequestContext);
			}
			int num = this.m_IReportSource.FindText(findTextRequestContext);
			base.RequiresRefresh = false;
			bool result;
			if (num <= 0)
			{
				result = true;
			}
			else if (num < nPageNumberToBeginSearch && direction == SearchDirection.Forward)
			{
				result = true;
			}
			else if (num > nPageNumberToBeginSearch && direction == SearchDirection.Backward)
			{
				result = true;
			}
			else
			{
				this.PageRequestContext.PageNumber = num;
				result = false;
			}
			return result;
		}

		// Token: 0x060002EC RID: 748 RVA: 0x0001318C File Offset: 0x0001218C
		internal virtual void Refresh()
		{
			RequestContext requestContext = (RequestContext)this.PageRequestContext.Clone();
			base.FillReportState(requestContext);
			this.m_IReportSource.Refresh(requestContext);
			this.m_Pages.Clear();
			this.m_bIsLastPageNumberKnown = false;
			this.m_nLastPageNumber = 0;
			this.m_Totaller = null;
			this.m_sDisplayPathName = string.Empty;
			if (!base.ReuseParameterValuesOnRefresh)
			{
				base.ClearParameterCurrentValues();
				if (this.m_CrystalReportSource != null)
				{
					this.m_CrystalReportSource.ClearParameterCurrentValues();
				}
			}
			base.RequiresRefresh = true;
			if (this.m_CrystalReportSource != null)
			{
				this.m_CrystalReportSource.DataBind();
				this.m_CrystalReportSource.DataBindParameters();
				if (!base.ReuseParameterValuesOnRefresh)
				{
					base.ClearParameterFieldInfo();
				}
			}
		}

		// Token: 0x060002ED RID: 749 RVA: 0x0001325C File Offset: 0x0001225C
		internal virtual PageRequestContext DrillGraph(int xPos, int yPos)
		{
			DrillDownRequestContext drillDownRequestContext = new DrillDownRequestContext(xPos, yPos, this.PageRequestContext);
			base.FillReportState(drillDownRequestContext);
			if (base.RequiresRefresh)
			{
				this.m_IReportSource.Refresh(drillDownRequestContext);
			}
			TotallerNodeID viewContext = this.m_IReportSource.DrillGraph(drillDownRequestContext);
			base.RequiresRefresh = false;
			PageRequestContext pageRequestContext = new PageRequestContext(this.PageRequestContext);
			base.FillReportState(drillDownRequestContext);
			pageRequestContext.PageNumber = 1;
			pageRequestContext.ViewContext = viewContext;
			return pageRequestContext;
		}

		// Token: 0x060002EE RID: 750 RVA: 0x000132E0 File Offset: 0x000122E0
		internal PageRequestContext FindGroup(int[] groupPath)
		{
			PageRequestContext pageRequestContext = new PageRequestContext(this.PageRequestContext);
			FindGroupContext findGroupContext = new FindGroupContext(groupPath, this.PageRequestContext);
			base.FillReportState(findGroupContext);
			if (base.RequiresRefresh)
			{
				this.m_IReportSource.Refresh(findGroupContext);
			}
			pageRequestContext.PageNumber = this.m_IReportSource.FindGroup(findGroupContext);
			base.RequiresRefresh = false;
			return pageRequestContext;
		}

		// Token: 0x060002EF RID: 751 RVA: 0x0001334C File Offset: 0x0001234C
		internal void GetPage(bool bSeparatePages)
		{
			this.m_Pages.Clear();
			if (this.DesignMode)
			{
				base.RemoveExpiredImageFiles();
			}
			int num = this.PageRequestContext.PageNumber;
			int num2 = this.PageRequestContext.PageNumber;
			bool flag = false;
			if (!bSeparatePages)
			{
				num = 1;
				if (this.m_IReportSource != null)
				{
					num2 = this.LastPageNumber;
				}
			}
			int num3 = 0;
			int num4 = 0;
			for (int i = num; i <= num2; i++)
			{
				PageRequestContext pageRequestContext = new PageRequestContext(this.PageRequestContext);
				pageRequestContext.PageNumber = i;
				base.FillReportState(pageRequestContext);
				if (base.RequiresRefresh)
				{
					this.m_IReportSource.Refresh(pageRequestContext);
				}
				Stream page = this.m_IReportSource.GetPage(pageRequestContext);
				if (page == null)
				{
					throw new CrystalReportsException(ViewerSys.GetString("ID_InvalidPageErr"));
				}
				base.RequiresRefresh = false;
				try
				{
					PageObjectFactory pageObjectFactory = new PageObjectFactory();
					PageObject page2 = pageObjectFactory.GetPage(page);
					this.m_PrinterInfo = page2.PrinterInfo;
					if (page2 != null)
					{
						Size size = ViewerGlobal.Twips2Pixels(new Size(page2.Size.Width, page2.Size.Height));
						if (size.Width > num3)
						{
							num3 = size.Width;
						}
						num4 += size.Height;
					}
					if (page2.LastPageKnown && page2.LastPageNumber < this.PageRequestContext.PageNumber)
					{
						this.PageRequestContext.PageNumber = page2.PageNumber;
					}
					if (page2.LastPageKnown)
					{
						this.m_bIsLastPageNumberKnown = true;
						this.m_nLastPageNumber = page2.LastPageNumber;
					}
					else
					{
						if (this.m_bIsLastPageNumberKnown && page2.LastPageNumber > this.m_nLastPageNumber)
						{
							this.m_bIsLastPageNumberKnown = false;
							this.m_nLastPageNumber = page2.LastPageNumber;
						}
						if (page2.PageNumber > this.m_nLastPageNumber)
						{
							this.m_nLastPageNumber = page2.PageNumber;
						}
					}
					if (!bSeparatePages && !flag)
					{
						if (page2.LastPageKnown)
						{
							num2 = page2.LastPageNumber;
							flag = true;
						}
						else
						{
							num2 = page2.PageNumber + 1;
						}
					}
					this.m_Pages.Add(page2);
					if (base.Highlight != null)
					{
						base.highlightObject(page2, base.Highlight);
					}
					this.setPageInfo(page2);
				}
				catch
				{
					throw new CrystalReportsException(ViewerSys.GetString("ID_GetPageErr"));
				}
			}
			this.m_RptContentWidth = new Unit(Math.Min(32767, num3 + 5));
			this.m_RptContentHeight = new Unit(Math.Min(32767, num4 + 5));
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x00013664 File Offset: 0x00012664
		internal virtual HtmlContent RenderPage(string sPostBackPrefix, string controlID, bool bSeparatePages, int iZoomFactor, bool bShowAllPageIds)
		{
			if (this.m_Pages.Count == 0)
			{
				throw new CrystalReportsException("Programming Error");
			}
			this.m_HtmlContent = new HtmlContent();
			int num = 1;
			int count = this.m_Pages.Count;
			StyleSheetManager styleSheetManager = null;
			if (!bSeparatePages && base.IsUpLevel)
			{
				styleSheetManager = new StyleSheetManager();
			}
			int pageXOffset = 0;
			int num2 = 0;
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = num; i <= count; i++)
			{
				try
				{
					PageObject reportContent = (PageObject)this.m_Pages[i - 1];
					ReportPageRender reportPageRender;
					if (styleSheetManager != null)
					{
						reportPageRender = new ReportPageRender(styleSheetManager);
					}
					else
					{
						reportPageRender = new ReportPageRender();
					}
					if (bSeparatePages)
					{
						base.RendererEventAgent.EnableBeginPageEvents = true;
						base.RendererEventAgent.EnableEndPageEvents = true;
					}
					else
					{
						base.RendererEventAgent.EnableBeginPageEvents = (i == num);
						base.RendererEventAgent.EnableEndPageEvents = (i == count);
					}
					base.RendererEventAgent.Connect(reportPageRender);
					reportPageRender.OutputSchema = (base.IsUpLevel ? HtmlOutputSchema.Html40 : HtmlOutputSchema.Html32);
					reportPageRender.NeedRenderPageSection = bSeparatePages;
					reportPageRender.DesignTimeRender = this.DesignMode;
					reportPageRender.ImageOutputDirectory = (this.DesignMode ? base.DesignTimeImageOutputDirectory : this.ImageOutputDirectory);
					reportPageRender.ImagePrefix = (this.DesignMode ? base.DesignTimeImageOutputDirectory : ViewerGlobal.RuntimeImageHandlerService);
					reportPageRender.EnableImageCleanerStartupSettings = !this.DesignMode;
					reportPageRender.ImageSuffix = "";
					reportPageRender.ImageFilePrefix = ViewerGlobal.TEMP_IMAGE_PREFIX;
					reportPageRender.PostBackControlID = controlID;
					reportPageRender.EnableDrilldown = this.m_bEnableDrillDown;
					reportPageRender.DrilldownPrefix = sPostBackPrefix + "'";
					reportPageRender.DrilldownSuffix = "')";
					reportPageRender.GraphDrilldownPrefix = sPostBackPrefix;
					reportPageRender.GraphDrilldownSuffix = ")";
					reportPageRender.SubreportDrilldownPrefix = sPostBackPrefix + "'";
					reportPageRender.SubreportDrilldownSuffix = "')";
					reportPageRender.PageXOffset = pageXOffset;
					reportPageRender.PageYOffset = num2;
					reportPageRender.ZoomFactor = (double)iZoomFactor / 100.0;
					reportPageRender.ShowAllPageIds = bShowAllPageIds;
					reportPageRender.EnableToolTips = base.EnableToolTips;
					if (this.PageRequestContext != null && this.PageRequestContext.ViewContext != null)
					{
						reportPageRender.DataContext = ParameterConverter.IntArrayToString(this.PageRequestContext.ViewContext.GroupPath);
					}
					if (base.HyperlinkTarget != null && base.HyperlinkTarget.Length > 0)
					{
						reportPageRender.HyperlinkTarget = base.HyperlinkTarget;
					}
					if (this.DrilldownTarget != null && this.DrilldownTarget.Length > 0)
					{
						reportPageRender.DrilldownTarget = this.DrilldownTarget;
					}
					reportPageRender.OnRenderStyle += base.OnRenderStyle;
					reportPageRender.OnRenderScript += base.OnRenderScript;
					reportPageRender.BeforeRenderDrilldown += base.OnBeforeRenderDrilldown;
					stringBuilder.Append(reportPageRender.Render(reportContent));
					num2 += reportPageRender.HtmlPageHeight;
					reportPageRender.OnRenderStyle -= base.OnRenderStyle;
					reportPageRender.OnRenderScript -= base.OnRenderScript;
					reportPageRender.BeforeRenderDrilldown -= base.OnBeforeRenderDrilldown;
					base.RendererEventAgent.Disconnect(reportPageRender);
				}
				catch
				{
					throw new CrystalReportsException(ViewerSys.GetString("ID_PageRenderErr"));
				}
			}
			this.m_HtmlContent.Body = stringBuilder.ToString();
			return this.m_HtmlContent;
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x00013A54 File Offset: 0x00012A54
		internal void GetTotaller(string sDisplayGroupPath)
		{
			this.m_Totaller = null;
			this.m_sDisplayPathName = sDisplayGroupPath;
			if (this.PageRequestContext.SubreportContext != null)
			{
				if (base.RequiresRefresh)
				{
					this.m_IReportSource.Refresh(this.PageRequestContext);
				}
				this.m_IReportSource.GetPage(this.PageRequestContext);
				base.RequiresRefresh = false;
			}
			TotallerRequestContext totallerRequestContext = new TotallerRequestContext(this.PageRequestContext);
			base.FillReportState(totallerRequestContext);
			short num = 0;
			if (this.m_sDisplayPathName != null && this.m_sDisplayPathName.Length > 0)
			{
				int[] array = ViewerGlobal.ConvertStringToIntArray(this.m_sDisplayPathName);
				if (array != null)
				{
					num = (short)array.Length;
				}
			}
			int[] array2 = null;
			if (this.PageRequestContext.ViewContext != null && this.PageRequestContext.ViewContext.GroupPath != null)
			{
				array2 = this.PageRequestContext.ViewContext.GroupPath;
				totallerRequestContext.RootGroupPath = array2;
			}
			totallerRequestContext.NumLevelsPastRoot = num + 1;
			Stream totaller = this.m_IReportSource.GetTotaller(totallerRequestContext);
			if (totaller == null)
			{
				throw new CrystalReportsException(ViewerSys.GetString("ID_InvalidGroupTreeErr"));
			}
			try
			{
				TotallerTreeFactory totallerTreeFactory = new TotallerTreeFactory();
				this.m_Totaller = totallerTreeFactory.GetTotallerTree(totaller);
				if (array2 != null && this.m_Totaller != null)
				{
					TotallerTree totallerTree = this.m_Totaller.findSubtree(array2);
					if (totallerTree != null)
					{
						this.m_Totaller = totallerTree;
					}
				}
			}
			catch
			{
				throw new CrystalReportsException(ViewerSys.GetString("ID_GetTotallerErr"));
			}
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x00013C0C File Offset: 0x00012C0C
		internal virtual HtmlContent RenderTotaller(string sPostBackPrefix, GroupTreeStyle style, string groupTreeImagePrefix)
		{
			if (this.m_Totaller == null)
			{
				throw new CrystalReportsException("Programming Error");
			}
			this.m_HtmlContent = new HtmlContent();
			HtmlContent htmlContent;
			try
			{
				ReportGroupTreeRender reportGroupTreeRender = new ReportGroupTreeRender();
				reportGroupTreeRender.OutputSchema = (base.IsUpLevel ? HtmlOutputSchema.Html40 : HtmlOutputSchema.Html32);
				reportGroupTreeRender.ImagePrefix = groupTreeImagePrefix;
				reportGroupTreeRender.ImageSuffix = "";
				reportGroupTreeRender.EnableNavigation = this.m_bEnableNavigation;
				reportGroupTreeRender.EnableDrilldown = this.m_bEnableDrillDown;
				reportGroupTreeRender.DrilldownPrefix = sPostBackPrefix + "'";
				reportGroupTreeRender.DrilldownSuffix = "')";
				reportGroupTreeRender.GroupPathToDisplay = this.m_sDisplayPathName;
				reportGroupTreeRender.NavigationURLPrefix = sPostBackPrefix + "'";
				reportGroupTreeRender.NavigationURLSuffix = "')";
				reportGroupTreeRender.NodeExpandPrefix = sPostBackPrefix + "'grow" + '=';
				reportGroupTreeRender.NodeExpandSuffix = "')";
				if (style != null)
				{
					reportGroupTreeRender.CustomStyle = style;
				}
				reportGroupTreeRender.EnableToolTips = base.EnableToolTips;
				reportGroupTreeRender.OnRenderStyle += base.OnRenderStyle;
				reportGroupTreeRender.OnRenderScript += base.OnRenderScript;
				reportGroupTreeRender.BeforeRenderDrilldown += base.OnBeforeRenderDrilldown;
				this.m_HtmlContent.Body = reportGroupTreeRender.Render(this.m_Totaller);
				reportGroupTreeRender.OnRenderStyle -= base.OnRenderStyle;
				reportGroupTreeRender.OnRenderScript -= base.OnRenderScript;
				reportGroupTreeRender.BeforeRenderDrilldown -= base.OnBeforeRenderDrilldown;
				htmlContent = this.m_HtmlContent;
			}
			catch
			{
				throw new CrystalReportsException(ViewerSys.GetString("ID_GroupTreeRenderErr"));
			}
			return htmlContent;
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x00013DD8 File Offset: 0x00012DD8
		internal void ResetLastPageNumber()
		{
			this.m_bIsLastPageNumberKnown = false;
			this.m_nLastPageNumber = 0;
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x00013DE9 File Offset: 0x00012DE9
		internal virtual void ResetCachedPage()
		{
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x00013DEC File Offset: 0x00012DEC
		internal virtual void ResetCachedTotaller()
		{
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x00013DF0 File Offset: 0x00012DF0
		internal void setPageInfo(PageObject page)
		{
			if (page != null)
			{
				page.PageInfo = new PageInfo
				{
					SubreportContext = this.PageRequestContext.SubreportContext,
					DrillDownInfo = this.PageRequestContext.ViewContext
				};
			}
		}

		// Token: 0x060002F7 RID: 759 RVA: 0x00013E40 File Offset: 0x00012E40
		public virtual Stream Export(ExportRequestContext reqContext)
		{
			Stream result;
			try
			{
				if (this.ReportSource != null)
				{
					Stream stream = ((IReportSource)this.ReportSource).ExportToStream(reqContext);
					stream.Seek(0L, SeekOrigin.Begin);
					result = stream;
				}
				else
				{
					result = null;
				}
			}
			catch (ExportException)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x060002F8 RID: 760 RVA: 0x00013E9C File Offset: 0x00012E9C
		// (set) Token: 0x060002F9 RID: 761 RVA: 0x00013EB4 File Offset: 0x00012EB4
		internal PrinterInfo PrinterInfo
		{
			get
			{
				return this.m_PrinterInfo;
			}
			set
			{
				this.m_PrinterInfo = value;
			}
		}

		// Token: 0x060002FA RID: 762 RVA: 0x00013EC0 File Offset: 0x00012EC0
		[DummyPermission(SecurityAction.Demand)]
		internal void RestoreRequestContextFromString(string base64EncodedString)
		{
			if (base64EncodedString != null && !(base64EncodedString == string.Empty))
			{
				byte[] buffer = Convert.FromBase64String(base64EncodedString);
				MemoryStream memoryStream = new MemoryStream(buffer);
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				this.m_serializePerm.Assert();
				Hashtable viewState = binaryFormatter.Deserialize(memoryStream) as Hashtable;
				CodeAccessPermission.RevertAssert();
				memoryStream.Close();
				this.LoadRequestContext(viewState);
			}
		}

		// Token: 0x060002FB RID: 763 RVA: 0x00013F30 File Offset: 0x00012F30
		[DummyPermission(SecurityAction.Demand)]
		internal void RestoreRequestContextFromString(PageRequestContext context, string base64EncodedString)
		{
			if (context != null && base64EncodedString != null && !(base64EncodedString == string.Empty))
			{
				byte[] buffer = Convert.FromBase64String(base64EncodedString);
				MemoryStream memoryStream = new MemoryStream(buffer);
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				this.m_serializePerm.Assert();
				Hashtable viewState = binaryFormatter.Deserialize(memoryStream) as Hashtable;
				CodeAccessPermission.RevertAssert();
				memoryStream.Close();
				this.LoadRequestContext(context, viewState);
			}
		}

		// Token: 0x060002FC RID: 764 RVA: 0x00013FA4 File Offset: 0x00012FA4
		internal string RequestContextToString()
		{
			object obj = this.SaveRequestContext();
			string result;
			if (obj == null)
			{
				result = null;
			}
			else
			{
				Hashtable graph = (Hashtable)obj;
				MemoryStream memoryStream = new MemoryStream();
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				this.m_serializePerm.Assert();
				binaryFormatter.Serialize(memoryStream, graph);
				CodeAccessPermission.RevertAssert();
				byte[] array = new byte[memoryStream.Length];
				memoryStream.Position = 0L;
				memoryStream.Seek(0L, SeekOrigin.Begin);
				memoryStream.Read(array, 0, (int)memoryStream.Length);
				memoryStream.Close();
				string value = Convert.ToBase64String(array, 0, array.Length);
				StringBuilder stringBuilder = new StringBuilder(value);
				result = stringBuilder.ToString();
			}
			return result;
		}

		// Token: 0x060002FD RID: 765 RVA: 0x0001405C File Offset: 0x0001305C
		protected object SaveRequestContext()
		{
			Hashtable hashtable = null;
			if (this.PageRequestContext != null)
			{
				hashtable = new Hashtable();
				hashtable["PageNumber"] = this.PageRequestContext.PageNumber;
				hashtable["LastPageNumber"] = this.m_nLastPageNumber;
				hashtable["IsLastPageNumberKnown"] = this.m_bIsLastPageNumberKnown;
				if (this.PageRequestContext.SubreportContext != null)
				{
					Hashtable hashtable2 = new Hashtable();
					string subreportName = this.PageRequestContext.SubreportContext.SubreportName;
					if (subreportName != null && !subreportName.Equals(string.Empty))
					{
						hashtable2["SubreportName"] = SharedUtils.Encode(subreportName);
					}
					hashtable2["PageNumber"] = this.PageRequestContext.SubreportContext.PageNumber;
					hashtable2["PositionX"] = this.PageRequestContext.SubreportContext.Position.X;
					hashtable2["PositionY"] = this.PageRequestContext.SubreportContext.Position.Y;
					if (this.PageRequestContext.SubreportContext.ContainingGroupInfo != null)
					{
						Hashtable hashtable3 = new Hashtable();
						hashtable3["GroupLevel"] = (int)this.PageRequestContext.SubreportContext.ContainingGroupInfo.GroupLevel;
						string groupName = this.PageRequestContext.SubreportContext.ContainingGroupInfo.GroupName;
						if (groupName != null && !groupName.Equals(string.Empty))
						{
							hashtable3["GroupName"] = SharedUtils.Encode(groupName);
						}
						string text = SharedUtils.ConvertIntArrayToString(this.PageRequestContext.SubreportContext.ContainingGroupInfo.GroupPath);
						if (text != null && !text.Equals(string.Empty))
						{
							hashtable3["GroupPath"] = SharedUtils.Encode(text);
						}
						hashtable2["ContainingGroupInfo"] = hashtable3;
					}
					hashtable["SubreportContext"] = hashtable2;
				}
				if (this.PageRequestContext.ViewContext != null)
				{
					Hashtable hashtable4 = new Hashtable();
					hashtable4["GroupLevel"] = (int)this.PageRequestContext.ViewContext.GroupLevel;
					string groupName = this.PageRequestContext.ViewContext.GroupName;
					if (groupName != null && !groupName.Equals(string.Empty))
					{
						hashtable4["GroupName"] = SharedUtils.Encode(groupName);
					}
					string text = SharedUtils.ConvertIntArrayToString(this.PageRequestContext.ViewContext.GroupPath);
					if (text != null && !text.Equals(string.Empty))
					{
						hashtable4["GroupPath"] = SharedUtils.Encode(text);
					}
					string groupNamePath = this.PageRequestContext.ViewContext.GroupNamePath;
					if (groupNamePath != null && !groupNamePath.Equals(string.Empty))
					{
						hashtable4["GroupNamePath"] = SharedUtils.Encode(groupNamePath);
					}
					hashtable["ViewContext"] = hashtable4;
				}
			}
			return hashtable;
		}

		// Token: 0x060002FE RID: 766 RVA: 0x000143B0 File Offset: 0x000133B0
		protected void LoadRequestContext(object viewState)
		{
			this.LoadRequestContext(this.PageRequestContext, viewState);
			if (viewState != null)
			{
				Hashtable hashtable = (Hashtable)viewState;
				this.m_nLastPageNumber = (int)hashtable["LastPageNumber"];
				this.m_bIsLastPageNumberKnown = (bool)hashtable["IsLastPageNumberKnown"];
			}
		}

		// Token: 0x060002FF RID: 767 RVA: 0x0001440C File Offset: 0x0001340C
		protected void LoadRequestContext(PageRequestContext context, object viewState)
		{
			if (viewState != null)
			{
				Hashtable hashtable = (Hashtable)viewState;
				Hashtable hashtable2 = (Hashtable)hashtable["SubreportContext"];
				if (hashtable2 != null)
				{
					if (context.SubreportContext == null)
					{
						context.SubreportContext = new SubreportContext();
					}
					if (hashtable2.ContainsKey("SubreportName"))
					{
						context.SubreportContext.SubreportName = (string)SharedUtils.Decode(hashtable2["SubreportName"]);
					}
					context.SubreportContext.PageNumber = (int)hashtable2["PageNumber"];
					int x = (int)hashtable2["PositionX"];
					int y = (int)hashtable2["PositionY"];
					context.SubreportContext.Position = new Point(x, y);
					Hashtable hashtable3 = (Hashtable)hashtable2["ContainingGroupInfo"];
					if (hashtable3 != null)
					{
						if (context.SubreportContext.ContainingGroupInfo == null)
						{
							context.SubreportContext.ContainingGroupInfo = new TotallerNodeID();
						}
						context.SubreportContext.ContainingGroupInfo.GroupLevel = (short)((int)hashtable3["GroupLevel"]);
						if (hashtable3.ContainsKey("GroupName"))
						{
							context.SubreportContext.ContainingGroupInfo.GroupName = (string)SharedUtils.Decode(hashtable3["GroupName"]);
						}
						if (hashtable3.ContainsKey("GroupPath"))
						{
							context.SubreportContext.ContainingGroupInfo.GroupPath = ViewerGlobal.ConvertStringToIntArray((string)SharedUtils.Decode(hashtable3["GroupPath"]));
						}
					}
				}
				else
				{
					context.SubreportContext = null;
				}
				Hashtable hashtable4 = (Hashtable)hashtable["ViewContext"];
				if (hashtable4 != null)
				{
					if (context.ViewContext == null)
					{
						context.ViewContext = new TotallerNodeID();
					}
					context.ViewContext.GroupLevel = (short)((int)hashtable4["GroupLevel"]);
					if (hashtable4.ContainsKey("GroupName"))
					{
						context.ViewContext.GroupName = (string)SharedUtils.Decode(hashtable4["GroupName"]);
					}
					if (hashtable4.ContainsKey("GroupPath"))
					{
						context.ViewContext.GroupPath = ViewerGlobal.ConvertStringToIntArray((string)SharedUtils.Decode(hashtable4["GroupPath"]));
					}
					if (hashtable4.ContainsKey("GroupNamePath"))
					{
						context.ViewContext.GroupNamePath = (string)SharedUtils.Decode(hashtable4["GroupNamePath"]);
					}
				}
				else
				{
					context.ViewContext = null;
				}
				context.PageNumber = (int)hashtable["PageNumber"];
			}
		}

		// Token: 0x04000213 RID: 531
		protected Unit m_RptContentWidth = new Unit(600.0);

		// Token: 0x04000214 RID: 532
		protected Unit m_RptContentHeight = new Unit(800.0);

		// Token: 0x04000215 RID: 533
		protected bool m_bEnableNavigation = true;

		// Token: 0x04000216 RID: 534
		protected bool m_bEnableDrillDown = true;

		// Token: 0x04000217 RID: 535
		protected PageRequestContext m_PageRequestContext = null;

		// Token: 0x04000218 RID: 536
		protected ArrayList m_Pages = new ArrayList();

		// Token: 0x04000219 RID: 537
		protected bool m_bIsLastPageNumberKnown = false;

		// Token: 0x0400021A RID: 538
		protected int m_nLastPageNumber = 0;

		// Token: 0x0400021B RID: 539
		protected TotallerTree m_Totaller = null;

		// Token: 0x0400021C RID: 540
		protected string m_sDisplayPathName = string.Empty;

		// Token: 0x0400021D RID: 541
		protected string m_sDrilldownTarget = "_self";

		// Token: 0x0400021E RID: 542
		private PrinterInfo m_PrinterInfo = null;

		// Token: 0x0400021F RID: 543
		private SecurityPermission m_serializePerm = new SecurityPermission(SecurityPermissionFlag.SerializationFormatter);
	}
}
