using System;
using System.Collections;
using System.IO;
using System.Text;
using System.Web.UI;
using System.Web.UI.Adapters;
using CrystalDecisions.CrystalReports.EPFPageObjectFactory;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.Shared;
using CrystalDecisions.Web.HtmlReportRender;

namespace CrystalDecisions.Web
{
	// Token: 0x02000034 RID: 52
	public class ReportPartsAgent : ReportAgentBase
	{
		// Token: 0x06000368 RID: 872 RVA: 0x00016998 File Offset: 0x00015998
		public ReportPartsAgent(ReportPartsAgent agent) : base(agent)
		{
			this.m_bEnableDrillDown = agent.m_bEnableDrillDown;
			this.m_bPersistLayout = agent.m_bPersistLayout;
			this.m_sUpBookMark = agent.m_sUpBookMark;
			this.m_sDownBookMark = agent.m_sDownBookMark;
			this.m_bIsLastPage = agent.m_bIsLastPage;
			this.m_bRotateSections = agent.m_bRotateSections;
			this.m_bHasBorder = agent.m_bHasBorder;
			this.m_nRecordNumber = agent.m_nRecordNumber;
			this.m_nZoomFactor = agent.m_nZoomFactor;
			this.m_bDisplayTitle = agent.m_bDisplayTitle;
			this.m_bDisplayHeadings = agent.m_bDisplayHeadings;
			this.m_PageAdapter = agent.m_PageAdapter;
			this.m_PostBackWriter = agent.m_PostBackWriter;
			if (agent.m_RequestContext != null)
			{
				this.m_RequestContext = agent.m_RequestContext;
			}
		}

