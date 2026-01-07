using System;
using System.Collections;
using System.ComponentModel;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CrystalDecisions.Reporting.WebControls;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;
using CrystalDecisions.Web.Design;
using CrystalDecisions.Web.HtmlReportRender;

namespace CrystalDecisions.Web
{
	// Token: 0x0200001A RID: 26
	[ToolboxItem(false)]
	[DefaultProperty("ReportSourceID")]
	[DefaultEvent("Init")]
	public class CrystalReportViewerBase : WebControl, IPostBackEventHandler, INamingContainer
	{
		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000154 RID: 340 RVA: 0x0000A0C0 File Offset: 0x000090C0
		// (set) Token: 0x06000155 RID: 341 RVA: 0x0000A0D8 File Offset: 0x000090D8
		protected Hashtable StateTable
		{
			get
			{
				return this.m_viewState;
			}
			set
			{
				this.m_viewState = value;
			}
		}

		// Token: 0x06000156 RID: 342 RVA: 0x0000A0E2 File Offset: 0x000090E2
		[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			this.EnsureChildControls();
			this.InitProperties();
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000157 RID: 343 RVA: 0x0000A0FC File Offset: 0x000090FC
		// (set) Token: 0x06000158 RID: 344 RVA: 0x0000A120 File Offset: 0x00009120
		[DefaultValue(true)]
		[Category("Appearance")]
		[ViewerSysDescription("ID_EnableToolTipsDescr")]
		public bool EnableToolTips
		{
			get
			{
				this.EnsureChildControls();
				return this.ReportAgent.EnableToolTips;
			}
			set
			{
				this.EnsureChildControls();
				this.ReportAgent.EnableToolTips = value;
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000159 RID: 345 RVA: 0x0000A138 File Offset: 0x00009138
		// (set) Token: 0x0600015A RID: 346 RVA: 0x0000A198 File Offset: 0x00009198
		[ViewerSysCategory("ID_Category_Data")]
		[ViewerSysDescription("ID_ReportSourceIDDescr")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		public virtual string ReportSourceID
		{
			get
			{
				string result;
				if (this.m_bIsInitialized)
				{
					result = this.m_ReportSourceID;
				}
				else if (this.ViewState[CrystalReportViewerBase.VS_REPORT_SOURCE_ID] != null)
				{
					result = (string)this.ViewState[CrystalReportViewerBase.VS_REPORT_SOURCE_ID];
				}
				else
				{
					result = string.Empty;
				}
				return result;
			}
			set
			{
				if (!(this.m_ReportSourceID == value))
				{
					this.ReportSource = null;
					if (this.m_bIsInitialized)
					{
						this.m_ReportSourceID = value;
					}
					else
					{
						this.ViewState[CrystalReportViewerBase.VS_REPORT_SOURCE_ID] = value;
					}
					EventHandler eventHandler = (EventHandler)base.Events[CrystalReportViewerBase.EventReportSourceChange];
					if (eventHandler != null)
					{
						eventHandler(this, new EventArgs());
					}
				}
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x0600015B RID: 347 RVA: 0x0000A218 File Offset: 0x00009218
		// (set) Token: 0x0600015C RID: 348 RVA: 0x0000A23C File Offset: 0x0000923C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[ViewerSysCategory("ID_Category_Data")]
		[ViewerSysDescription("ID_ReportSourceDescr")]
		[DefaultValue(null)]
		[Bindable(true)]
		[Browsable(false)]
		public virtual object ReportSource
		{
			get
			{
				this.EnsureChildControls();
				return this.ReportAgent.ReportSource;
			}
			set
			{
				if (!this.InternalIsReportSourceChangedByNavigation)
				{
					object obj = value;
					if (obj is string && !File.Exists((string)obj) && HttpContext.Current != null)
					{
						string text = obj as string;
						if (text.ToLower().EndsWith(".rpt"))
						{
							try
							{
								string text2 = HttpContext.Current.Server.MapPath(text);
								if (!string.IsNullOrEmpty(text2) && File.Exists(text2))
								{
									obj = text2;
								}
							}
							catch (HttpException exception)
							{
								exception = new HttpException(ViewerSys.GetString("ID_InvalidReportSourceErr"));
								this.HandleError(exception, EnumAspNetLifeCycleStage.OnLoadStage);
							}
						}
					}
					if (this.m_bIsInitialized)
					{
						this.ReportAgent.ReportSource = obj;
					}
					else
					{
						this.ViewState[CrystalReportViewerBase.VS_REPORT_SOURCE] = obj;
					}
					EventHandler eventHandler = (EventHandler)base.Events[CrystalReportViewerBase.EventReportSourceChange];
					if (eventHandler != null)
					{
						eventHandler(this, new EventArgs());
					}
				}
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x0600015D RID: 349 RVA: 0x0000A370 File Offset: 0x00009370
		// (set) Token: 0x0600015E RID: 350 RVA: 0x0000A39B File Offset: 0x0000939B
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[ViewerSysDescription("ID_ReportSourceClassFactoryNameDescr")]
		[Browsable(false)]
		[Bindable(false)]
		[DefaultValue(null)]
		public string ReportSourceClassFactoryName
		{
			get
			{
				this.EnsureChildControls();
				this.AutoDataBindIfNeeded();
				return this.ReportAgent.ReportSourceClassFactoryName;
			}
			set
			{
				this.EnsureChildControls();
				this.AutoDataBindIfNeeded();
				this.ReportAgent.ReportSourceClassFactoryName = value;
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x0600015F RID: 351 RVA: 0x0000A3BC File Offset: 0x000093BC
		// (set) Token: 0x06000160 RID: 352 RVA: 0x0000A3E0 File Offset: 0x000093E0
		[Bindable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[ViewerSysDescription("ID_EnterpriseLogonDescr")]
		[Browsable(false)]
		[DefaultValue(null)]
		public object EnterpriseLogon
		{
			get
			{
				this.EnsureChildControls();
				return this.ReportAgent.EnterpriseLogon;
			}
			set
			{
				this.EnsureChildControls();
				this.ReportAgent.EnterpriseLogon = value;
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000161 RID: 353 RVA: 0x0000A3F8 File Offset: 0x000093F8
		// (set) Token: 0x06000162 RID: 354 RVA: 0x0000A424 File Offset: 0x00009424
		[ViewerSysDescription("ID_ParameterFieldInfoDescr")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Bindable(true)]
		[Browsable(false)]
		[DefaultValue(null)]
		public ParameterFields ParameterFieldInfo
		{
			get
			{
				this.EnsureChildControls();
				this.AutoDataBindIfNeeded();
				return this.ReportAgent.ParameterFieldInfo;
			}
			set
			{
				if (!this.InternalIsReportSourceChangedByNavigation)
				{
					if (this.m_bIsInitialized)
					{
						this.AutoDataBindIfNeeded();
						this.ReportAgent.ParameterFieldInfo = value;
					}
					else
					{
						this.ViewState[CrystalReportViewerBase.VS_PARAMETERS] = value;
					}
				}
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000163 RID: 355 RVA: 0x0000A47C File Offset: 0x0000947C
		// (set) Token: 0x06000164 RID: 356 RVA: 0x0000A4A8 File Offset: 0x000094A8
		[Browsable(false)]
		[ViewerSysDescription("ID_LogOnInfoDescr")]
		[Bindable(true)]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public TableLogOnInfos LogOnInfo
		{
			get
			{
				this.EnsureChildControls();
				this.AutoDataBindIfNeeded();
				return this.ReportAgent.LogOnInfo;
			}
			set
			{
				if (!this.InternalIsReportSourceChangedByNavigation)
				{
					if (this.m_bIsInitialized)
					{
						this.AutoDataBindIfNeeded();
						this.ReportAgent.LogOnInfo = value;
					}
					else
					{
						this.ViewState[CrystalReportViewerBase.VS_DATABASE_LOGONS] = value;
					}
				}
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x06000165 RID: 357 RVA: 0x0000A500 File Offset: 0x00009500
		// (set) Token: 0x06000166 RID: 358 RVA: 0x0000A544 File Offset: 0x00009544
		[ViewerSysDescription("ID_SelectionFormulaDescr")]
		[DefaultValue("")]
		[ViewerSysCategory("ID_Category_Data")]
		public string SelectionFormula
		{
			get
			{
				string selectionFormula;
				if (this.DesignTime)
				{
					selectionFormula = this.m_SelectionFormula;
				}
				else
				{
					this.EnsureChildControls();
					this.AutoDataBindIfNeeded();
					selectionFormula = this.ReportAgent.SelectionFormula;
				}
				return selectionFormula;
			}
			set
			{
				if (this.DesignTime)
				{
					this.m_SelectionFormula = value;
				}
				else if (!this.InternalIsReportSourceChangedByNavigation)
				{
					if (this.m_bIsInitialized)
					{
						this.AutoDataBindIfNeeded();
						this.ReportAgent.SelectionFormula = value;
					}
					else
					{
						this.ViewState[CrystalReportViewerBase.VS_SELECTION_FORMULA] = value;
					}
				}
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000167 RID: 359 RVA: 0x0000A5B4 File Offset: 0x000095B4
		// (set) Token: 0x06000168 RID: 360 RVA: 0x0000A5F8 File Offset: 0x000095F8
		[ViewerSysDescription("ID_ViewTimeSelectionFormulaDescr")]
		[ViewerSysCategory("ID_Category_Data")]
		[DefaultValue("")]
		public string ViewTimeSelectionFormula
		{
			get
			{
				string viewTimeSelectionFormula;
				if (this.DesignTime)
				{
					viewTimeSelectionFormula = this.m_ViewTimeSelectionFormula;
				}
				else
				{
					this.EnsureChildControls();
					this.AutoDataBindIfNeeded();
					viewTimeSelectionFormula = this.ReportAgent.ViewTimeSelectionFormula;
				}
				return viewTimeSelectionFormula;
			}
			set
			{
				if (this.DesignTime)
				{
					this.m_ViewTimeSelectionFormula = value;
				}
				else if (!this.InternalIsReportSourceChangedByNavigation)
				{
					if (this.m_bIsInitialized)
					{
						this.AutoDataBindIfNeeded();
						this.ReportAgent.ViewTimeSelectionFormula = value;
					}
					else
					{
						this.ViewState[CrystalReportViewerBase.VS_VIEWTIME_SELECTION_FORMULA] = value;
					}
				}
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000169 RID: 361 RVA: 0x0000A668 File Offset: 0x00009668
		// (set) Token: 0x0600016A RID: 362 RVA: 0x0000A680 File Offset: 0x00009680
		[RefreshProperties(RefreshProperties.All)]
		[TypeConverter(typeof(ClientTargetBehaviorConverter))]
		[ViewerSysDescription("ID_ClientTargetDescr")]
		[ViewerSysCategory("ID_Category_Misc")]
		[DefaultValue("Auto")]
		public virtual string ClientTarget
		{
			get
			{
				return this.m_ClientTarget;
			}
			set
			{
				if (!ClientTargetValues.IsKnownValue(value))
				{
					throw new ArgumentException();
				}
				this.m_ClientTarget = value;
				this.EnsureChildControls();
				this.CheckUpLevel();
				EventHandler eventHandler = (EventHandler)base.Events[CrystalReportViewerBase.EventClientTargetChange];
				if (eventHandler != null)
				{
					eventHandler(this, new EventArgs());
				}
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x0600016B RID: 363 RVA: 0x0000A6E0 File Offset: 0x000096E0
		// (set) Token: 0x0600016C RID: 364 RVA: 0x0000A704 File Offset: 0x00009704
		[DefaultValue("_self")]
		[Category("Behavior")]
		[ViewerSysDescription("ID_HyperlinkTargetDescr")]
		public string HyperlinkTarget
		{
			get
			{
				this.EnsureChildControls();
				return this.ReportAgent.HyperlinkTarget;
			}
			set
			{
				this.EnsureChildControls();
				this.ReportAgent.HyperlinkTarget = value;
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x0600016D RID: 365 RVA: 0x0000A71C File Offset: 0x0000971C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public RequestContext RequestContext
		{
			get
			{
				this.EnsureChildControls();
				this.AutoDataBindIfNeeded();
				return this.ReportAgent.RequestContext;
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x0600016E RID: 366 RVA: 0x0000A748 File Offset: 0x00009748
		// (set) Token: 0x0600016F RID: 367 RVA: 0x0000A75B File Offset: 0x0000975B
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual ReportAgentBase ReportAgent
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000170 RID: 368 RVA: 0x0000A75E File Offset: 0x0000975E
		// (remove) Token: 0x06000171 RID: 369 RVA: 0x0000A773 File Offset: 0x00009773
		[Browsable(false)]
		internal event EventHandler ReportSourceChange
		{
			add
			{
				base.Events.AddHandler(CrystalReportViewerBase.EventReportSourceChange, value);
			}
			remove
			{
				base.Events.RemoveHandler(CrystalReportViewerBase.EventReportSourceChange, value);
			}
		}

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06000172 RID: 370 RVA: 0x0000A788 File Offset: 0x00009788
		// (remove) Token: 0x06000173 RID: 371 RVA: 0x0000A79D File Offset: 0x0000979D
		[Browsable(false)]
		internal event EventHandler ClientTargetChange
		{
			add
			{
				base.Events.AddHandler(CrystalReportViewerBase.EventClientTargetChange, value);
			}
			remove
			{
				base.Events.RemoveHandler(CrystalReportViewerBase.EventClientTargetChange, value);
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000174 RID: 372 RVA: 0x0000A7B4 File Offset: 0x000097B4
		// (set) Token: 0x06000175 RID: 373 RVA: 0x0000A7CC File Offset: 0x000097CC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public virtual bool InternalIsReportSourceChangedByNavigation
		{
			get
			{
				return this.m_bIsReportSourceChangedByNavigation;
			}
			set
			{
				this.m_bIsReportSourceChangedByNavigation = value;
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000176 RID: 374 RVA: 0x0000A7D8 File Offset: 0x000097D8
		// (set) Token: 0x06000177 RID: 375 RVA: 0x0000A7F0 File Offset: 0x000097F0
		[UrlProperty]
		[DefaultValue("")]
		[Category("Appearance")]
		[Bindable(true)]
		[Browsable(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[ViewerSysDescription("ID_CssFilenameDescr")]
		[NotifyParentProperty(true)]
		[EditorBrowsable(EditorBrowsableState.Always)]
		public string CssFilename
		{
			get
			{
				return this.m_css;
			}
			set
			{
				this.m_css = value;
				if (this.m_css.IndexOf('\\') > -1)
				{
					this.m_css = this.m_css.Replace('\\', '/');
				}
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000178 RID: 376 RVA: 0x0000A834 File Offset: 0x00009834
		// (set) Token: 0x06000179 RID: 377 RVA: 0x0000A84C File Offset: 0x0000984C
		protected DatabaseLogOnList DatabaseLogOnList
		{
			get
			{
				return this.m_ReportDatabaseLogonPrompt;
			}
			set
			{
				this.m_ReportDatabaseLogonPrompt = value;
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x0600017A RID: 378 RVA: 0x0000A858 File Offset: 0x00009858
		// (set) Token: 0x0600017B RID: 379 RVA: 0x0000A870 File Offset: 0x00009870
		protected ParameterList ParameterList
		{
			get
			{
				return this.m_ReportParameterPrompt;
			}
			set
			{
				this.m_ReportParameterPrompt = value;
			}
		}

		// Token: 0x0600017D RID: 381 RVA: 0x0000A924 File Offset: 0x00009924
		internal string GetNoReportSourceHTML()
		{
			return ViewerGlobal.GetNoReportSourceHTML(ViewerSys.GetString("ID_NoReportSourceID"), base.Site, this.ID, this.Width, this.Height, base.GetType());
		}

		// Token: 0x0600017E RID: 382 RVA: 0x0000A964 File Offset: 0x00009964
		internal string GetErrorDisplayHTML(Exception e)
		{
			return ViewerGlobal.GetErrorDisplayHTML(e, base.Site, this.ID, this.Width, this.Height, base.GetType());
		}

		// Token: 0x0600017F RID: 383 RVA: 0x0000A99C File Offset: 0x0000999C
		[AspNetHostingPermission(SecurityAction.Demand, Level = AspNetHostingPermissionLevel.Minimal)]
		protected override void CreateChildControls()
		{
			try
			{
				base.CreateChildControls();
				if (this.m_ReportDatabaseLogonPrompt == null)
				{
					this.m_ReportDatabaseLogonPrompt = new DatabaseLogOnList();
					this.m_ReportDatabaseLogonPrompt.LogOnSubmit += this.DatabaseLogonPrompt_LogOnSubmit;
					this.m_ReportDatabaseLogonPrompt.Visible = false;
					this.m_ReportDatabaseLogonPrompt.ShowHeader = true;
				}
				this.Controls.Add(this.m_ReportDatabaseLogonPrompt);
				if (this.m_ReportParameterPrompt == null)
				{
					this.m_ReportParameterPrompt = new ParameterList();
					this.m_ReportParameterPrompt.ParameterSubmit += this.ParameterPrompt_ParameterSubmit;
					this.m_ReportParameterPrompt.Visible = false;
					this.m_ReportParameterPrompt.ShowHeader = true;
				}
				this.Controls.Add(this.m_ReportParameterPrompt);
			}
			catch (Exception exception)
			{
				this.HandleError(exception, EnumAspNetLifeCycleStage.OnInitStage);
			}
			catch
			{
				CrystalReportsException exception2 = new CrystalReportsException("Non-CLS Exception");
				this.HandleError(exception2, EnumAspNetLifeCycleStage.OnInitStage);
			}
		}

		// Token: 0x06000180 RID: 384 RVA: 0x0000AABC File Offset: 0x00009ABC
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		protected override void LoadViewState(object viewState)
		{
			if (viewState != null)
			{
				this.StateTable = (Hashtable)((Hashtable)viewState).Clone();
				if (this.StateTable.ContainsKey(CrystalReportViewerBase.VS_REPORT_SOURCE_ID))
				{
					this.ReportSourceID = (string)this.StateTable[CrystalReportViewerBase.VS_REPORT_SOURCE_ID];
				}
			}
			if (this.Page != null && this.Page.IsPostBack)
			{
				try
				{
					this.AutoDataBindIfNeeded();
				}
				catch (Exception exception)
				{
					this.HandleError(exception, EnumAspNetLifeCycleStage.LoadViewStateStage);
				}
				catch
				{
					CrystalReportsException exception2 = new CrystalReportsException("Non-CLS Exception");
					this.HandleError(exception2, EnumAspNetLifeCycleStage.LoadViewStateStage);
				}
			}
			if (this.StateTable != null)
			{
				base.LoadViewState(this.StateTable["BASE"]);
				if (this.StateTable.Contains(CrystalReportViewerBase.VS_IS_RPTSRC_CHANGED))
				{
					this.InternalIsReportSourceChangedByNavigation = (bool)this.StateTable[CrystalReportViewerBase.VS_IS_RPTSRC_CHANGED];
				}
				this.ReportAgent.LoadViewState(this.StateTable["ReportViewState"], this.InternalIsReportSourceChangedByNavigation);
				if (this.StateTable.Contains(CrystalReportViewerBase.VS_CLIENT_TARGET))
				{
					this.ClientTarget = (string)this.StateTable[CrystalReportViewerBase.VS_CLIENT_TARGET];
				}
				if (this.StateTable.Contains(CrystalReportViewerBase.VS_IS_RPTSRC_CHANGED))
				{
					this.HyperlinkTarget = (string)this.StateTable[CrystalReportViewerBase.VS_HYPERLINK_TARGET];
				}
				if (this.StateTable.ContainsKey(CrystalReportViewerBase.VS_CSS_FILENAME))
				{
					this.CssFilename = (string)this.StateTable[CrystalReportViewerBase.VS_CSS_FILENAME];
				}
			}
		}

		// Token: 0x06000181 RID: 385 RVA: 0x0000ACA4 File Offset: 0x00009CA4
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		protected override void OnLoad(EventArgs e)
		{
			try
			{
				if (this.Page != null && !this.Page.IsPostBack)
				{
					this.AutoDataBindIfNeeded();
				}
				base.OnLoad(e);
			}
			catch (Exception exception)
			{
				this.HandleError(exception, EnumAspNetLifeCycleStage.OnLoadStage);
			}
			catch
			{
				CrystalReportsException exception2 = new CrystalReportsException("Non-CLS Exception");
				this.HandleError(exception2, EnumAspNetLifeCycleStage.OnLoadStage);
			}
		}

		// Token: 0x06000182 RID: 386 RVA: 0x0000AD28 File Offset: 0x00009D28
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		protected override void OnPreRender(EventArgs e)
		{
			this.AutoDataBindIfNeeded();
		}

		// Token: 0x06000183 RID: 387 RVA: 0x0000AD34 File Offset: 0x00009D34
		public override void DataBind()
		{
			base.DataBind();
			if (!string.IsNullOrEmpty(this.ReportSourceID))
			{
				Control control = ViewerGlobal.FindControlInNamingContainers(this, this.ReportSourceID);
				if (control is CrystalReportSource)
				{
					this.ReportSource = (CrystalReportSource)control;
				}
				else
				{
					string @string;
					if (control == null)
					{
						@string = ViewerSys.GetString("ID_ControlWithReportSourceIDDoesntExist");
						throw new HttpException(string.Format(@string, new object[]
						{
							this.ID,
							this.ReportSourceID
						}));
					}
					@string = ViewerSys.GetString("ID_ControlWithReportSourceIDIsntReportSource");
					throw new HttpException(string.Format(@string, new object[]
					{
						this.ID,
						this.ReportSourceID
					}));
				}
			}
		}

		// Token: 0x06000184 RID: 388 RVA: 0x0000AE00 File Offset: 0x00009E00
		protected void AutoDataBindIfNeeded()
		{
			if (this.AutoDataBind)
			{
				try
				{
					if (this.ReportSource == null)
					{
						this.DataBind();
					}
				}
				catch (Exception exception)
				{
					this.HandleError(exception, EnumAspNetLifeCycleStage.OnLoadStage);
				}
				catch
				{
					CrystalReportsException exception2 = new CrystalReportsException("Non-CLS Exception");
					this.HandleError(exception2, EnumAspNetLifeCycleStage.OnLoadStage);
				}
			}
		}

		// Token: 0x06000185 RID: 389 RVA: 0x0000AE7C File Offset: 0x00009E7C
		public virtual void ResetReportPartNavigation()
		{
			this.InternalIsReportSourceChangedByNavigation = false;
		}

		// Token: 0x06000186 RID: 390 RVA: 0x0000AE88 File Offset: 0x00009E88
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		protected override object SaveViewState()
		{
			if (this.StateTable == null)
			{
				this.StateTable = new Hashtable();
			}
			this.StateTable["BASE"] = base.SaveViewState();
			if (!string.IsNullOrEmpty(this.ReportSourceID))
			{
				this.StateTable[CrystalReportViewerBase.VS_REPORT_SOURCE_ID] = this.ReportSourceID;
			}
			this.StateTable["ReportViewState"] = this.ReportAgent.SaveViewState();
			if (this.ClientTarget != "Auto" || this.StateTable.Contains(CrystalReportViewerBase.VS_CLIENT_TARGET))
			{
				this.StateTable[CrystalReportViewerBase.VS_CLIENT_TARGET] = this.ClientTarget;
			}
			if (this.InternalIsReportSourceChangedByNavigation)
			{
				this.StateTable[CrystalReportViewerBase.VS_IS_RPTSRC_CHANGED] = this.InternalIsReportSourceChangedByNavigation;
			}
			if (this.HyperlinkTarget != "_self" || this.StateTable.Contains(CrystalReportViewerBase.VS_HYPERLINK_TARGET))
			{
				this.StateTable[CrystalReportViewerBase.VS_HYPERLINK_TARGET] = this.HyperlinkTarget;
			}
			if (this.CssFilename != "/CrystalReportWebFormViewer4/css/default.css" || this.StateTable.Contains(CrystalReportViewerBase.VS_CSS_FILENAME))
			{
				this.StateTable[CrystalReportViewerBase.VS_CSS_FILENAME] = this.CssFilename;
			}
			return this.StateTable;
		}

		// Token: 0x06000187 RID: 391 RVA: 0x0000B007 File Offset: 0x0000A007
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void LoadViewStateInternal(object viewState)
		{
			this.LoadViewState(viewState);
		}

		// Token: 0x06000188 RID: 392 RVA: 0x0000B014 File Offset: 0x0000A014
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		public object SaveViewStateInternal()
		{
			return this.SaveViewState();
		}

		// Token: 0x06000189 RID: 393 RVA: 0x0000B02C File Offset: 0x0000A02C
		public virtual void RaisePostBackEvent(string eventArgument)
		{
			if (eventArgument != null)
			{
				Hashtable argumentTable = ViewerGlobal.ParseArgument(this.Context, eventArgument);
				this.HandleCrystalEvent(argumentTable);
			}
		}

		// Token: 0x0600018A RID: 394 RVA: 0x0000B05C File Offset: 0x0000A05C
		protected virtual bool HandleCrystalEvent(Hashtable argumentTable)
		{
			if (argumentTable.ContainsKey("crprompt"))
			{
			}
			bool result;
			if (argumentTable.ContainsKey("navbookmark"))
			{
				this.OnNavigateToReportPartInternal(argumentTable);
				result = true;
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x0600018B RID: 395 RVA: 0x0000B0A4 File Offset: 0x0000A0A4
		protected virtual void CheckUpLevel()
		{
			if (ClientTargetValues.AreEqual(this.ClientTarget, "Downlevel"))
			{
				this.ReportAgent.IsUpLevel = false;
			}
			else
			{
				if (ClientTargetValues.AreEqual(this.ClientTarget, "Auto"))
				{
					if (this.Page != null && ClientTargetValues.AreEqual(this.Page.ClientTarget, "Downlevel"))
					{
						this.ReportAgent.IsUpLevel = false;
						return;
					}
				}
				if (this.Context == null || this.Context.Request == null)
				{
					this.ReportAgent.IsUpLevel = true;
				}
				else
				{
					HttpBrowserCapabilities browser = this.Context.Request.Browser;
					if ((browser.Browser == "IE" && browser.MajorVersion >= 4) || ViewerGlobal.IsSafari)
					{
						this.ReportAgent.IsUpLevel = true;
					}
					else if (ViewerGlobal.IsNetscape6Up)
					{
						this.ReportAgent.IsUpLevel = true;
					}
					else
					{
						this.ReportAgent.IsUpLevel = false;
					}
				}
			}
		}

		// Token: 0x0600018C RID: 396 RVA: 0x0000B1D8 File Offset: 0x0000A1D8
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public virtual void InitProperties()
		{
			this.m_bIsInitialized = true;
			if (this.ViewState[CrystalReportViewerBase.VS_REPORT_SOURCE] != null)
			{
				this.ReportSource = this.ViewState[CrystalReportViewerBase.VS_REPORT_SOURCE];
			}
			if (this.ViewState[CrystalReportViewerBase.VS_DATABASE_LOGONS] != null)
			{
				this.LogOnInfo = (TableLogOnInfos)this.ViewState[CrystalReportViewerBase.VS_DATABASE_LOGONS];
			}
			if (this.ViewState[CrystalReportViewerBase.VS_SELECTION_FORMULA] != null)
			{
				this.SelectionFormula = (string)this.ViewState[CrystalReportViewerBase.VS_SELECTION_FORMULA];
			}
			if (this.ViewState[CrystalReportViewerBase.VS_VIEWTIME_SELECTION_FORMULA] != null)
			{
				this.ViewTimeSelectionFormula = (string)this.ViewState[CrystalReportViewerBase.VS_VIEWTIME_SELECTION_FORMULA];
			}
			if (this.ViewState[CrystalReportViewerBase.VS_PARAMETERS] != null)
			{
				this.ParameterFieldInfo = (ParameterFields)this.ViewState[CrystalReportViewerBase.VS_PARAMETERS];
			}
			if (this.ViewState[CrystalReportViewerBase.VS_REPORT_SOURCE_ID] != null)
			{
				this.ReportSourceID = (string)this.ViewState[CrystalReportViewerBase.VS_REPORT_SOURCE_ID];
			}
			this.TabIndex = base.TabIndex;
			this.CheckUpLevel();
		}

		// Token: 0x0600018D RID: 397 RVA: 0x0000B330 File Offset: 0x0000A330
		protected void FireViewChange()
		{
			EventHandler eventHandler = (EventHandler)base.Events[CrystalReportViewerBase.EventClientTargetChange];
			if (eventHandler != null)
			{
				eventHandler(this, new EventArgs());
			}
		}

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x0600018E RID: 398 RVA: 0x0000B369 File Offset: 0x0000A369
		// (remove) Token: 0x0600018F RID: 399 RVA: 0x0000B385 File Offset: 0x0000A385
		[ViewerSysDescription("ID_OnBeforeRenderDescr")]
		[ViewerSysCategory("ID_Category_Render")]
		public event BeforeRenderEventHandler BeforeRender
		{
			add
			{
				this.EnsureChildControls();
				this.ReportAgent.RendererEventAgent.BeforeRender += value;
			}
			remove
			{
				this.EnsureChildControls();
				this.ReportAgent.RendererEventAgent.BeforeRender -= value;
			}
		}

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x06000190 RID: 400 RVA: 0x0000B3A1 File Offset: 0x0000A3A1
		// (remove) Token: 0x06000191 RID: 401 RVA: 0x0000B3BD File Offset: 0x0000A3BD
		[ViewerSysCategory("ID_Category_Render")]
		[ViewerSysDescription("ID_OnAfterRenderDescr")]
		public event AfterRenderEventHandler AfterRender
		{
			add
			{
				this.EnsureChildControls();
				this.ReportAgent.RendererEventAgent.AfterRender += value;
			}
			remove
			{
				this.EnsureChildControls();
				this.ReportAgent.RendererEventAgent.AfterRender -= value;
			}
		}

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x06000192 RID: 402 RVA: 0x0000B3D9 File Offset: 0x0000A3D9
		// (remove) Token: 0x06000193 RID: 403 RVA: 0x0000B3F5 File Offset: 0x0000A3F5
		[ViewerSysDescription("ID_OnRenderScriptDescr")]
		[ViewerSysCategory("ID_Category_Render")]
		public event OnRenderScriptEventHandler OnRenderScript
		{
			add
			{
				this.EnsureChildControls();
				this.ReportAgent.RendererEventAgent.OnRenderScript += value;
			}
			remove
			{
				this.EnsureChildControls();
				this.ReportAgent.RendererEventAgent.OnRenderScript -= value;
			}
		}

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x06000194 RID: 404 RVA: 0x0000B411 File Offset: 0x0000A411
		// (remove) Token: 0x06000195 RID: 405 RVA: 0x0000B42D File Offset: 0x0000A42D
		[ViewerSysCategory("ID_Category_Render")]
		[ViewerSysDescription("ID_OnRenderStyleDescr")]
		public event OnRenderStyleEventHandler OnRenderStyle
		{
			add
			{
				this.EnsureChildControls();
				this.ReportAgent.RendererEventAgent.OnRenderStyle += value;
			}
			remove
			{
				this.EnsureChildControls();
				this.ReportAgent.RendererEventAgent.OnRenderStyle -= value;
			}
		}

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x06000196 RID: 406 RVA: 0x0000B449 File Offset: 0x0000A449
		// (remove) Token: 0x06000197 RID: 407 RVA: 0x0000B465 File Offset: 0x0000A465
		[ViewerSysCategory("ID_Category_Render")]
		[ViewerSysDescription("ID_OnBeforeRenderContentDescr")]
		public event BeforeRenderContentEventHandler BeforeRenderContent
		{
			add
			{
				this.EnsureChildControls();
				this.ReportAgent.RendererEventAgent.BeforeRenderContent += value;
			}
			remove
			{
				this.EnsureChildControls();
				this.ReportAgent.RendererEventAgent.BeforeRenderContent -= value;
			}
		}

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x06000198 RID: 408 RVA: 0x0000B481 File Offset: 0x0000A481
		// (remove) Token: 0x06000199 RID: 409 RVA: 0x0000B49D File Offset: 0x0000A49D
		[ViewerSysCategory("ID_Category_Render")]
		[ViewerSysDescription("ID_OnAfterRenderContentDescr")]
		public event AfterRenderContentEventHandler AfterRenderContent
		{
			add
			{
				this.EnsureChildControls();
				this.ReportAgent.RendererEventAgent.AfterRenderContent += value;
			}
			remove
			{
				this.EnsureChildControls();
				this.ReportAgent.RendererEventAgent.AfterRenderContent -= value;
			}
		}

		// Token: 0x14000009 RID: 9
		// (add) Token: 0x0600019A RID: 410 RVA: 0x0000B4B9 File Offset: 0x0000A4B9
		// (remove) Token: 0x0600019B RID: 411 RVA: 0x0000B4D5 File Offset: 0x0000A4D5
		[ViewerSysDescription("ID_OnBeforeRenderObjectDescr")]
		[ViewerSysCategory("ID_Category_Render")]
		public event BeforeRenderObjectEventHandler BeforeRenderObject
		{
			add
			{
				this.EnsureChildControls();
				this.ReportAgent.RendererEventAgent.BeforeRenderObject += value;
			}
			remove
			{
				this.EnsureChildControls();
				this.ReportAgent.RendererEventAgent.BeforeRenderObject -= value;
			}
		}

		// Token: 0x1400000A RID: 10
		// (add) Token: 0x0600019C RID: 412 RVA: 0x0000B4F1 File Offset: 0x0000A4F1
		// (remove) Token: 0x0600019D RID: 413 RVA: 0x0000B50D File Offset: 0x0000A50D
		[ViewerSysDescription("ID_OnAfterRenderObjectDescr")]
		[ViewerSysCategory("ID_Category_Render")]
		public event AfterRenderObjectEventHandler AfterRenderObject
		{
			add
			{
				this.EnsureChildControls();
				this.ReportAgent.RendererEventAgent.AfterRenderObject += value;
			}
			remove
			{
				this.EnsureChildControls();
				this.ReportAgent.RendererEventAgent.AfterRenderObject -= value;
			}
		}

		// Token: 0x1400000B RID: 11
		// (add) Token: 0x0600019E RID: 414 RVA: 0x0000B529 File Offset: 0x0000A529
		// (remove) Token: 0x0600019F RID: 415 RVA: 0x0000B53E File Offset: 0x0000A53E
		[Category("Action")]
		[ViewerSysDescription("ID_OnReportPartBookmarkNavigationDescr")]
		public event ReportPartBookmarkNavigationEventHandler ReportPartBookmarkNavigation
		{
			add
			{
				base.Events.AddHandler(CrystalReportViewerBase.EventReportPartBookmarkNavigation, value);
			}
			remove
			{
				base.Events.RemoveHandler(CrystalReportViewerBase.EventReportPartBookmarkNavigation, value);
			}
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x0000B554 File Offset: 0x0000A554
		internal void FireReportPartBookmarkNavigationEvent(ReportPartBookmarkNavigationEventArgs e)
		{
			ReportPartBookmarkNavigationEventHandler reportPartBookmarkNavigationEventHandler = (ReportPartBookmarkNavigationEventHandler)base.Events[CrystalReportViewerBase.EventReportPartBookmarkNavigation];
			if (reportPartBookmarkNavigationEventHandler != null)
			{
				reportPartBookmarkNavigationEventHandler(this, e);
			}
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x0000B58C File Offset: 0x0000A58C
		protected virtual void OnNavigateToReportPartInternal(Hashtable argumentTable)
		{
			string sDataContext = (string)argumentTable["navbookmark"];
			string sUri = (string)argumentTable["uri"];
			string sObjectName = (string)argumentTable["name"];
			this.NavigateToInternal(sUri, sDataContext, sObjectName);
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x0000B5D7 File Offset: 0x0000A5D7
		public void NavigateTo(string sDataContext, string sObjectName)
		{
			this.NavigateToInternal(null, sDataContext, sObjectName);
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x0000B5E4 File Offset: 0x0000A5E4
		protected virtual void NavigateToInternal(string sUri, string sDataContext, string sObjectName)
		{
			this.AutoDataBindIfNeeded();
			IReportSource reportSource = null;
			RequestContext requestContext = null;
			string reportBookmarkUri = null;
			try
			{
				if (sUri != null && sUri.Length > 0)
				{
					if (this.ReportSource is RemoteReportSource)
					{
						throw new NotSupportedException(ViewerSys.GetString("ID_RepPartNavThroughWebServNotSupported"));
					}
					requestContext = this.ReportAgent.RequestContext;
					reportBookmarkUri = this.ReportAgent.ReportBookmarkUri;
					reportSource = this.ReportAgent.NavigateToOtherReportSavingOldReportSource(sUri);
					this.InternalIsReportSourceChangedByNavigation = true;
				}
				bool flag = false;
				this.NavigateToInternal(sUri, sDataContext, sObjectName, ref flag);
				if (flag && this.InternalIsReportSourceChangedByNavigation)
				{
					this.InternalIsReportSourceChangedByNavigation = false;
					this.ReportAgent.ReportSource = reportSource;
					reportSource = null;
					this.ReportAgent.RequestContext = requestContext;
					this.ReportAgent.ReportBookmarkUri = reportBookmarkUri;
				}
			}
			finally
			{
				if (reportSource != null)
				{
					reportSource.Dispose();
				}
			}
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x0000B6EC File Offset: 0x0000A6EC
		protected virtual void NavigateToInternal(string sUri, string sDataContext, string sObjectName, ref bool bRollbackRptSrc)
		{
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060001A5 RID: 421 RVA: 0x0000B6F0 File Offset: 0x0000A6F0
		// (set) Token: 0x060001A6 RID: 422 RVA: 0x0000B708 File Offset: 0x0000A708
		[Category("Data")]
		[ViewerSysDescription("ID_AutoDataBindDescr")]
		[DefaultValue(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		public bool AutoDataBind
		{
			get
			{
				return this.m_bAutoDataBind;
			}
			set
			{
				this.m_bAutoDataBind = value;
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060001A7 RID: 423 RVA: 0x0000B714 File Offset: 0x0000A714
		// (set) Token: 0x060001A8 RID: 424 RVA: 0x0000B72C File Offset: 0x0000A72C
		[Category("Behavior")]
		[DefaultValue(true)]
		[ViewerSysDescription("ID_EnableDatabaseLogonPromptDescr")]
		public bool EnableDatabaseLogonPrompt
		{
			get
			{
				return this.m_bEnableDatabaseLogonPrompt;
			}
			set
			{
				this.m_bEnableDatabaseLogonPrompt = value;
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060001A9 RID: 425 RVA: 0x0000B738 File Offset: 0x0000A738
		// (set) Token: 0x060001AA RID: 426 RVA: 0x0000B750 File Offset: 0x0000A750
		[ViewerSysDescription("ID_EnableParameterPromptDescr")]
		[Category("Behavior")]
		[DefaultValue(true)]
		public bool EnableParameterPrompt
		{
			get
			{
				return this.m_bEnableParameterPrompt;
			}
			set
			{
				this.m_bEnableParameterPrompt = value;
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060001AB RID: 427 RVA: 0x0000B75C File Offset: 0x0000A75C
		// (set) Token: 0x060001AC RID: 428 RVA: 0x0000B780 File Offset: 0x0000A780
		[Category("Behavior")]
		[DefaultValue(false)]
		[ViewerSysDescription("ID_ReuseParameterValuesOnRefreshDescr")]
		public virtual bool ReuseParameterValuesOnRefresh
		{
			get
			{
				this.EnsureChildControls();
				return this.ReportAgent.ReuseParameterValuesOnRefresh;
			}
			set
			{
				this.EnsureChildControls();
				this.ReportAgent.ReuseParameterValuesOnRefresh = value;
			}
		}

		// Token: 0x060001AD RID: 429 RVA: 0x0000B798 File Offset: 0x0000A798
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		protected override void OnUnload(EventArgs e)
		{
			try
			{
				base.OnUnload(e);
			}
			finally
			{
				SharedUtils.ResetThreadStaticMembers();
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x060001AE RID: 430 RVA: 0x0000B7CC File Offset: 0x0000A7CC
		// (set) Token: 0x060001AF RID: 431 RVA: 0x0000B7E4 File Offset: 0x0000A7E4
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		[DesignOnly(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool DesignTime
		{
			get
			{
				return base.DesignMode;
			}
			set
			{
				this.m_DesignTime = value;
			}
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x0000B7F0 File Offset: 0x0000A7F0
		private void DatabaseLogonPrompt_LogOnSubmit(object sender, EventArgs e)
		{
			TableLogOnInfos logOnInfos = this.DatabaseLogOnList.LogOnInfos;
			if (logOnInfos != null)
			{
				this.ReportAgent.SetDatabaseLogonInfosAfterPrompting(logOnInfos);
				this.DatabaseLogOnList.LogOnInfos = null;
			}
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x0000B830 File Offset: 0x0000A830
		private void ParameterPrompt_ParameterSubmit(object sender, EventArgs e)
		{
			ParameterFields parameterFieldInfo = this.ParameterList.ParameterFieldInfo;
			if (parameterFieldInfo != null)
			{
				if (this.ReportAgent.IsParameterFieldInfoModified)
				{
					this.ReportAgent.ParameterFieldInfo.Merge(parameterFieldInfo);
				}
				else
				{
					this.ReportAgent.ParameterFieldInfo = parameterFieldInfo;
				}
				this.ParameterList.ParameterFieldInfo = null;
			}
		}

		// Token: 0x1400000C RID: 12
		// (add) Token: 0x060001B2 RID: 434 RVA: 0x0000B898 File Offset: 0x0000A898
		// (remove) Token: 0x060001B3 RID: 435 RVA: 0x0000B8AD File Offset: 0x0000A8AD
		[ViewerSysDescription("ID_OnEventErrorDescr")]
		[Category("Action")]
		public event ErrorEventHandler Error
		{
			add
			{
				base.Events.AddHandler(CrystalReportViewerBase.EventError, value);
			}
			remove
			{
				base.Events.RemoveHandler(CrystalReportViewerBase.EventError, value);
			}
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x0000B8C4 File Offset: 0x0000A8C4
		internal void FireErrorEvent(ErrorEventArgs e)
		{
			ErrorEventHandler errorEventHandler = (ErrorEventHandler)base.Events[CrystalReportViewerBase.EventError];
			if (errorEventHandler != null)
			{
				errorEventHandler(this, e);
			}
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x0000B8FC File Offset: 0x0000A8FC
		protected bool HandleError(Exception exception, EnumAspNetLifeCycleStage stage)
		{
			ErrorEventArgs errorEventArgs = new ErrorEventArgs(exception, stage);
			this.FireErrorEvent(errorEventArgs);
			if (!errorEventArgs.Handled && SharedUtils.StringIsEmpty(this.m_ErrorMessage))
			{
				this.m_ErrorMessage = errorEventArgs.ErrorMessage;
			}
			return errorEventArgs.Handled;
		}

		// Token: 0x04000101 RID: 257
		private static readonly string VS_IS_RPTSRC_CHANGED = "irsc";

		// Token: 0x04000102 RID: 258
		private static readonly string VS_REPORT_SOURCE = "rs";

		// Token: 0x04000103 RID: 259
		private static readonly string VS_SELECTION_FORMULA = "sf";

		// Token: 0x04000104 RID: 260
		private static readonly string VS_VIEWTIME_SELECTION_FORMULA = "vtsf";

		// Token: 0x04000105 RID: 261
		private static readonly string VS_PARAMETERS = "pm";

		// Token: 0x04000106 RID: 262
		private static readonly string VS_DATABASE_LOGONS = "dbl";

		// Token: 0x04000107 RID: 263
		private static readonly string VS_CLIENT_TARGET = "ct";

		// Token: 0x04000108 RID: 264
		private static readonly string VS_HYPERLINK_TARGET = "ht";

		// Token: 0x04000109 RID: 265
		private static readonly string VS_CSS_FILENAME = "css";

		// Token: 0x0400010A RID: 266
		private static readonly string VS_REPORT_SOURCE_ID = "rsID";

		// Token: 0x0400010B RID: 267
		private static readonly object EventReportSourceChange = new object();

		// Token: 0x0400010C RID: 268
		private static readonly object EventClientTargetChange = new object();

		// Token: 0x0400010D RID: 269
		protected static readonly object EventReportPartBookmarkNavigation = new object();

		// Token: 0x0400010E RID: 270
		protected static readonly object EventBeforeRender = new object();

		// Token: 0x0400010F RID: 271
		protected static readonly object EventAfterRender = new object();

		// Token: 0x04000110 RID: 272
		protected static readonly object EventOnRenderScript = new object();

		// Token: 0x04000111 RID: 273
		protected static readonly object EventOnRenderStyle = new object();

		// Token: 0x04000112 RID: 274
		protected static readonly object EventBeforeRenderContent = new object();

		// Token: 0x04000113 RID: 275
		protected static readonly object EventAfterRenderContent = new object();

		// Token: 0x04000114 RID: 276
		protected static readonly object EventBeforeRenderObject = new object();

		// Token: 0x04000115 RID: 277
		protected static readonly object EventAfterRenderObject = new object();

		// Token: 0x04000116 RID: 278
		protected static readonly object EventError = new object();

		// Token: 0x04000117 RID: 279
		protected string m_ErrorMessage = string.Empty;

		// Token: 0x04000118 RID: 280
		private string m_ClientTarget = "Auto";

		// Token: 0x04000119 RID: 281
		protected bool m_bIsReportSourceChangedByNavigation = false;

		// Token: 0x0400011A RID: 282
		protected bool m_bPromptDatabaseLogon = false;

		// Token: 0x0400011B RID: 283
		protected bool m_bPromptParameter = false;

		// Token: 0x0400011C RID: 284
		private bool m_bEnableDatabaseLogonPrompt = true;

		// Token: 0x0400011D RID: 285
		private bool m_bEnableParameterPrompt = true;

		// Token: 0x0400011E RID: 286
		private bool m_bAutoDataBind = false;

		// Token: 0x0400011F RID: 287
		protected string m_css = string.Empty;

		// Token: 0x04000120 RID: 288
		private DatabaseLogOnList m_ReportDatabaseLogonPrompt = null;

		// Token: 0x04000121 RID: 289
		private ParameterList m_ReportParameterPrompt = null;

		// Token: 0x04000122 RID: 290
		private string m_SelectionFormula = "";

		// Token: 0x04000123 RID: 291
		private string m_ViewTimeSelectionFormula = "";

		// Token: 0x04000124 RID: 292
		private string m_ReportSourceID = string.Empty;

		// Token: 0x04000125 RID: 293
		private bool m_bIsInitialized = false;

		// Token: 0x04000126 RID: 294
		private Hashtable m_viewState = null;

		// Token: 0x04000127 RID: 295
		private bool m_DesignTime = false;
	}
}