		// Token: 0x06000369 RID: 873 RVA: 0x00016AD8 File Offset: 0x00015AD8
		public ReportPartsAgent()
		{
			this.m_RequestContext = (ReportPartRequestContext)this.CreateRequestContext();
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x0600036A RID: 874 RVA: 0x00016B74 File Offset: 0x00015B74
		// (set) Token: 0x0600036B RID: 875 RVA: 0x00016B8C File Offset: 0x00015B8C
		internal virtual PageAdapter PageAdapter
		{
			get
			{
				return this.m_PageAdapter;
			}
			set
			{
				this.m_PageAdapter = value;
			}
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x0600036C RID: 876 RVA: 0x00016B98 File Offset: 0x00015B98
		// (set) Token: 0x0600036D RID: 877 RVA: 0x00016BB0 File Offset: 0x00015BB0
		internal virtual HtmlTextWriter PostBackWriter
		{
			get
			{
				return this.m_PostBackWriter;
			}
			set
			{
				this.m_PostBackWriter = value;
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x0600036E RID: 878 RVA: 0x00016BBC File Offset: 0x00015BBC
		public PageObject ReportPartsPage
		{
			get
			{
				return this.m_Page;
			}
		}

		// Token: 0x0600036F RID: 879 RVA: 0x00016BD4 File Offset: 0x00015BD4
		public void ResetContext()
		{
			this.m_sUpBookMark = string.Empty;
			this.m_sDownBookMark = string.Empty;
			this.m_Page = null;
			this.ReportPartRequestContext.PageNumber = 1;
			this.ReportPartRequestContext.Bookmark = string.Empty;
			this.m_bIsLastPage = false;
		}

		// Token: 0x06000370 RID: 880 RVA: 0x00016C24 File Offset: 0x00015C24
		public void ClearPage()
		{
			this.m_Page = null;
		}

		// Token: 0x06000371 RID: 881 RVA: 0x00016C2E File Offset: 0x00015C2E
		public void ResetBookmark()
		{
			this.ReportPartRequestContext.Bookmark = string.Empty;
		}

		// Token: 0x06000372 RID: 882 RVA: 0x00016C42 File Offset: 0x00015C42
		internal virtual void ResetCachedPage()
		{
		}

		// Token: 0x06000373 RID: 883 RVA: 0x00016C48 File Offset: 0x00015C48
		public bool IsFirstPage()
		{
			return this.ReportPartRequestContext.PageNumber == 1;
		}

		// Token: 0x06000374 RID: 884 RVA: 0x00016C68 File Offset: 0x00015C68
		public bool IsLastPage()
		{
			return this.m_bIsLastPage;
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x06000375 RID: 885 RVA: 0x00016C80 File Offset: 0x00015C80
		// (set) Token: 0x06000376 RID: 886 RVA: 0x00016C98 File Offset: 0x00015C98
		public override RequestContext RequestContext
		{
			get
			{
				return this.m_RequestContext;
			}
			set
			{
				if (value is ReportPartRequestContext)
				{
					this.m_RequestContext = (ReportPartRequestContext)value;
					return;
				}
				throw new CrystalReportsException("Programming Error");
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06000377 RID: 887 RVA: 0x00016CD0 File Offset: 0x00015CD0
		internal ReportPartRequestContext ReportPartRequestContext
		{
			get
			{
				return this.RequestContext as ReportPartRequestContext;
			}
		}

		// Token: 0x06000378 RID: 888 RVA: 0x00016CF0 File Offset: 0x00015CF0
		protected override RequestContext CreateRequestContext()
		{
			return new ReportPartRequestContext();
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06000379 RID: 889 RVA: 0x00016D0C File Offset: 0x00015D0C
		// (set) Token: 0x0600037A RID: 890 RVA: 0x00016D24 File Offset: 0x00015D24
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

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x0600037B RID: 891 RVA: 0x00016D30 File Offset: 0x00015D30
		// (set) Token: 0x0600037C RID: 892 RVA: 0x00016D48 File Offset: 0x00015D48
		internal bool RotateSections
		{
			get
			{
				return this.m_bRotateSections;
			}
			set
			{
				this.m_bRotateSections = value;
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x0600037D RID: 893 RVA: 0x00016D54 File Offset: 0x00015D54
		// (set) Token: 0x0600037E RID: 894 RVA: 0x00016D6C File Offset: 0x00015D6C
		internal bool HasBorder
		{
			get
			{
				return this.m_bHasBorder;
			}
			set
			{
				this.m_bHasBorder = value;
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x0600037F RID: 895 RVA: 0x00016D78 File Offset: 0x00015D78
		// (set) Token: 0x06000380 RID: 896 RVA: 0x00016D90 File Offset: 0x00015D90
		public virtual int RecordNumber
		{
			get
			{
				return this.m_nRecordNumber;
			}
			set
			{
				this.m_nRecordNumber = value;
			}
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x06000381 RID: 897 RVA: 0x00016D9C File Offset: 0x00015D9C
		// (set) Token: 0x06000382 RID: 898 RVA: 0x00016DB4 File Offset: 0x00015DB4
		internal int ZoomFactor
		{
			get
			{
				return this.m_nZoomFactor;
			}
			set
			{
				this.m_nZoomFactor = value;
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x06000383 RID: 899 RVA: 0x00016DC0 File Offset: 0x00015DC0
		// (set) Token: 0x06000384 RID: 900 RVA: 0x00016DD8 File Offset: 0x00015DD8
		internal bool PersistLayout
		{
			get
			{
				return this.m_bPersistLayout;
			}
			set
			{
				this.m_bPersistLayout = value;
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x06000385 RID: 901 RVA: 0x00016DE4 File Offset: 0x00015DE4
		// (set) Token: 0x06000386 RID: 902 RVA: 0x00016DFC File Offset: 0x00015DFC
		public bool IsDisplayHeadings
		{
			get
			{
				return this.m_bDisplayHeadings;
			}
			set
			{
				this.m_bDisplayHeadings = value;
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x06000387 RID: 903 RVA: 0x00016E08 File Offset: 0x00015E08
		// (set) Token: 0x06000388 RID: 904 RVA: 0x00016E20 File Offset: 0x00015E20
		public bool IsDisplayTitle
		{
			get
			{
				return this.m_bDisplayTitle;
			}
			set
			{
				this.m_bDisplayTitle = value;
			}
		}

		// Token: 0x06000389 RID: 905 RVA: 0x00016E2C File Offset: 0x00015E2C
		public override void LoadViewState(object viewState, bool bRptSourceChangedByNavigation)
		{
			base.LoadViewState(viewState, bRptSourceChangedByNavigation);
			if (viewState != null)
			{
				Hashtable hashtable = (Hashtable)viewState;
				this.m_bIsLastPage = (bool)hashtable["IsLastPage"];
				this.m_bDisplayTitle = (bool)hashtable["DisplayTitle"];
				this.m_bDisplayHeadings = (bool)hashtable["DisplayHeadings"];
				Hashtable hashtable2 = (Hashtable)hashtable["PageRequestContext"];
				this.ReportPartRequestContext.PageNumber = (int)hashtable2["PageNumber"];
				this.ReportPartRequestContext.Bookmark = (string)hashtable2["CurrentBookmark"];
				this.m_sUpBookMark = (string)hashtable2["UpBookMark"];
				this.m_sDownBookMark = (string)hashtable2["DownBookMark"];
			}
		}

		// Token: 0x0600038A RID: 906 RVA: 0x00016F10 File Offset: 0x00015F10
		public override object SaveViewState()
		{
			Hashtable hashtable = (Hashtable)base.SaveViewState();
			hashtable["IsLastPage"] = this.m_bIsLastPage;
			hashtable["DisplayTitle"] = this.m_bDisplayTitle;
			hashtable["DisplayHeadings"] = this.m_bDisplayHeadings;
			if (this.ReportPartRequestContext != null)
			{
				Hashtable hashtable2 = (Hashtable)hashtable["PageRequestContext"];
				hashtable2["PageNumber"] = this.ReportPartRequestContext.PageNumber;
				hashtable2["CurrentBookmark"] = this.ReportPartRequestContext.Bookmark;
				hashtable2["UpBookMark"] = this.m_sUpBookMark;
				hashtable2["DownBookMark"] = this.m_sDownBookMark;
			}
			return hashtable;
		}

		// Token: 0x0600038B RID: 907 RVA: 0x00016FEC File Offset: 0x00015FEC
		internal virtual void Refresh()
		{
			ReportPartRequestContext reportPartRequestContext = new ReportPartRequestContext(this.ReportPartRequestContext);
			base.FillReportState(reportPartRequestContext);
			this.m_IReportSource.Refresh(reportPartRequestContext);
			if (!base.ReuseParameterValuesOnRefresh)
			{
				base.ClearParameterCurrentValues();
			}
			base.RequiresRefresh = true;
		}

		// Token: 0x0600038C RID: 908 RVA: 0x00017038 File Offset: 0x00016038
		internal virtual TotallerNodeID DrillGraph(string name, string dataContext, int xPos, int yPos)
		{
			DrillReportPartRequestContext drillReportPartRequestContext = new DrillReportPartRequestContext();
			drillReportPartRequestContext.XOffset = xPos;
			drillReportPartRequestContext.YOffset = yPos;
			drillReportPartRequestContext.ReportPartIDs = new ReportPartIDs
			{
				new ReportPartID
				{
					ObjectName = name,
					DataContext = dataContext
				}
			};
			if (this.m_RequestContext != null)
			{
				base.FillReportState(drillReportPartRequestContext);
			}
			if (base.RequiresRefresh)
			{
				this.m_IReportSource.Refresh(drillReportPartRequestContext);
			}
			TotallerNodeID result = this.m_IReportSource.DrillPartGraph(drillReportPartRequestContext);
			base.RequiresRefresh = false;
			return result;
		}

		// Token: 0x0600038D RID: 909 RVA: 0x000170DC File Offset: 0x000160DC
		public void GetParts(ReportPartIDs ids, EnumPagingState ePagingState, string title)
		{
			this.m_Page = null;
			if (ePagingState == EnumPagingState.NextPage)
			{
				this.ReportPartRequestContext.Bookmark = this.m_sDownBookMark;
				if (this.m_sDownBookMark != null && this.m_sDownBookMark != string.Empty)
				{
					this.ReportPartRequestContext.PageNumber++;
				}
			}
			else if (ePagingState == EnumPagingState.PreviousPage)
			{
				if (this.ReportPartRequestContext.PageNumber > 1)
				{
					this.ReportPartRequestContext.Bookmark = this.m_sUpBookMark;
					this.ReportPartRequestContext.PageNumber--;
				}
				else
				{
					this.ReportPartRequestContext.Bookmark = string.Empty;
					ePagingState = EnumPagingState.CurrentPage;
				}
			}
			this.ReportPartRequestContext.ReportPartIDs = ids;
			ReportPartRequestContext reportPartRequestContext = new ReportPartRequestContext(this.ReportPartRequestContext);
			reportPartRequestContext.ReportPartIDs = ids;
			reportPartRequestContext.PageSize = this.RecordNumber;
			reportPartRequestContext.SearchForward = (ePagingState != EnumPagingState.PreviousPage);
			base.FillReportState(reportPartRequestContext);
			if (base.RequiresRefresh)
			{
				this.m_IReportSource.Refresh(reportPartRequestContext);
			}
			Stream reportParts = this.m_IReportSource.GetReportParts(reportPartRequestContext);
			base.RequiresRefresh = false;
			if (reportParts == null)
			{
				throw new CrystalReportsException(ViewerSys.GetString("ID_InvalidPageErr"));
			}
			try
			{
				PageObjectFactory pageObjectFactory = new PageObjectFactory();
				this.m_Page = pageObjectFactory.GetPage(reportParts);
				this.SetPageInfo(this.m_Page);
				if (!this.PersistLayout)
				{
					this.AdjustPageObject(ids);
				}
				if (title != null && title.Length > 0 && this.m_Page.PageInfo != null)
				{
					this.m_Page.PageInfo.ReportTitle = title;
				}
			}
			catch
			{
				throw new CrystalReportsException(ViewerSys.GetString("ID_PageRenderErr"));
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x0600038E RID: 910 RVA: 0x000172CC File Offset: 0x000162CC
		internal bool HasReportPartsData
		{
			get
			{
				try
				{
					if (this.m_Page.SectionInstances[0].ReportObjectInstances[0].Size.Width > 0 && this.m_Page.SectionInstances[0].ReportObjectInstances[0].Size.Height > 0)
					{
						return true;
					}
				}
				catch
				{
					return false;
				}
				return false;
			}
		}

		// Token: 0x0600038F RID: 911 RVA: 0x0001735C File Offset: 0x0001635C
		public ReportPartIDs GetInitialReportParts()
		{
			ReportPartRequestContext reportPartRequestContext = new ReportPartRequestContext(this.ReportPartRequestContext);
			base.FillReportState(reportPartRequestContext);
			if (base.RequiresRefresh)
			{
				this.m_IReportSource.Refresh(reportPartRequestContext);
			}
			ReportPartIDs initialReportParts = this.m_IReportSource.GetInitialReportParts(reportPartRequestContext);
			base.RequiresRefresh = false;
			return initialReportParts;
		}

		// Token: 0x06000390 RID: 912 RVA: 0x000173B4 File Offset: 0x000163B4
		private bool IsSupportedObjectInstance(ReportObjectInstance reportObject)
		{
			bool result;
			if (ViewerGlobal.IsWMLClient || ViewerGlobal.IsCHTMLClient)
			{
				switch (reportObject.Kind)
				{
				case ReportObjectInstanceKind.FieldObjectInstance:
				case ReportObjectInstanceKind.FieldInstanceInGridObject:
				case ReportObjectInstanceKind.NumericFieldObjectInstance:
				case ReportObjectInstanceKind.TextObjectInstance:
				case ReportObjectInstanceKind.TextFieldObjectInstance:
					return true;
				}
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06000391 RID: 913 RVA: 0x00017414 File Offset: 0x00016414
		private void AdjustPageObject(ReportPartIDs ids)
		{
			PageObject pageObject = new PageObject();
			SectionInstances sectionInstances = new SectionInstances();
			pageObject.SectionInstances = sectionInstances;
			SectionInstances sectionInstances2 = this.m_Page.SectionInstances;
			if (!this.m_bRotateSections)
			{
				int i = 0;
				int count = sectionInstances2.Count;
				while (i < count)
				{
					SectionInstance sectionInstance = new SectionInstance();
					ReportObjectInstances reportObjectInstances = new ReportObjectInstances();
					sectionInstance.ReportObjectInstances = reportObjectInstances;
					sectionInstances.Add(sectionInstance);
					SectionInstance sectionInstance2 = sectionInstances2[i];
					ReportObjectInstances reportObjectInstances2 = sectionInstance2.ReportObjectInstances;
					int count2 = reportObjectInstances2.Count;
					for (int j = 0; j < ids.Count; j++)
					{
						string objectName = ids[j].ObjectName;
						string a = objectName.ToLower();
						bool flag = false;
						for (int k = 0; k < count2; k++)
						{
							ReportObjectInstance reportObjectInstance = reportObjectInstances2[k];
							string text = reportObjectInstance.ObjectName.ToLower();
							if (a == text)
							{
								if (!this.IsSupportedObjectInstance(reportObjectInstance))
								{
									break;
								}
								reportObjectInstances.Add(reportObjectInstance);
								flag = true;
								if (k + 1 < count2)
								{
									ReportObjectInstance reportObjectInstance2 = reportObjectInstances2[k + 1];
									string b = reportObjectInstance2.ObjectName.ToLower();
									if (!(text == b))
									{
										break;
									}
									reportObjectInstance.HasObjectEnded = false;
								}
							}
						}
						if (!flag)
						{
							reportObjectInstances.Add(this.CreatePlaceHolder(objectName));
						}
					}
					i++;
				}
				if (this.IsDisplayHeadings)
				{
					this.CreateHeadingSection(pageObject, ids);
				}
			}
			else
			{
				for (int j = 0; j < ids.Count; j++)
				{
					SectionInstance sectionInstance = new SectionInstance();
					ReportObjectInstances reportObjectInstances = new ReportObjectInstances();
					sectionInstance.ReportObjectInstances = reportObjectInstances;
					sectionInstances.Add(sectionInstance);
					string objectName = ids[j].ObjectName;
					string a = objectName.ToLower();
					int i = 0;
					int count = sectionInstances2.Count;
					while (i < count)
					{
						SectionInstance sectionInstance2 = sectionInstances2[i];
						ReportObjectInstances reportObjectInstances2 = sectionInstance2.ReportObjectInstances;
						int count2 = reportObjectInstances2.Count;
						bool flag = false;
						for (int k = 0; k < count2; k++)
						{
							ReportObjectInstance reportObjectInstance = reportObjectInstances2[k];
							string text = reportObjectInstance.ObjectName.ToLower();
							if (a == text)
							{
								if (!this.IsSupportedObjectInstance(reportObjectInstance))
								{
									break;
								}
								reportObjectInstances.Add(reportObjectInstance);
								flag = true;
								if (k + 1 < count2)
								{
									ReportObjectInstance reportObjectInstance2 = reportObjectInstances2[k + 1];
									string b = reportObjectInstance2.ObjectName.ToLower();
									if (!(text == b))
									{
										break;
									}
									reportObjectInstance.HasObjectEnded = false;
								}
							}
						}
						if (!flag)
						{
							reportObjectInstances.Add(this.CreatePlaceHolder(objectName));
						}
						i++;
					}
					if (this.IsDisplayHeadings)
					{
						this.AddHeadingObject(reportObjectInstances, objectName);
					}
				}
			}
			this.m_Page = pageObject;
		}

		// Token: 0x06000392 RID: 914 RVA: 0x00017788 File Offset: 0x00016788
		private void SetPageInfo(PageObject page)
		{
			this.ReportPartRequestContext.PageNumber = page.PageNumber;
			this.m_bIsLastPage = page.LastPage;
			SectionInstances sectionInstances = page.SectionInstances;
			int count = sectionInstances.Count;
			if (count > 0 && sectionInstances[0].TotallerNodeID == null)
			{
				string text = "";
				if (this.ReportPartRequestContext.ReportPartIDs.Count > 0)
				{
					text = this.ReportPartRequestContext.ReportPartIDs[0].DataContext;
				}
				if (text == null)
				{
					text = "";
				}
				int iUpBookMark = (this.ReportPartRequestContext.PageNumber - 1) * this.m_nRecordNumber;
				int num = this.ReportPartRequestContext.PageNumber * this.m_nRecordNumber - 1;
				if (text.Length > 0)
				{
					int num2 = text.LastIndexOf('*');
					if (num2 > -1)
					{
						string sBookMark = text.Replace("*", string.Empty);
						this.ReportPartRequestContext.Bookmark = this.MakeCurrentBookmarkFromDataContext(sBookMark, iUpBookMark);
						this.m_sUpBookMark = text.Replace("*", iUpBookMark.ToString());
						this.m_sDownBookMark = text.Replace("*", num.ToString());
						return;
					}
					char c = text[text.Length - 1];
					if (text[0] == '/' && c != '/')
					{
						text += "/";
					}
					else if (c != '-')
					{
						text += "-";
					}
				}
				this.ReportPartRequestContext.Bookmark = this.MakeCurrentBookmarkFromDataContext(text, iUpBookMark);
				this.m_sUpBookMark = text + iUpBookMark.ToString();
				this.m_sDownBookMark = text + num.ToString();
			}
			else
			{
				for (int i = 0; i < count; i++)
				{
					SectionInstance sectionInstance = sectionInstances[i];
					if (sectionInstance.TotallerNodeID != null)
					{
						int[] groupPath = sectionInstance.TotallerNodeID.GroupPath;
						this.m_sUpBookMark = SharedUtils.ConvertIntArrayToString(groupPath);
						if (this.ReportPartRequestContext.Bookmark != null && this.ReportPartRequestContext.Bookmark.Length != 0)
						{
							this.ReportPartRequestContext.Bookmark = this.MakeCurrentBookmark(groupPath);
						}
						break;
					}
				}
				for (int i = count - 1; i >= 0; i--)
				{
					SectionInstance sectionInstance = sectionInstances[i];
					if (sectionInstance.TotallerNodeID != null)
					{
						int[] groupPath = sectionInstance.TotallerNodeID.GroupPath;
						this.m_sDownBookMark = SharedUtils.ConvertIntArrayToString(groupPath);
						break;
					}
				}
			}
		}

		// Token: 0x06000393 RID: 915 RVA: 0x00017A60 File Offset: 0x00016A60
		internal string MakeCurrentBookmarkFromDataContext(string sBookMark, int iUpBookMark)
		{
			iUpBookMark--;
			string result;
			if (iUpBookMark < 0)
			{
				result = string.Empty;
			}
			else
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(sBookMark);
				stringBuilder.Append(iUpBookMark);
				result = stringBuilder.ToString();
			}
			return result;
		}

		// Token: 0x06000394 RID: 916 RVA: 0x00017AA8 File Offset: 0x00016AA8
		internal string MakeCurrentBookmark(int[] groupPath)
		{
			int num = groupPath[groupPath.Length - 1];
			num--;
			string result;
			if (num < 0)
			{
				result = string.Empty;
			}
			else
			{
				int[] array = (int[])groupPath.Clone();
				array[array.Length - 1] = num;
				result = SharedUtils.ConvertIntArrayToString(array);
			}
			return result;
		}

		// Token: 0x06000395 RID: 917 RVA: 0x00017AF4 File Offset: 0x00016AF4
		internal virtual HtmlContent Render(string sPostBackPrefix, string controlID, bool hasPageNavigationButtons)
		{
			if (this.DesignMode)
			{
				base.RemoveExpiredImageFiles();
			}
			this.m_HtmlContent = new HtmlContent();
			HtmlContent htmlContent;
			if (this.m_Page == null)
			{
				htmlContent = this.m_HtmlContent;
			}
			else
			{
				try
				{
					ReportContentRender reportContentRender;
					if (this.PersistLayout && !ViewerGlobal.IsMobileDevice)
					{
						reportContentRender = new ReportPageRender();
						((ReportPageRender)reportContentRender).IsForReportParts = true;
						if (ViewerGlobal.IsXHTMLClient)
						{
							reportContentRender.OutputSchema = HtmlOutputSchema.Xhtml;
						}
						else
						{
							reportContentRender.OutputSchema = (base.IsUpLevel ? HtmlOutputSchema.Html40 : HtmlOutputSchema.Html32);
						}
					}
					else
					{
						reportContentRender = new ReportPartsRender();
						if (ViewerGlobal.IsXHTMLClient)
						{
							reportContentRender.OutputSchema = HtmlOutputSchema.Xhtml;
						}
						else
						{
							reportContentRender.OutputSchema = (base.IsUpLevel ? HtmlOutputSchema.Html40 : HtmlOutputSchema.Html32);
						}
					}
					if (reportContentRender is ReportPartsRender)
					{
						if (hasPageNavigationButtons)
						{
							((ReportPartsRender)reportContentRender).HasPrevButton = !this.IsFirstPage();
							((ReportPartsRender)reportContentRender).HasNextButton = !this.IsLastPage();
						}
						else
						{
							((ReportPartsRender)reportContentRender).HasPrevButton = false;
							((ReportPartsRender)reportContentRender).HasNextButton = false;
						}
					}
					base.RendererEventAgent.Connect(reportContentRender);
					reportContentRender.DesignTimeRender = this.DesignMode;
					reportContentRender.ImageOutputDirectory = (this.DesignMode ? base.DesignTimeImageOutputDirectory : this.ImageOutputDirectory);
					reportContentRender.ImagePrefix = (this.DesignMode ? base.DesignTimeImageOutputDirectory : ViewerGlobal.RuntimeImageHandlerService);
					reportContentRender.EnableImageCleanerStartupSettings = !this.DesignMode;
					reportContentRender.ImageSuffix = "";
					reportContentRender.ImageFilePrefix = ViewerGlobal.TEMP_IMAGE_PREFIX;
					reportContentRender.PostBackControlID = controlID;
					reportContentRender.EnableDrilldown = this.m_bEnableDrillDown;
					reportContentRender.DrilldownPrefix = sPostBackPrefix + "'";
					reportContentRender.DrilldownSuffix = "')";
					reportContentRender.GraphDrilldownPrefix = sPostBackPrefix;
					reportContentRender.GraphDrilldownSuffix = ")";
					reportContentRender.ZoomFactor = (double)this.m_nZoomFactor / 100.0;
					reportContentRender.EnableToolTips = base.EnableToolTips;
					if (!this.PersistLayout)
					{
						if (reportContentRender is ReportPartsRender)
						{
							ReportPartsRender reportPartsRender = (ReportPartsRender)reportContentRender;
							reportPartsRender.HasBorder = this.m_bHasBorder;
							reportPartsRender.IsDisplayTitle = this.m_bDisplayTitle;
						}
					}
					if (base.HyperlinkTarget != null && base.HyperlinkTarget.Length > 0)
					{
						reportContentRender.HyperlinkTarget = base.HyperlinkTarget;
					}
					reportContentRender.OnRenderStyle += base.OnRenderStyle;
					reportContentRender.OnRenderScript += base.OnRenderScript;
					reportContentRender.BeforeRenderDrilldown += base.OnBeforeRenderDrilldown;
					if (this.m_PageAdapter != null && this.m_PostBackWriter != null)
					{
						reportContentRender.PageAdapter = this.m_PageAdapter;
						reportContentRender.PostBackWriter = this.m_PostBackWriter;
						reportContentRender.DrilldownPrefix = "";
						reportContentRender.DrilldownSuffix = "";
						reportContentRender.Render(this.m_Page, this.m_PostBackWriter);
					}
					else
					{
						HtmlContent htmlContent2 = this.m_HtmlContent;
						htmlContent2.Body += reportContentRender.Render(this.m_Page);
					}
					reportContentRender.OnRenderStyle -= base.OnRenderStyle;
					reportContentRender.OnRenderScript -= base.OnRenderScript;
					reportContentRender.BeforeRenderDrilldown -= base.OnBeforeRenderDrilldown;
					base.RendererEventAgent.Disconnect(reportContentRender);
				}
				catch
				{
					throw;
				}
				htmlContent = this.m_HtmlContent;
			}
			return htmlContent;
		}

		// Token: 0x06000396 RID: 918 RVA: 0x00017EB0 File Offset: 0x00016EB0
		private void AddHeadingObject(ReportObjectInstances objects, string fieldHeading)
		{
			if (objects != null && objects.Count > 0)
			{
				TextObjectInstance textObjectInstance = this.CreateHeadingObject(fieldHeading);
				if (textObjectInstance != null)
				{
					objects.Insert(0, textObjectInstance);
				}
			}
		}

		// Token: 0x06000397 RID: 919 RVA: 0x00017EF0 File Offset: 0x00016EF0
		private TextObjectInstance CreateHeadingObject(string name)
		{
			if (name == null)
			{
				name = "";
			}
			return new TextObjectInstance(name)
			{
				ObjectName = name,
				Adornment = new Adornment()
			};
		}

		// Token: 0x06000398 RID: 920 RVA: 0x00017F34 File Offset: 0x00016F34
		private TextObjectInstance CreatePlaceHolder(string name)
		{
			return new TextObjectInstance("")
			{
				ObjectName = name,
				Adornment = new Adornment()
			};
		}

		// Token: 0x06000399 RID: 921 RVA: 0x00017F68 File Offset: 0x00016F68
		private void CreateHeadingSection(PageObject page, ReportPartIDs ids)
		{
			if (page != null && ids != null)
			{
				SectionInstances sectionInstances = page.SectionInstances;
				if (sectionInstances != null && sectionInstances.Count > 0)
				{
					SectionInstance sectionInstance = new SectionInstance();
					ReportObjectInstances reportObjectInstances = new ReportObjectInstances();
					sectionInstance.ReportObjectInstances = reportObjectInstances;
					bool flag = false;
					int i = 0;
					int count = ids.Count;
					while (i < count)
					{
						string objectName = ids[i].ObjectName;
						TextObjectInstance textObjectInstance = this.CreateHeadingObject(objectName);
						if (textObjectInstance != null)
						{
							reportObjectInstances.Add(textObjectInstance);
							flag = true;
						}
						i++;
					}
					if (flag)
					{
						sectionInstances.Insert(0, sectionInstance);
					}
				}
			}
		}

		// Token: 0x0400023F RID: 575
		protected bool m_bEnableDrillDown = true;

		// Token: 0x04000240 RID: 576
		protected bool m_bPersistLayout = false;

		// Token: 0x04000241 RID: 577
		private string m_sUpBookMark = string.Empty;

		// Token: 0x04000242 RID: 578
		private string m_sDownBookMark = string.Empty;

		// Token: 0x04000243 RID: 579
		private bool m_bIsLastPage = false;

		// Token: 0x04000244 RID: 580
		private bool m_bRotateSections = false;

		// Token: 0x04000245 RID: 581
		private bool m_bHasBorder = false;

		// Token: 0x04000246 RID: 582
		private int m_nRecordNumber = 10;

		// Token: 0x04000247 RID: 583
		private int m_nZoomFactor = 100;

		// Token: 0x04000248 RID: 584
		private bool m_bDisplayTitle = false;

		// Token: 0x04000249 RID: 585
		private bool m_bDisplayHeadings = false;

		// Token: 0x0400024A RID: 586
		protected ReportPartRequestContext m_RequestContext = null;

		// Token: 0x0400024B RID: 587
		private PageObject m_Page = null;

		// Token: 0x0400024C RID: 588
		private PageAdapter m_PageAdapter = null;

		// Token: 0x0400024D RID: 589
		private HtmlTextWriter m_PostBackWriter = null;
	}
}
