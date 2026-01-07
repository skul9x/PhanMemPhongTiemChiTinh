using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.Design;
using System.Web.UI.WebControls;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.Shared;
using CrystalDecisions.Web.Design;

namespace CrystalDecisions.Web
{
	// Token: 0x0200001B RID: 27
	[ToolboxItem(typeof(WebControlToolboxItem))]
	[ToolboxBitmap(typeof(CrystalReportViewer))]
	[DesignerCategory("Form")]
	[ToolboxData("<{0}:CrystalReportViewer runat=\"server\" AutoDataBind=\"true\"></{0}:CrystalReportViewer>")]
	[Designer("CrystalDecisions.Web.Design.ReportViewerDesigner, CrystalDecisions.CrystalReports.Design, Version=10.5.3700.0, Culture=neutral, PublicKeyToken=692fbea5521e1304")]
	public class CrystalReportViewer : CrystalReportViewerBase
	{
		// Token: 0x1700007E RID: 126
		// (get) Token: 0x060001B7 RID: 439 RVA: 0x0000BA3C File Offset: 0x0000AA3C
		// (set) Token: 0x060001B8 RID: 440 RVA: 0x0000BA54 File Offset: 0x0000AA54
		[TypeConverter(typeof(BorderStyleBehaviorConverter))]
		public override BorderStyle BorderStyle
		{
			[AspNetHostingPermission(SecurityAction.Demand, Level = AspNetHostingPermissionLevel.Minimal)]
			get
			{
				return base.BorderStyle;
			}
			[AspNetHostingPermission(SecurityAction.Demand, Level = AspNetHostingPermissionLevel.Minimal)]
			set
			{
				base.BorderStyle = value;
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060001B9 RID: 441 RVA: 0x0000BA60 File Offset: 0x0000AA60
		// (set) Token: 0x060001BA RID: 442 RVA: 0x0000BA78 File Offset: 0x0000AA78
		[Category("Appearance")]
		[DefaultValue(6.0)]
		[ViewerSysDescription("ID_PageToTreeRatioDescr")]
		[TypeConverter(typeof(PageToTreeRatioBehaviorConverter))]
		public double PageToTreeRatio
		{
			get
			{
				return this.m_nPageToTreeRatio;
			}
			set
			{
				if (value <= 0.0)
				{
					throw new ArgumentOutOfRangeException(ViewerSys.GetString("ID_InvalidPageToTreeRatioErr"));
				}
				int num = (int)(value * 100.0);
				this.m_nPageToTreeRatio = (double)num / 100.0;
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060001BB RID: 443 RVA: 0x0000BAC8 File Offset: 0x0000AAC8
		// (set) Token: 0x060001BC RID: 444 RVA: 0x0000BAEC File Offset: 0x0000AAEC
		[Category("Appearance")]
		[ViewerSysDescription("ID_ZoomFactorDescr")]
		[DefaultValue(100)]
		public int PageZoomFactor
		{
			get
			{
				this.EnsureChildControls();
				return this.m_PageViewer.ZoomFactor;
			}
			set
			{
				if (value < 10 || value > 400)
				{
					throw new ArgumentOutOfRangeException(ViewerSys.GetString("ID_InvalidPageZoomFactorErr"));
				}
				this.EnsureChildControls();
				this.m_PageViewer.ZoomFactor = value;
				this.m_Toolbar.UpdateZoomListSelection(this.m_PageViewer.ZoomFactor);
				if (this.m_ReportAgent != null)
				{
					this.m_ReportAgent.ResetCachedPage();
					this.m_ReportAgent.ResetCachedTotaller();
				}
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060001BD RID: 445 RVA: 0x0000BB74 File Offset: 0x0000AB74
		// (set) Token: 0x060001BE RID: 446 RVA: 0x0000BB98 File Offset: 0x0000AB98
		[DefaultValue(true)]
		[ViewerSysDescription("ID_DisplayGroupTreeDescr")]
		[Category("Appearance")]
		[TypeConverter(typeof(ShowGroupTreeBehaviorConverter))]
		[RefreshProperties(RefreshProperties.All)]
		public bool DisplayGroupTree
		{
			get
			{
				this.EnsureChildControls();
				return this.m_Toolbar.ShowGroupTree;
			}
			set
			{
				this.EnsureChildControls();
				this.m_Toolbar.ShowGroupTree = value;
				this.m_GroupTree.Visible = value;
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x060001BF RID: 447 RVA: 0x0000BBBC File Offset: 0x0000ABBC
		// (set) Token: 0x060001C0 RID: 448 RVA: 0x0000BBE0 File Offset: 0x0000ABE0
		[ViewerSysDescription("ID_GroupTreeFormatDescr")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[ViewerSysCategory("ID_Category_GroupTree")]
		[DefaultValue("")]
		public GroupTreeStyle GroupTreeStyle
		{
			get
			{
				this.EnsureChildControls();
				return this.m_GroupTree.CustomStyle;
			}
			set
			{
				this.EnsureChildControls();
				this.m_GroupTree.CustomStyle = value;
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x060001C1 RID: 449 RVA: 0x0000BBF8 File Offset: 0x0000ABF8
		// (set) Token: 0x060001C2 RID: 450 RVA: 0x0000BC1C File Offset: 0x0000AC1C
		[ViewerSysCategory("ID_Category_GroupTree")]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[ViewerSysDescription("ID_TREE_IMAGE_FOLDER_URL")]
		[UrlProperty]
		[NotifyParentProperty(true)]
		public string GroupTreeImagesFolderUrl
		{
			get
			{
				this.EnsureChildControls();
				return this.m_GroupTree.ImagesFolderUrl;
			}
			set
			{
				this.EnsureChildControls();
				this.m_GroupTree.ImagesFolderUrl = value;
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060001C3 RID: 451 RVA: 0x0000BC34 File Offset: 0x0000AC34
		// (set) Token: 0x060001C4 RID: 452 RVA: 0x0000BC58 File Offset: 0x0000AC58
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[ViewerSysCategory("ID_Category_Toolbar")]
		[DefaultValue("")]
		[ViewerSysDescription("ID_ToolbarStyleDescr")]
		public ToolbarStyle ToolbarStyle
		{
			get
			{
				this.EnsureChildControls();
				return this.m_Toolbar.CustomStyle;
			}
			set
			{
				this.EnsureChildControls();
				this.m_Toolbar.CustomStyle = value;
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060001C5 RID: 453 RVA: 0x0000BC70 File Offset: 0x0000AC70
		// (set) Token: 0x060001C6 RID: 454 RVA: 0x0000BC94 File Offset: 0x0000AC94
		[RefreshProperties(RefreshProperties.All)]
		[Category("Appearance")]
		[ViewerSysDescription("ID_DisplayPageDescr")]
		[DefaultValue(true)]
		public bool DisplayPage
		{
			get
			{
				this.EnsureChildControls();
				return this.m_PageViewer.Visible;
			}
			set
			{
				this.EnsureChildControls();
				this.m_PageViewer.Visible = value;
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060001C7 RID: 455 RVA: 0x0000BCAC File Offset: 0x0000ACAC
		// (set) Token: 0x060001C8 RID: 456 RVA: 0x0000BCD0 File Offset: 0x0000ACD0
		[DefaultValue(true)]
		[TypeConverter(typeof(BestFitPageBehaviorConverter))]
		[ViewerSysDescription("ID_BestFitPageDescr")]
		[Category("Appearance")]
		public bool BestFitPage
		{
			get
			{
				this.EnsureChildControls();
				return this.m_PageViewer.BestFitPage;
			}
			set
			{
				this.EnsureChildControls();
				this.m_PageViewer.BestFitPage = value;
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060001C9 RID: 457 RVA: 0x0000BCE8 File Offset: 0x0000ACE8
		// (set) Token: 0x060001CA RID: 458 RVA: 0x0000BD0C File Offset: 0x0000AD0C
		[Category("Behavior")]
		[DefaultValue(true)]
		[ViewerSysDescription("ID_EnableDrillDownDescr")]
		public bool EnableDrillDown
		{
			get
			{
				this.EnsureChildControls();
				return this.m_ReportAgent.EnableDrillDown;
			}
			set
			{
				this.EnsureChildControls();
				this.m_ReportAgent.EnableDrillDown = value;
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060001CB RID: 459 RVA: 0x0000BD24 File Offset: 0x0000AD24
		// (set) Token: 0x060001CC RID: 460 RVA: 0x0000BD48 File Offset: 0x0000AD48
		[DefaultValue("_self")]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string DrilldownTarget
		{
			get
			{
				this.EnsureChildControls();
				return this.m_ReportAgent.DrilldownTarget;
			}
			set
			{
				this.EnsureChildControls();
				this.m_ReportAgent.DrilldownTarget = value;
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x060001CD RID: 461 RVA: 0x0000BD60 File Offset: 0x0000AD60
		// (set) Token: 0x060001CE RID: 462 RVA: 0x0000BD84 File Offset: 0x0000AD84
		[ViewerSysDescription("ID_DisplayToolbarDescr")]
		[DefaultValue(true)]
		[TypeConverter(typeof(ShowToolbarBehaviorConverter))]
		[RefreshProperties(RefreshProperties.All)]
		[Category("Appearance")]
		public bool DisplayToolbar
		{
			get
			{
				this.EnsureChildControls();
				return this.m_Toolbar.Visible;
			}
			set
			{
				this.EnsureChildControls();
				this.m_Toolbar.Visible = value;
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x060001CF RID: 463 RVA: 0x0000BD9C File Offset: 0x0000AD9C
		// (set) Token: 0x060001D0 RID: 464 RVA: 0x0000BDC0 File Offset: 0x0000ADC0
		[Category("Appearance")]
		[DefaultValue(true)]
		[TypeConverter(typeof(SeparatePagesBehaviorConverter))]
		[RefreshProperties(RefreshProperties.All)]
		[ViewerSysDescription("ID_SeparatePagesDescr")]
		public bool SeparatePages
		{
			get
			{
				this.EnsureChildControls();
				return this.m_PageViewer.SeparatePages;
			}
			set
			{
				this.EnsureChildControls();
				this.m_PageViewer.SeparatePages = value;
				this.m_Toolbar.SeparatePages = value;
				EventHandler eventHandler = (EventHandler)base.Events[CrystalReportViewer.EventSeparatePagesChange];
				if (eventHandler != null)
				{
					eventHandler(this, new EventArgs());
				}
				if (this.m_ReportAgent != null)
				{
					this.m_ReportAgent.ResetCachedPage();
					this.m_ReportAgent.ResetCachedTotaller();
				}
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x060001D1 RID: 465 RVA: 0x0000BE44 File Offset: 0x0000AE44
		// (set) Token: 0x060001D2 RID: 466 RVA: 0x0000BE68 File Offset: 0x0000AE68
		[Category("Behavior")]
		[DefaultValue(false)]
		[ViewerSysDescription("ID_ShowAllPageIds")]
		public bool ShowAllPageIds
		{
			get
			{
				this.EnsureChildControls();
				return this.m_PageViewer.ShowAllPageIds;
			}
			set
			{
				this.EnsureChildControls();
				this.m_PageViewer.ShowAllPageIds = value;
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x060001D3 RID: 467 RVA: 0x0000BE80 File Offset: 0x0000AE80
		// (set) Token: 0x060001D4 RID: 468 RVA: 0x0000BEA4 File Offset: 0x0000AEA4
		[ViewerSysDescription("ID_HasPageNavigationButtonsDescr")]
		[DefaultValue(true)]
		[ViewerSysCategory("ID_Category_Toolbar")]
		[TypeConverter(typeof(ShowToolbarPageRelatedButtonBehaviorConverter))]
		public bool HasPageNavigationButtons
		{
			get
			{
				this.EnsureChildControls();
				return this.m_Toolbar.HasPageNavigationButtons;
			}
			set
			{
				this.EnsureChildControls();
				this.m_Toolbar.HasPageNavigationButtons = value;
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x060001D5 RID: 469 RVA: 0x0000BEBC File Offset: 0x0000AEBC
		// (set) Token: 0x060001D6 RID: 470 RVA: 0x0000BEE0 File Offset: 0x0000AEE0
		[DefaultValue(true)]
		[TypeConverter(typeof(ShowToolbarPageRelatedButtonBehaviorConverter))]
		[ViewerSysDescription("ID_HasGotoPageButtonDescr")]
		[ViewerSysCategory("ID_Category_Toolbar")]
		public bool HasGotoPageButton
		{
			get
			{
				this.EnsureChildControls();
				return this.m_Toolbar.HasGotoPageButton;
			}
			set
			{
				this.EnsureChildControls();
				this.m_Toolbar.HasGotoPageButton = value;
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x060001D7 RID: 471 RVA: 0x0000BEF8 File Offset: 0x0000AEF8
		// (set) Token: 0x060001D8 RID: 472 RVA: 0x0000BF1C File Offset: 0x0000AF1C
		[DefaultValue(true)]
		[ViewerSysCategory("ID_Category_Toolbar")]
		[ViewerSysDescription("ID_HasSearchButtonDescr")]
		[TypeConverter(typeof(ShowToolbarPageRelatedButtonBehaviorConverter))]
		public bool HasSearchButton
		{
			get
			{
				this.EnsureChildControls();
				return this.m_Toolbar.HasSearchButton;
			}
			set
			{
				this.EnsureChildControls();
				this.m_Toolbar.HasSearchButton = value;
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x060001D9 RID: 473 RVA: 0x0000BF34 File Offset: 0x0000AF34
		// (set) Token: 0x060001DA RID: 474 RVA: 0x0000BF58 File Offset: 0x0000AF58
		[DefaultValue(true)]
		[ViewerSysCategory("ID_Category_Toolbar")]
		[ViewerSysDescription("ID_HasZoomButtonDescr")]
		[TypeConverter(typeof(ShowToolbarButtonBehaviorConverter))]
		public bool HasZoomFactorList
		{
			get
			{
				this.EnsureChildControls();
				return this.m_Toolbar.HasZoomList;
			}
			set
			{
				this.EnsureChildControls();
				this.m_Toolbar.HasZoomList = value;
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x060001DB RID: 475 RVA: 0x0000BF70 File Offset: 0x0000AF70
		// (set) Token: 0x060001DC RID: 476 RVA: 0x0000BF94 File Offset: 0x0000AF94
		[ViewerSysCategory("ID_Category_Toolbar")]
		[ViewerSysDescription("ID_HasLevelUpButtonDescr")]
		[DefaultValue(true)]
		[TypeConverter(typeof(ShowToolbarButtonBehaviorConverter))]
		public bool HasDrillUpButton
		{
			get
			{
				this.EnsureChildControls();
				return this.m_Toolbar.HasDrillUpButton;
			}
			set
			{
				this.EnsureChildControls();
				this.m_Toolbar.HasDrillUpButton = value;
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x060001DD RID: 477 RVA: 0x0000BFAC File Offset: 0x0000AFAC
		// (set) Token: 0x060001DE RID: 478 RVA: 0x0000BFD0 File Offset: 0x0000AFD0
		[TypeConverter(typeof(ShowToolbarButtonBehaviorConverter))]
		[DefaultValue(true)]
		[ViewerSysCategory("ID_Category_Toolbar")]
		[ViewerSysDescription("ID_HasToggleGroupTreeButtonDescr")]
		public bool HasToggleGroupTreeButton
		{
			get
			{
				this.EnsureChildControls();
				return this.m_Toolbar.HasToggleGroupTreeButton;
			}
			set
			{
				this.EnsureChildControls();
				this.m_Toolbar.HasToggleGroupTreeButton = value;
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x060001DF RID: 479 RVA: 0x0000BFE8 File Offset: 0x0000AFE8
		// (set) Token: 0x060001E0 RID: 480 RVA: 0x0000C00C File Offset: 0x0000B00C
		[TypeConverter(typeof(ShowToolbarButtonBehaviorConverter))]
		[ViewerSysDescription("ID_HasExportButtonDescr")]
		[DefaultValue(true)]
		[ViewerSysCategory("ID_Category_Toolbar")]
		public bool HasExportButton
		{
			get
			{
				this.EnsureChildControls();
				return this.m_Toolbar.HasExportButton;
			}
			set
			{
				this.EnsureChildControls();
				this.m_Toolbar.HasExportButton = value;
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x060001E1 RID: 481 RVA: 0x0000C024 File Offset: 0x0000B024
		// (set) Token: 0x060001E2 RID: 482 RVA: 0x0000C048 File Offset: 0x0000B048
		[ViewerSysCategory("ID_Category_Toolbar")]
		[ViewerSysDescription("ID_HasPrintButtonDescr")]
		[DefaultValue(true)]
		[TypeConverter(typeof(ShowToolbarButtonBehaviorConverter))]
		public bool HasPrintButton
		{
			get
			{
				this.EnsureChildControls();
				return this.m_Toolbar.HasPrintButton;
			}
			set
			{
				this.EnsureChildControls();
				this.m_Toolbar.HasPrintButton = value;
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x060001E3 RID: 483 RVA: 0x0000C060 File Offset: 0x0000B060
		// (set) Token: 0x060001E4 RID: 484 RVA: 0x0000C084 File Offset: 0x0000B084
		[DefaultValue(true)]
		[TypeConverter(typeof(ShowToolbarButtonBehaviorConverter))]
		[ViewerSysDescription("ID_HasCrystalLogoDescr")]
		[ViewerSysCategory("ID_Category_Toolbar")]
		public bool HasCrystalLogo
		{
			get
			{
				this.EnsureChildControls();
				return this.m_Toolbar.HasCrystalLogo;
			}
			set
			{
				this.EnsureChildControls();
				this.m_Toolbar.HasCrystalLogo = value;
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x060001E5 RID: 485 RVA: 0x0000C09C File Offset: 0x0000B09C
		// (set) Token: 0x060001E6 RID: 486 RVA: 0x0000C0C0 File Offset: 0x0000B0C0
		[ViewerSysDescription("ID_HasRefreshButtonDescr")]
		[ViewerSysCategory("ID_Category_Toolbar")]
		[DefaultValue(false)]
		[TypeConverter(typeof(ShowToolbarButtonBehaviorConverter))]
		public bool HasRefreshButton
		{
			get
			{
				this.EnsureChildControls();
				return this.m_Toolbar.HasRefreshButton;
			}
			set
			{
				this.EnsureChildControls();
				this.m_Toolbar.HasRefreshButton = value;
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x060001E7 RID: 487 RVA: 0x0000C0D8 File Offset: 0x0000B0D8
		// (set) Token: 0x060001E8 RID: 488 RVA: 0x0000C0FC File Offset: 0x0000B0FC
		[TypeConverter(typeof(ShowToolbarButtonBehaviorConverter))]
		[ViewerSysCategory("ID_Category_Toolbar")]
		[ViewerSysDescription("ID_HasViewListDescr")]
		[DefaultValue(true)]
		public bool HasViewList
		{
			get
			{
				this.EnsureChildControls();
				return this.m_Toolbar.HasViewList;
			}
			set
			{
				this.EnsureChildControls();
				this.m_Toolbar.HasViewList = value;
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x060001E9 RID: 489 RVA: 0x0000C114 File Offset: 0x0000B114
		// (set) Token: 0x060001EA RID: 490 RVA: 0x0000C138 File Offset: 0x0000B138
		[ViewerSysDescription("ID_TOOLBAR_IMAGE_FOLDER_URL")]
		[NotifyParentProperty(true)]
		[ViewerSysCategory("ID_Category_Toolbar")]
		[DefaultValue(null)]
		[UrlProperty]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		public string ToolbarImagesFolderUrl
		{
			get
			{
				this.EnsureChildControls();
				return this.m_Toolbar.ImagesFolderUrl;
			}
			set
			{
				this.EnsureChildControls();
				this.m_Toolbar.ImagesFolderUrl = value;
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x060001EB RID: 491 RVA: 0x0000C150 File Offset: 0x0000B150
		// (set) Token: 0x060001EC RID: 492 RVA: 0x0000C168 File Offset: 0x0000B168
		public override short TabIndex
		{
			[AspNetHostingPermission(SecurityAction.Demand, Level = AspNetHostingPermissionLevel.Minimal)]
			get
			{
				return base.TabIndex;
			}
			[AspNetHostingPermission(SecurityAction.Demand, Level = AspNetHostingPermissionLevel.Minimal)]
			set
			{
				base.TabIndex = value;
				this.EnsureChildControls();
				this.m_GroupTree.TabIndex = value;
				this.m_PageViewer.TabIndex = value;
				this.m_Toolbar.TabIndex = value;
				base.ParameterList.TabIndex = value;
			}
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x060001ED RID: 493 RVA: 0x0000C1BC File Offset: 0x0000B1BC
		// (set) Token: 0x060001EE RID: 494 RVA: 0x0000C1D4 File Offset: 0x0000B1D4
		public override string ClientTarget
		{
			get
			{
				return base.ClientTarget;
			}
			set
			{
				base.ClientTarget = value;
				if (this.m_ReportAgent != null)
				{
					this.m_ReportAgent.ResetCachedPage();
					this.m_ReportAgent.ResetCachedTotaller();
				}
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x060001EF RID: 495 RVA: 0x0000C214 File Offset: 0x0000B214
		// (set) Token: 0x060001F0 RID: 496 RVA: 0x0000C22C File Offset: 0x0000B22C
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		[DesignOnly(true)]
		public new bool DesignTime
		{
			get
			{
				return base.DesignTime;
			}
			set
			{
				base.DesignTime = value;
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x060001F1 RID: 497 RVA: 0x0000C238 File Offset: 0x0000B238
		// (set) Token: 0x060001F2 RID: 498 RVA: 0x0000C250 File Offset: 0x0000B250
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[DesignOnly(true)]
		[Browsable(false)]
		public string DesignTimeWebFormPhysicalPath
		{
			get
			{
				return this.m_sDesignTimeWebFormPhysicalPath;
			}
			set
			{
				this.m_sDesignTimeWebFormPhysicalPath = value;
				if (this.m_ReportAgent != null && this.DesignTime)
				{
					this.m_ReportAgent.WebFormPhysicalPath = this.DesignTimeWebFormPhysicalPath;
				}
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x060001F3 RID: 499 RVA: 0x0000C294 File Offset: 0x0000B294
		// (set) Token: 0x060001F4 RID: 500 RVA: 0x0000C2AC File Offset: 0x0000B2AC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		internal CrystalReportGroupTree GroupTree
		{
			get
			{
				return this.m_GroupTree;
			}
			set
			{
				this.m_GroupTree = value;
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x060001F5 RID: 501 RVA: 0x0000C2B8 File Offset: 0x0000B2B8
		// (set) Token: 0x060001F6 RID: 502 RVA: 0x0000C2D0 File Offset: 0x0000B2D0
		public override bool InternalIsReportSourceChangedByNavigation
		{
			get
			{
				return base.InternalIsReportSourceChangedByNavigation;
			}
			set
			{
				base.InternalIsReportSourceChangedByNavigation = value;
				this.m_Toolbar.EnableRefreshButton = !value;
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x060001F7 RID: 503 RVA: 0x0000C2EC File Offset: 0x0000B2EC
		// (set) Token: 0x060001F8 RID: 504 RVA: 0x0000C304 File Offset: 0x0000B304
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		internal CrystalReportPageViewer PageViewer
		{
			get
			{
				return this.m_PageViewer;
			}
			set
			{
				this.m_PageViewer = value;
			}
		}

		// Token: 0x1400000D RID: 13
		// (add) Token: 0x060001F9 RID: 505 RVA: 0x0000C30E File Offset: 0x0000B30E
		// (remove) Token: 0x060001FA RID: 506 RVA: 0x0000C323 File Offset: 0x0000B323
		[Category("Action")]
		[ViewerSysDescription("ID_OnNavigateDescr")]
		public event NavigateEventHandler Navigate
		{
			add
			{
				base.Events.AddHandler(CrystalReportViewer.EventNavigate, value);
			}
			remove
			{
				base.Events.RemoveHandler(CrystalReportViewer.EventNavigate, value);
			}
		}

		// Token: 0x1400000E RID: 14
		// (add) Token: 0x060001FB RID: 507 RVA: 0x0000C338 File Offset: 0x0000B338
		// (remove) Token: 0x060001FC RID: 508 RVA: 0x0000C34D File Offset: 0x0000B34D
		[ViewerSysDescription("ID_OnSearchDescr")]
		[Category("Action")]
		public event SearchEventHandler Search
		{
			add
			{
				base.Events.AddHandler(CrystalReportViewer.EventSearch, value);
			}
			remove
			{
				base.Events.RemoveHandler(CrystalReportViewer.EventSearch, value);
			}
		}

		// Token: 0x1400000F RID: 15
		// (add) Token: 0x060001FD RID: 509 RVA: 0x0000C362 File Offset: 0x0000B362
		// (remove) Token: 0x060001FE RID: 510 RVA: 0x0000C377 File Offset: 0x0000B377
		[Category("Action")]
		[ViewerSysDescription("ID_OnZoomDescr")]
		public event ZoomEventHandler ViewZoom
		{
			add
			{
				base.Events.AddHandler(CrystalReportViewer.EventZoom, value);
			}
			remove
			{
				base.Events.RemoveHandler(CrystalReportViewer.EventZoom, value);
			}
		}

		// Token: 0x14000010 RID: 16
		// (add) Token: 0x060001FF RID: 511 RVA: 0x0000C38C File Offset: 0x0000B38C
		// (remove) Token: 0x06000200 RID: 512 RVA: 0x0000C3A1 File Offset: 0x0000B3A1
		[ViewerSysDescription("ID_OnDrillDescr")]
		[Category("Action")]
		public event DrillEventHandler Drill
		{
			add
			{
				base.Events.AddHandler(CrystalReportViewer.EventDrill, value);
			}
			remove
			{
				base.Events.RemoveHandler(CrystalReportViewer.EventDrill, value);
			}
		}

		// Token: 0x14000011 RID: 17
		// (add) Token: 0x06000201 RID: 513 RVA: 0x0000C3B6 File Offset: 0x0000B3B6
		// (remove) Token: 0x06000202 RID: 514 RVA: 0x0000C3CB File Offset: 0x0000B3CB
		[ViewerSysDescription("ID_OnSubreportDrillDownDescr")]
		[Category("Action")]
		public event DrillSubreportEventHandler DrillDownSubreport
		{
			add
			{
				base.Events.AddHandler(CrystalReportViewer.EventDrillDownSubreport, value);
			}
			remove
			{
				base.Events.RemoveHandler(CrystalReportViewer.EventDrillDownSubreport, value);
			}
		}

		// Token: 0x14000012 RID: 18
		// (add) Token: 0x06000203 RID: 515 RVA: 0x0000C3E0 File Offset: 0x0000B3E0
		// (remove) Token: 0x06000204 RID: 516 RVA: 0x0000C3F5 File Offset: 0x0000B3F5
		[Category("Action")]
		[ViewerSysDescription("ID_OnRefreshDescr")]
		public event RefreshEventHandler ReportRefresh
		{
			add
			{
				base.Events.AddHandler(CrystalReportViewer.EventRefresh, value);
			}
			remove
			{
				base.Events.RemoveHandler(CrystalReportViewer.EventRefresh, value);
			}
		}

		// Token: 0x14000013 RID: 19
		// (add) Token: 0x06000205 RID: 517 RVA: 0x0000C40A File Offset: 0x0000B40A
		// (remove) Token: 0x06000206 RID: 518 RVA: 0x0000C41F File Offset: 0x0000B41F
		[Browsable(false)]
		internal event EventHandler SeparatePagesChange
		{
			add
			{
				base.Events.AddHandler(CrystalReportViewer.EventSeparatePagesChange, value);
			}
			remove
			{
				base.Events.RemoveHandler(CrystalReportViewer.EventSeparatePagesChange, value);
			}
		}

		// Token: 0x14000014 RID: 20
		// (add) Token: 0x06000207 RID: 519 RVA: 0x0000C434 File Offset: 0x0000B434
		// (remove) Token: 0x06000208 RID: 520 RVA: 0x0000C449 File Offset: 0x0000B449
		[Browsable(false)]
		internal event EventHandler WidthInternalChange
		{
			add
			{
				base.Events.AddHandler(CrystalReportViewer.EventWidthInternalChange, value);
			}
			remove
			{
				base.Events.RemoveHandler(CrystalReportViewer.EventWidthInternalChange, value);
			}
		}

		// Token: 0x14000015 RID: 21
		// (add) Token: 0x06000209 RID: 521 RVA: 0x0000C45E File Offset: 0x0000B45E
		// (remove) Token: 0x0600020A RID: 522 RVA: 0x0000C473 File Offset: 0x0000B473
		[Browsable(false)]
		internal event EventHandler HeightInternalChange
		{
			add
			{
				base.Events.AddHandler(CrystalReportViewer.EventHeightInternalChange, value);
			}
			remove
			{
				base.Events.RemoveHandler(CrystalReportViewer.EventHeightInternalChange, value);
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x0600020D RID: 525 RVA: 0x0000C5CC File Offset: 0x0000B5CC
		// (set) Token: 0x0600020E RID: 526 RVA: 0x0000C5E4 File Offset: 0x0000B5E4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		public override ReportAgentBase ReportAgent
		{
			get
			{
				return this.m_ReportAgent;
			}
			set
			{
				if (value is ReportAgent)
				{
					this.m_ReportAgent = (ReportAgent)value;
					return;
				}
				throw new CrystalReportsException("Programming Error");
			}
		}

		// Token: 0x170000A0 RID: 160
		// (set) Token: 0x0600020F RID: 527 RVA: 0x0000C61C File Offset: 0x0000B61C
		public override object ReportSource
		{
			set
			{
				if (this.ReportSource != null)
				{
					this.m_Toolbar.ClearViewList();
				}
				base.ReportSource = value;
			}
		}

		// Token: 0x06000210 RID: 528 RVA: 0x0000C650 File Offset: 0x0000B650
		protected void OutputTrace(Exception e)
		{
			if (e == null)
			{
			}
		}

		// Token: 0x06000211 RID: 529 RVA: 0x0000C66C File Offset: 0x0000B66C
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		protected override void OnInit(EventArgs e)
		{
			try
			{
				base.OnInit(e);
				this.EnsureChildControls();
				this.ConnectEventRelay();
			}
			catch (Exception ex)
			{
				this.OutputTrace(ex);
				base.HandleError(ex, EnumAspNetLifeCycleStage.OnInitStage);
			}
			catch
			{
				CrystalReportsException ex2 = new CrystalReportsException("Non-CLS Exception");
				this.OutputTrace(ex2);
				base.HandleError(ex2, EnumAspNetLifeCycleStage.OnInitStage);
			}
		}

		// Token: 0x06000212 RID: 530 RVA: 0x0000C6E8 File Offset: 0x0000B6E8
		public override void InitProperties()
		{
			if (this.DesignTime)
			{
				if (this.m_ReportAgent != null)
				{
					this.m_ReportAgent = new DesignTimeReportAgent(this.m_ReportAgent);
				}
				else
				{
					this.m_ReportAgent = new DesignTimeReportAgent();
				}
				this.m_ReportAgent.WebFormPhysicalPath = this.DesignTimeWebFormPhysicalPath;
			}
			if (this.m_PageViewer != null)
			{
				this.m_PageViewer.ReportAgent = this.m_ReportAgent;
			}
			if (this.m_GroupTree != null)
			{
				this.m_GroupTree.ReportAgent = this.m_ReportAgent;
			}
			if (this.m_Toolbar != null)
			{
				this.m_Toolbar.ReportAgent = this.m_ReportAgent;
			}
			if (this.m_GroupTree != null)
			{
				this.m_GroupTree.DesignTime = this.DesignTime;
			}
			if (this.m_Toolbar != null)
			{
				this.m_Toolbar.DesignTime = this.DesignTime;
			}
			base.InitProperties();
		}

		// Token: 0x06000213 RID: 531 RVA: 0x0000C7E4 File Offset: 0x0000B7E4
		[AspNetHostingPermission(SecurityAction.Demand, Level = AspNetHostingPermissionLevel.Minimal)]
		protected override void LoadViewState(object viewState)
		{
			try
			{
				base.LoadViewState(viewState);
				if (base.StateTable != null)
				{
					if (base.StateTable.ContainsKey("Width"))
					{
						this.Width = new Unit((double)base.StateTable["Width"]);
					}
					if (base.StateTable.ContainsKey("Height"))
					{
						this.Height = new Unit((double)base.StateTable["Height"]);
					}
					if (base.StateTable.ContainsKey(CrystalReportViewer.VS_PAGE_TO_TREE_RATIO))
					{
						this.PageToTreeRatio = (double)base.StateTable[CrystalReportViewer.VS_PAGE_TO_TREE_RATIO];
					}
					if (base.StateTable.ContainsKey(CrystalReportViewer.VS_ENABLE_DRILL_DOWN))
					{
						this.EnableDrillDown = (bool)base.StateTable[CrystalReportViewer.VS_ENABLE_DRILL_DOWN];
					}
					if (base.StateTable.ContainsKey(CrystalReportViewer.VS_DRILL_DOWN_TARGET))
					{
						this.DrilldownTarget = (string)base.StateTable[CrystalReportViewer.VS_DRILL_DOWN_TARGET];
					}
					if (base.StateTable.ContainsKey(CrystalReportViewer.VS_PRINT_MODE))
					{
						this.m_PrintMode = (PrintMode)base.StateTable[CrystalReportViewer.VS_PRINT_MODE];
					}
				}
			}
			catch (Exception ex)
			{
				this.OutputTrace(ex);
				base.HandleError(ex, EnumAspNetLifeCycleStage.LoadViewStateStage);
			}
			catch
			{
				CrystalReportsException ex2 = new CrystalReportsException("Non-CLS Exception");
				this.OutputTrace(ex2);
				base.HandleError(ex2, EnumAspNetLifeCycleStage.LoadViewStateStage);
			}
		}

		// Token: 0x06000214 RID: 532 RVA: 0x0000C9B8 File Offset: 0x0000B9B8
		[AspNetHostingPermission(SecurityAction.Demand, Level = AspNetHostingPermissionLevel.Minimal)]
		protected override void CreateChildControls()
		{
			try
			{
				base.CreateChildControls();
				if (this.m_ReportAgent == null)
				{
					if (this.DesignTime)
					{
						this.m_ReportAgent = new DesignTimeReportAgent();
					}
					else
					{
						this.m_ReportAgent = new ReportAgent();
					}
				}
				if (this.m_GroupTree == null)
				{
					this.m_GroupTree = new CrystalReportGroupTree(this.m_ReportAgent);
				}
				if (this.m_PageViewer == null)
				{
					this.m_PageViewer = new CrystalReportPageViewer(this.m_ReportAgent);
				}
				if (this.m_Toolbar == null)
				{
					this.m_Toolbar = new ViewerToolbar(this.m_ReportAgent);
				}
				this.Controls.Add(this.m_Toolbar);
				this.Controls.Add(this.m_GroupTree);
				this.Controls.Add(this.m_PageViewer);
			}
			catch (Exception ex)
			{
				this.OutputTrace(ex);
				base.HandleError(ex, EnumAspNetLifeCycleStage.OnInitStage);
			}
			catch
			{
				CrystalReportsException ex2 = new CrystalReportsException("Non-CLS Exception");
				this.OutputTrace(ex2);
				base.HandleError(ex2, EnumAspNetLifeCycleStage.OnInitStage);
			}
		}

		// Token: 0x06000215 RID: 533 RVA: 0x0000CAF4 File Offset: 0x0000BAF4
		private void CheckForReportSourceParameterChange()
		{
			if (!string.IsNullOrEmpty(this.ReportSourceID) && this.ReportAgent.CrystalReportSource != null)
			{
				this.ReportAgent.CrystalReportSource.EnsureParameters(true);
				if (this.ReportAgent.CrystalReportSource.IsParameterChanged)
				{
					if (this.ReportAgent.ParameterFieldInfo != null)
					{
						this.ReportAgent.ParameterFieldInfo.Merge(this.ReportAgent.CrystalReportSource.BoundParameterFields);
					}
					else
					{
						this.ReportAgent.ParameterFieldInfo = this.ReportAgent.CrystalReportSource.BoundParameterFields;
					}
					TableLogOnInfos logOnInfo = this.ReportAgent.IsLogOnInfoModified ? this.ReportAgent.LogOnInfo : null;
					ParameterFields parameterFieldInfo = this.ReportAgent.IsParameterFieldInfoModified ? this.ReportAgent.ParameterFieldInfo : null;
					string selectionFormula = this.ReportAgent.IsSelectionFormulaModified ? this.ReportAgent.SelectionFormula : null;
					string viewTimeSelectionFormula = this.ReportAgent.ViewTimeSelectionFormula;
					object dataSource = this.ReportAgent.DataSource;
					this.DataBind();
					this.ReportAgent.LogOnInfo = logOnInfo;
					this.ReportAgent.ParameterFieldInfo = parameterFieldInfo;
					this.ReportAgent.SelectionFormula = selectionFormula;
					this.ReportAgent.ViewTimeSelectionFormula = viewTimeSelectionFormula;
					this.ReportAgent.DataSource = dataSource;
					this.m_ReportAgent.ResetLastPageNumber();
					this.m_Toolbar.ClearViewList();
				}
			}
		}

		// Token: 0x06000216 RID: 534 RVA: 0x0000CC7C File Offset: 0x0000BC7C
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		protected override void OnPreRender(EventArgs e)
		{
			bool flag = false;
			try
			{
				base.OnPreRender(e);
				this.CheckForReportSourceParameterChange();
				if (this.m_ReportAgent.ReportSource != null)
				{
					try
					{
						if (this.DisplayPage)
						{
							this.m_ReportAgent.GetPage(this.SeparatePages);
						}
						if (this.DisplayGroupTree)
						{
							this.m_GroupTree.Visible = this.DisplayGroupTree;
							this.m_ReportAgent.GetTotaller(this.m_GroupTree.DisplayGroupPath);
						}
					}
					catch (InvalidArgumentException ex)
					{
						if (ex.ErrorID != EngineExceptionErrorID.IndexOutOfBound)
						{
							throw;
						}
						(this.ReportAgent.RequestContext as PageRequestContext).ViewContext = null;
						base.HandleError(ex, EnumAspNetLifeCycleStage.OnPreRenderStage);
						if (this.DisplayPage)
						{
							this.m_ReportAgent.GetPage(this.SeparatePages);
						}
						if (this.DisplayGroupTree)
						{
							this.m_GroupTree.Visible = this.DisplayGroupTree;
							this.m_ReportAgent.GetTotaller(this.m_GroupTree.DisplayGroupPath);
						}
					}
				}
				this.m_Toolbar.AddCurrentViewToViewList();
				base.DatabaseLogOnList.EnableViewState = false;
				base.ParameterList.EnableViewState = false;
				this.ScrollToCrystalHighLighted();
				flag = true;
			}
			catch (LogOnException exception)
			{
				if (!base.HandleError(exception, EnumAspNetLifeCycleStage.OnPreRenderStage))
				{
					if (base.EnableDatabaseLogonPrompt)
					{
						this.m_bPromptDatabaseLogon = true;
						base.DatabaseLogOnList.Visible = true;
						base.DatabaseLogOnList.LogOnInfos = this.ReportAgent.GetDatabaseLogonInfosForPrompting();
					}
				}
			}
			catch (ParameterFieldException exception2)
			{
				if (!base.HandleError(exception2, EnumAspNetLifeCycleStage.OnPreRenderStage))
				{
					if (base.EnableParameterPrompt)
					{
						this.m_bPromptParameter = true;
						base.ParameterList.Visible = true;
						base.ParameterList.ParameterFieldInfo = this.ReportAgent.GetParameterFieldsForPrompting();
					}
				}
			}
			catch (Exception ex2)
			{
				this.OutputTrace(ex2);
				base.HandleError(ex2, EnumAspNetLifeCycleStage.OnPreRenderStage);
			}
			catch
			{
				CrystalReportsException ex3 = new CrystalReportsException("Non-CLS Exception");
				this.OutputTrace(ex3);
				base.HandleError(ex3, EnumAspNetLifeCycleStage.OnPreRenderStage);
			}
			finally
			{
				this.m_Toolbar.Enabled = flag;
				this.m_DoNotRenderPage = !flag;
			}
		}

		// Token: 0x06000217 RID: 535 RVA: 0x0000CF94 File Offset: 0x0000BF94
		private void ScrollToCrystalHighLighted()
		{
			if (this.m_ReportAgent.IsUpLevel && this.DisplayPage)
			{
				CrystalReportClientScriptManager.RegisterClientScriptBlock(this, "SCROLLTOHIGHLIGHTED_FUN", this.ScrollToHighLightedFunction, true);
				CrystalReportClientScriptManager.RegisterStartupScript(this, "SCROLLTOHIGHLIGHTED_CALL", SharedUtils.GetScriptRunAtStartUp("ScrollToCrystalHighLighted", ViewerGlobal.InUpdatePanel(this)), true);
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000218 RID: 536 RVA: 0x0000CFF4 File Offset: 0x0000BFF4
		private string ScrollToHighLightedFunction
		{
			get
			{
				string result;
				if (ViewerGlobal.InUpdatePanel(this))
				{
					result = "function ScrollToCrystalHighLighted() {if(typeof(Sys)!=='undefined') prm.remove_endRequest(ScrollToCrystalHighLighted);\r\n                var highlighted = document.getElementById('CrystalHighLighted');\r\n                if(highlighted != null)\r\n                {\r\n                    var offset = highlighted.offsetTop;\r\n                    var myOffsetParent = highlighted.offsetParent;\r\n                    while( myOffsetParent )\r\n                    {\r\n                        offset += myOffsetParent.offsetTop;\r\n                        myOffsetParent = myOffsetParent.offsetParent;\r\n                    }\r\n                    window.scrollTo( 0, offset);\r\n                }\r\n            }";
				}
				else
				{
					result = "function ScrollToCrystalHighLighted() {\r\n                var highlighted = document.getElementById('CrystalHighLighted');\r\n                if(highlighted != null)\r\n                {\r\n                    var offset = highlighted.offsetTop;\r\n                    var myOffsetParent = highlighted.offsetParent;\r\n                    while( myOffsetParent )\r\n                    {\r\n                        offset += myOffsetParent.offsetTop;\r\n                        myOffsetParent = myOffsetParent.offsetParent;\r\n                    }\r\n                    window.scrollTo( 0, offset);\r\n                }\r\n            }";
				}
				return result;
			}
		}

		// Token: 0x06000219 RID: 537 RVA: 0x0000D024 File Offset: 0x0000C024
		[AspNetHostingPermission(SecurityAction.Demand, Level = AspNetHostingPermissionLevel.Minimal)]
		protected override object SaveViewState()
		{
			try
			{
				base.SaveViewState();
				if (!this.Width.IsEmpty || base.StateTable.Contains("Width"))
				{
					base.StateTable["Width"] = this.Width.Value;
				}
				if (!this.Height.IsEmpty || base.StateTable.Contains("Height"))
				{
					base.StateTable["Height"] = this.Height.Value;
				}
				if (this.PageToTreeRatio != 6.0 || base.StateTable.Contains(CrystalReportViewer.VS_PAGE_TO_TREE_RATIO))
				{
					base.StateTable[CrystalReportViewer.VS_PAGE_TO_TREE_RATIO] = this.PageToTreeRatio;
				}
				if (!this.EnableDrillDown || base.StateTable.Contains(CrystalReportViewer.VS_ENABLE_DRILL_DOWN))
				{
					base.StateTable[CrystalReportViewer.VS_ENABLE_DRILL_DOWN] = this.EnableDrillDown;
				}
				if (this.DrilldownTarget != "_self" || base.StateTable.Contains(CrystalReportViewer.VS_DRILL_DOWN_TARGET))
				{
					base.StateTable[CrystalReportViewer.VS_DRILL_DOWN_TARGET] = this.DrilldownTarget;
				}
				if (this.m_PrintMode != PrintMode.Pdf || base.StateTable.Contains(CrystalReportViewer.VS_PRINT_MODE))
				{
					base.StateTable[CrystalReportViewer.VS_PRINT_MODE] = this.m_PrintMode;
				}
			}
			catch (Exception ex)
			{
				this.OutputTrace(ex);
				base.HandleError(ex, EnumAspNetLifeCycleStage.SaveViewStateStage);
			}
			catch
			{
				CrystalReportsException ex2 = new CrystalReportsException("Non-CLS Exception");
				this.OutputTrace(ex2);
				base.HandleError(ex2, EnumAspNetLifeCycleStage.SaveViewStateStage);
			}
			return base.StateTable;
		}

		// Token: 0x0600021A RID: 538 RVA: 0x0000D264 File Offset: 0x0000C264
		[AspNetHostingPermission(SecurityAction.Demand, Level = AspNetHostingPermissionLevel.Minimal)]
		protected override void Render(HtmlTextWriter output)
		{
			if (this.m_ReportAgent != null)
			{
				HtmlTextWriter htmlTextWriter = output;
				StringWriter stringWriter = null;
				if (ViewerGlobal.IsNetscape6Up || ViewerGlobal.IsSafari)
				{
					stringWriter = new StringWriter();
					htmlTextWriter = new HtmlTextWriter(stringWriter);
				}
				try
				{
					if (this.m_bPromptDatabaseLogon)
					{
						this.UpdateSize();
						this.RenderStartTags(htmlTextWriter);
						this.RenderLink(htmlTextWriter);
						base.DatabaseLogOnList.RenderControl(htmlTextWriter);
						this.RenderEndTags(htmlTextWriter);
					}
					else if (this.m_bPromptParameter)
					{
						this.UpdateSize();
						this.RenderStartTags(htmlTextWriter);
						this.RenderLink(htmlTextWriter);
						base.ParameterList.RenderControl(htmlTextWriter);
						this.RenderEndTags(htmlTextWriter);
					}
					else if (this.m_ExportErrorMessage != null)
					{
						this.RenderStartTags(htmlTextWriter);
						this.RenderLink(htmlTextWriter);
						htmlTextWriter.WriteLine(this.m_ExportErrorMessage);
						this.RenderEndTags(htmlTextWriter);
					}
					else
					{
						this.UpdateSize();
						if (!SharedUtils.StringIsEmpty(this.m_ErrorMessage))
						{
							htmlTextWriter.Write(this.m_ErrorMessage);
						}
						if (this.m_ReportAgent.ReportSource == null)
						{
							this.RenderLink(htmlTextWriter);
							if (this.DesignTime)
							{
								this.AddAttributesToRender(htmlTextWriter);
								htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Div);
								htmlTextWriter.Write(base.GetNoReportSourceHTML());
								htmlTextWriter.RenderEndTag();
							}
						}
						else
						{
							this.RenderStartTags(htmlTextWriter);
							this.RenderLink(htmlTextWriter);
							if (this.DisplayPage)
							{
								if (this.DisplayToolbar && this.DisplayGroupTree)
								{
									htmlTextWriter.Write("<A HREF=\"#tree\" TITLE=\"");
									htmlTextWriter.Write(ViewerSys.GetString("ID_GoToGroupTree"));
									htmlTextWriter.Write("\"></A>");
								}
								if (this.DisplayToolbar || this.DisplayGroupTree)
								{
									htmlTextWriter.Write("<A HREF=\"#page\" TITLE=\"");
									htmlTextWriter.Write(ViewerSys.GetString("ID_GoToPageContent"));
									htmlTextWriter.Write("\"></A>");
								}
							}
							if (this.m_ReportAgent.IsUpLevel && this.DisplayToolbar && this.DisplayPage)
							{
								this.m_Toolbar.AllowContentOverflow = (this.Width.IsEmpty || this.BestFitPage);
								this.m_Toolbar.CssFilename = this.m_css;
								this.m_Toolbar.DesignTime = this.DesignTime;
								this.m_Toolbar.EnableToolTips = base.EnableToolTips;
								this.m_Toolbar.RenderControl(htmlTextWriter);
							}
							if (!this.m_DoNotRenderPage)
							{
								try
								{
									if (this.m_ReportAgent.IsUpLevel && this.DisplayGroupTree)
									{
										this.m_ReportAgent.EnableNavigation = this.SeparatePages;
										this.m_GroupTree.DesignTime = this.DesignTime;
										this.m_GroupTree.RenderControl(htmlTextWriter);
									}
									if (this.DisplayPage)
									{
										this.m_PageViewer.RenderControl(htmlTextWriter);
									}
								}
								catch (Exception ex)
								{
									this.OutputTrace(ex);
									if (!base.HandleError(ex, EnumAspNetLifeCycleStage.RenderStage))
									{
										htmlTextWriter.WriteLine(base.GetErrorDisplayHTML(ex));
									}
								}
								catch
								{
									CrystalReportsException ex2 = new CrystalReportsException("Non-CLR Exception");
									this.OutputTrace(ex2);
									if (!base.HandleError(ex2, EnumAspNetLifeCycleStage.RenderStage))
									{
										htmlTextWriter.WriteLine(base.GetErrorDisplayHTML(ex2));
									}
								}
								this.RenderEndTags(htmlTextWriter);
							}
						}
					}
				}
				catch (Exception ex)
				{
					this.OutputTrace(ex);
					if (!base.HandleError(ex, EnumAspNetLifeCycleStage.RenderStage))
					{
						htmlTextWriter.WriteLine(base.GetErrorDisplayHTML(ex));
					}
				}
				catch
				{
					CrystalReportsException ex2 = new CrystalReportsException("Non-CLS Exception");
					htmlTextWriter.WriteLine(base.GetErrorDisplayHTML(ex2));
					this.OutputTrace(ex2);
					base.HandleError(ex2, EnumAspNetLifeCycleStage.RenderStage);
				}
				finally
				{
					this.m_ErrorMessage = string.Empty;
					if (ViewerGlobal.IsNetscape6Up || ViewerGlobal.IsSafari)
					{
						output.Write(stringWriter.GetStringBuilder().ToString());
					}
				}
			}
		}

		// Token: 0x0600021B RID: 539 RVA: 0x0000D740 File Offset: 0x0000C740
		private void RenderLink(HtmlTextWriter writer)
		{
			writer.Write("\r<LINK rel=\"stylesheet\" type=\"text/css\" href=\"");
			if ((this.m_css == null || this.m_css.Length == 0) && this.Page != null)
			{
				writer.Write(ViewerGlobal.ASPNETClientFolderURL + "/CrystalReportWebFormViewer4/css/default.css");
			}
			else
			{
				writer.Write(this.m_css);
			}
			writer.Write("\">");
		}

		// Token: 0x0600021C RID: 540 RVA: 0x0000D7B4 File Offset: 0x0000C7B4
		protected void RenderStartTags(HtmlTextWriter output)
		{
			this.AddAttributesToRender(output);
			if (this.BorderStyle != BorderStyle.None && this.BorderStyle != BorderStyle.NotSet)
			{
				Color borderColor = this.BorderColor;
				if (!borderColor.IsEmpty)
				{
					output.AddAttribute(HtmlTextWriterAttribute.Bordercolor, ColorTranslator.ToHtml(borderColor));
				}
			}
			output.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0");
			output.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0");
			output.RenderBeginTag(HtmlTextWriterTag.Table);
			if (this.m_ReportAgent.IsUpLevel)
			{
				output.WriteLine("<tr><td>");
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("<div style=\"width: ");
				stringBuilder.Append(this.Width);
				stringBuilder.Append("; ");
				stringBuilder.Append("height: ");
				stringBuilder.Append(this.Height);
				stringBuilder.Append(";position:relative\">");
				output.WriteLine(stringBuilder.ToString());
			}
		}

		// Token: 0x0600021D RID: 541 RVA: 0x0000D8B4 File Offset: 0x0000C8B4
		protected void RenderEndTags(HtmlTextWriter output)
		{
			if (this.m_ReportAgent.IsUpLevel)
			{
				output.WriteLine("</div>");
				output.WriteLine("</td></tr>");
			}
			output.RenderEndTag();
		}

		// Token: 0x0600021E RID: 542 RVA: 0x0000D8F8 File Offset: 0x0000C8F8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public virtual void DesignTimeRender(HtmlTextWriter output)
		{
			if (this.m_ReportAgent.ReportSource != null)
			{
				if (this.DisplayPage)
				{
					this.m_ReportAgent.GetPage(this.SeparatePages);
				}
				if (this.DisplayGroupTree)
				{
					this.m_ReportAgent.GetTotaller(this.m_GroupTree.DisplayGroupPath);
				}
			}
			this.Render(output);
		}

		// Token: 0x0600021F RID: 543 RVA: 0x0000D968 File Offset: 0x0000C968
		[AspNetHostingPermission(SecurityAction.Demand, Level = AspNetHostingPermissionLevel.Minimal)]
		public override void Dispose()
		{
			try
			{
				this.DisconnectEventRelay();
				if (this.m_ReportAgent != null)
				{
					this.m_ReportAgent.Dispose();
				}
				base.Dispose();
			}
			catch (Exception e)
			{
				this.OutputTrace(e);
				throw;
			}
			catch
			{
				CrystalReportsException e2 = new CrystalReportsException("Non-CLS Exception");
				this.OutputTrace(e2);
				throw;
			}
		}

		// Token: 0x06000220 RID: 544 RVA: 0x0000D9E4 File Offset: 0x0000C9E4
		private void UpdateSize()
		{
			if (!this.m_ReportAgent.IsUpLevel)
			{
				this.SetControlWidth(Unit.Empty);
				this.SetControlHeight(Unit.Empty);
			}
			else if (this.m_ReportAgent.ReportSource == null)
			{
				if (this.Width.IsEmpty || this.BestFitPage)
				{
					this.SetControlWidth(new Unit(350));
				}
				if (this.Height.IsEmpty || this.BestFitPage)
				{
					this.SetControlHeight(new Unit(50));
				}
			}
			else
			{
				if (this.Width.IsEmpty || this.BestFitPage)
				{
					if (this.DisplayGroupTree && !this.DisplayPage)
					{
						this.SetControlWidth(new Unit(125.0));
					}
					else if (!this.DisplayGroupTree && this.DisplayPage)
					{
						this.SetControlWidth(new Unit((int)this.m_ReportAgent.ReportContentWidth.Value));
					}
					else if (this.DisplayGroupTree && this.DisplayPage)
					{
						int num = (int)(this.m_ReportAgent.ReportContentWidth.Value * (double)(1f + 1f / (float)this.PageToTreeRatio));
						num = Math.Min(num, 32767);
						this.SetControlWidth(new Unit(num));
					}
				}
				double num2 = 0.0;
				if (this.m_Toolbar.CustomStyle != null && !this.m_Toolbar.CustomStyle.BorderWidth.IsEmpty)
				{
					num2 = this.m_Toolbar.CustomStyle.BorderWidth.Value;
				}
				if (this.Height.IsEmpty || this.BestFitPage)
				{
					if (this.DisplayPage && this.DisplayToolbar)
					{
						this.SetControlHeight(new Unit(Math.Min(32767.0, (double)((int)this.m_ReportAgent.ReportContentHeight.Value) + 26.0 + 2.0 * num2)));
					}
					else
					{
						this.SetControlHeight(new Unit(Math.Min(32767, (int)this.m_ReportAgent.ReportContentHeight.Value)));
					}
				}
				if (this.DisplayGroupTree && !this.DisplayPage)
				{
					this.m_GroupTree.Width = this.Width;
				}
				else if (!this.DisplayGroupTree && this.DisplayPage)
				{
					this.m_PageViewer.Width = this.Width;
					this.m_PageViewer.Left = new Unit(0);
				}
				else if (this.DisplayGroupTree && this.DisplayPage)
				{
					this.m_GroupTree.Width = new Unit((int)(this.Width.Value / (double)(1f + (float)this.PageToTreeRatio)));
					this.m_PageViewer.Width = new Unit(this.Width.Value - this.m_GroupTree.Width.Value);
					if (this.m_GroupTree.CustomStyle != null)
					{
						if (!this.m_GroupTree.CustomStyle.BorderWidth.IsEmpty)
						{
							this.m_PageViewer.Left = new Unit(this.m_GroupTree.Width.Value + this.m_GroupTree.CustomStyle.BorderWidth.Value * 2.0);
						}
						else
						{
							this.m_PageViewer.Left = new Unit(this.m_GroupTree.Width.Value + 8.0);
						}
					}
					else
					{
						this.m_PageViewer.Left = this.m_GroupTree.Width;
					}
				}
				if (this.DisplayToolbar && this.DisplayPage)
				{
					if (!this.DesignTime && HttpContext.Current.Request.Browser.Browser.ToUpper().IndexOf("IE") >= 0)
					{
						if (this.DisplayGroupTree)
						{
							this.m_Toolbar.Width = this.Width;
						}
						else
						{
							this.m_Toolbar.Width = new Unit((int)(this.Width.Value * (double)(1f + 1f / (float)this.PageToTreeRatio)));
						}
					}
					else
					{
						this.m_Toolbar.Width = this.Width;
					}
					this.m_Toolbar.Height = new Unit(26.0);
					double value = this.m_Toolbar.Height.Value + 2.0 * num2 + 8.0;
					this.m_GroupTree.Top = new Unit(value);
				}
				else
				{
					this.m_GroupTree.Top = new Unit(0);
				}
				this.m_PageViewer.Top = this.m_GroupTree.Top;
				this.m_GroupTree.Height = new Unit(this.Height.Value - this.m_GroupTree.Top.Value);
				this.m_PageViewer.Height = this.m_GroupTree.Height;
			}
		}

		// Token: 0x06000221 RID: 545 RVA: 0x0000DFD8 File Offset: 0x0000CFD8
		private void SetControlWidth(Unit width)
		{
			this.Width = width;
			EventHandler eventHandler = (EventHandler)base.Events[CrystalReportViewer.EventWidthInternalChange];
			if (eventHandler != null)
			{
				eventHandler(this, new EventArgs());
			}
		}

		// Token: 0x06000222 RID: 546 RVA: 0x0000E01C File Offset: 0x0000D01C
		private void SetControlHeight(Unit height)
		{
			this.Height = height;
			EventHandler eventHandler = (EventHandler)base.Events[CrystalReportViewer.EventHeightInternalChange];
			if (eventHandler != null)
			{
				eventHandler(this, new EventArgs());
			}
		}

		// Token: 0x06000223 RID: 547 RVA: 0x0000E060 File Offset: 0x0000D060
		public virtual void ShowFirstPage()
		{
			try
			{
				this.m_Toolbar.ShowFirstPage();
			}
			catch (Exception ex)
			{
				this.OutputTrace(ex);
				base.HandleError(ex, EnumAspNetLifeCycleStage.OnInitStage);
			}
			catch
			{
				CrystalReportsException ex2 = new CrystalReportsException("Non-CLS Exception");
				this.OutputTrace(ex2);
				base.HandleError(ex2, EnumAspNetLifeCycleStage.OnInitStage);
			}
		}

		// Token: 0x06000224 RID: 548 RVA: 0x0000E0D4 File Offset: 0x0000D0D4
		public virtual void ShowNextPage()
		{
			try
			{
				this.m_Toolbar.ShowNextPage();
			}
			catch (Exception ex)
			{
				this.OutputTrace(ex);
				base.HandleError(ex, EnumAspNetLifeCycleStage.OnInitStage);
			}
			catch
			{
				CrystalReportsException ex2 = new CrystalReportsException("Non-CLS Exception");
				this.OutputTrace(ex2);
				base.HandleError(ex2, EnumAspNetLifeCycleStage.OnInitStage);
			}
		}

		// Token: 0x06000225 RID: 549 RVA: 0x0000E148 File Offset: 0x0000D148
		public virtual void ShowPreviousPage()
		{
			try
			{
				this.m_Toolbar.ShowPreviousPage();
			}
			catch (Exception ex)
			{
				this.OutputTrace(ex);
				base.HandleError(ex, EnumAspNetLifeCycleStage.OnInitStage);
			}
			catch
			{
				CrystalReportsException ex2 = new CrystalReportsException("Non-CLS Exception");
				this.OutputTrace(ex2);
				base.HandleError(ex2, EnumAspNetLifeCycleStage.OnInitStage);
			}
		}

		// Token: 0x06000226 RID: 550 RVA: 0x0000E1BC File Offset: 0x0000D1BC
		public virtual void ShowLastPage()
		{
			try
			{
				this.m_Toolbar.ShowLastPage();
			}
			catch (Exception ex)
			{
				this.OutputTrace(ex);
				base.HandleError(ex, EnumAspNetLifeCycleStage.OnInitStage);
			}
			catch
			{
				CrystalReportsException ex2 = new CrystalReportsException("Non-CLS Exception");
				this.OutputTrace(ex2);
				base.HandleError(ex2, EnumAspNetLifeCycleStage.OnInitStage);
			}
		}

		// Token: 0x06000227 RID: 551 RVA: 0x0000E230 File Offset: 0x0000D230
		public virtual void ShowNthPage(int PageNumber)
		{
			try
			{
				this.m_Toolbar.ShowNthPage(PageNumber);
			}
			catch (Exception ex)
			{
				this.OutputTrace(ex);
				base.HandleError(ex, EnumAspNetLifeCycleStage.OnInitStage);
			}
			catch
			{
				CrystalReportsException ex2 = new CrystalReportsException("Non-CLS Exception");
				this.OutputTrace(ex2);
				base.HandleError(ex2, EnumAspNetLifeCycleStage.OnInitStage);
			}
		}

		// Token: 0x06000228 RID: 552 RVA: 0x0000E2A4 File Offset: 0x0000D2A4
		[Obsolete("Use SearchAndHighlightText instead.")]
		public virtual bool SearchForText(string strTextToSearch, SearchDirection direction)
		{
			return !this.SearchAndHighlightText(strTextToSearch, direction);
		}

		// Token: 0x06000229 RID: 553 RVA: 0x0000E2C4 File Offset: 0x0000D2C4
		public virtual bool SearchAndHighlightText(string strTextToSearch, SearchDirection direction)
		{
			try
			{
				if (!strTextToSearch.Equals(string.Empty))
				{
					return !this.m_Toolbar.SearchText(strTextToSearch, direction);
				}
			}
			catch (Exception ex)
			{
				this.OutputTrace(ex);
				base.HandleError(ex, EnumAspNetLifeCycleStage.OnInitStage);
			}
			catch
			{
				CrystalReportsException ex2 = new CrystalReportsException("Non-CLS Exception");
				this.OutputTrace(ex2);
				base.HandleError(ex2, EnumAspNetLifeCycleStage.OnInitStage);
			}
			return false;
		}

		// Token: 0x0600022A RID: 554 RVA: 0x0000E354 File Offset: 0x0000D354
		public virtual void Zoom(int zoomFactor)
		{
			try
			{
				this.m_Toolbar.ZoomPage(zoomFactor);
			}
			catch (Exception ex)
			{
				this.OutputTrace(ex);
				base.HandleError(ex, EnumAspNetLifeCycleStage.OnInitStage);
			}
			catch
			{
				CrystalReportsException ex2 = new CrystalReportsException("Non-CLS Exception");
				this.OutputTrace(ex2);
				base.HandleError(ex2, EnumAspNetLifeCycleStage.OnInitStage);
			}
		}

		// Token: 0x0600022B RID: 555 RVA: 0x0000E3C8 File Offset: 0x0000D3C8
		public virtual void PageDrillUp()
		{
			try
			{
				this.m_Toolbar.PageDrillUp();
			}
			catch (Exception ex)
			{
				this.OutputTrace(ex);
				base.HandleError(ex, EnumAspNetLifeCycleStage.OnInitStage);
			}
			catch
			{
				CrystalReportsException ex2 = new CrystalReportsException("Non-CLS Exception");
				this.OutputTrace(ex2);
				base.HandleError(ex2, EnumAspNetLifeCycleStage.OnInitStage);
			}
		}

		// Token: 0x0600022C RID: 556 RVA: 0x0000E43C File Offset: 0x0000D43C
		public virtual void RefreshReport()
		{
			try
			{
				if (this.DesignTime)
				{
					if (this.m_ReportAgent != null)
					{
						this.m_ReportAgent.ResetCachedPage();
						this.m_ReportAgent.ResetCachedTotaller();
					}
				}
				else
				{
					this.m_Toolbar.RefreshReport();
				}
			}
			catch (Exception ex)
			{
				this.OutputTrace(ex);
				base.HandleError(ex, EnumAspNetLifeCycleStage.OnInitStage);
			}
			catch
			{
				CrystalReportsException ex2 = new CrystalReportsException("Non-CLS Exception");
				this.OutputTrace(ex2);
				base.HandleError(ex2, EnumAspNetLifeCycleStage.OnInitStage);
			}
		}

		// Token: 0x0600022D RID: 557 RVA: 0x0000E4E8 File Offset: 0x0000D4E8
		public void DrillDown(TotallerNodeID groupPath)
		{
			try
			{
				this.m_PageViewer.DrillDownInternal(groupPath);
				this.m_GroupTree.DisplayGroupPath = string.Empty;
			}
			catch (Exception ex)
			{
				this.OutputTrace(ex);
				base.HandleError(ex, EnumAspNetLifeCycleStage.OnInitStage);
			}
			catch
			{
				CrystalReportsException ex2 = new CrystalReportsException("Non-CLS Exception");
				this.OutputTrace(ex2);
				base.HandleError(ex2, EnumAspNetLifeCycleStage.OnInitStage);
			}
		}

		// Token: 0x0600022E RID: 558 RVA: 0x0000E56C File Offset: 0x0000D56C
		public virtual void OnDrill(object source, DrillEventArgs e)
		{
			try
			{
				this.m_ReportAgent.PageRequestContext.PageNumber = 1;
				if (this.m_ReportAgent.PageRequestContext.ViewContext == null)
				{
					this.m_ReportAgent.PageRequestContext.ViewContext = new TotallerNodeID();
				}
				this.m_ReportAgent.PageRequestContext.ViewContext.GroupPath = ViewerGlobal.ConvertStringToIntArray(e.NewGroupPath);
				this.m_ReportAgent.PageRequestContext.ViewContext.GroupLevel = e.NewGroupLevel;
				this.m_ReportAgent.PageRequestContext.ViewContext.GroupName = e.NewGroupName;
				this.m_GroupTree.DisplayGroupPath = string.Empty;
				this.m_ReportAgent.ResetLastPageNumber();
			}
			catch (Exception ex)
			{
				this.OutputTrace(ex);
				base.HandleError(ex, EnumAspNetLifeCycleStage.RaisePostBackEventStage);
			}
			catch
			{
				CrystalReportsException ex2 = new CrystalReportsException("Non-CLS Exception");
				this.OutputTrace(ex2);
				base.HandleError(ex2, EnumAspNetLifeCycleStage.RaisePostBackEventStage);
			}
		}

		// Token: 0x0600022F RID: 559 RVA: 0x0000E68C File Offset: 0x0000D68C
		public virtual void OnDrillDownSubreport(object source, DrillSubreportEventArgs e)
		{
			try
			{
				this.m_ReportAgent.PageRequestContext.ViewContext = null;
				this.m_ReportAgent.PageRequestContext.PageNumber = 1;
				if (this.m_ReportAgent.PageRequestContext.SubreportContext == null)
				{
					this.m_ReportAgent.PageRequestContext.SubreportContext = new SubreportContext();
				}
				this.m_ReportAgent.PageRequestContext.SubreportContext.SubreportName = e.NewSubreportName;
				this.m_ReportAgent.PageRequestContext.SubreportContext.Position = e.NewSubreportPosition;
				this.m_ReportAgent.PageRequestContext.SubreportContext.PageNumber = e.NewSubreportPageNumber;
				this.m_ReportAgent.ResetLastPageNumber();
			}
			catch (Exception ex)
			{
				this.OutputTrace(ex);
				base.HandleError(ex, EnumAspNetLifeCycleStage.RaisePostBackEventStage);
			}
			catch
			{
				CrystalReportsException ex2 = new CrystalReportsException("Non-CLS Exception");
				this.OutputTrace(ex2);
				base.HandleError(ex2, EnumAspNetLifeCycleStage.RaisePostBackEventStage);
			}
		}

		// Token: 0x06000230 RID: 560 RVA: 0x0000E7A8 File Offset: 0x0000D7A8
		public virtual void OnNavigate(object source, NavigateEventArgs e)
		{
			this.m_ReportAgent.PageRequestContext.PageNumber = e.NewPageNumber;
		}

		// Token: 0x06000231 RID: 561 RVA: 0x0000E7C2 File Offset: 0x0000D7C2
		public virtual void OnRefresh(object source, ViewerEventArgs e)
		{
			this.m_ReportAgent.Refresh();
		}

		// Token: 0x06000232 RID: 562 RVA: 0x0000E7D4 File Offset: 0x0000D7D4
		private void ConnectEventRelay()
		{
			this.EnsureChildControls();
			if (this.m_GroupTree != null)
			{
				CrystalReportGroupTree groupTree = this.m_GroupTree;
				groupTree.Navigate = (NavigateEventHandler)Delegate.Combine(groupTree.Navigate, new NavigateEventHandler(this.OnRelayNavigateEvent));
				CrystalReportGroupTree groupTree2 = this.m_GroupTree;
				groupTree2.DrillDown = (DrillEventHandler)Delegate.Combine(groupTree2.DrillDown, new DrillEventHandler(this.OnRelayDrillEvent));
			}
			if (this.m_PageViewer != null)
			{
				CrystalReportPageViewer pageViewer = this.m_PageViewer;
				pageViewer.DrillDown = (DrillEventHandler)Delegate.Combine(pageViewer.DrillDown, new DrillEventHandler(this.OnRelayDrillEvent));
				CrystalReportPageViewer pageViewer2 = this.m_PageViewer;
				pageViewer2.DrillDownSubreport = (DrillSubreportEventHandler)Delegate.Combine(pageViewer2.DrillDownSubreport, new DrillSubreportEventHandler(this.OnRelayDrillDownSubreportEvent));
				CrystalReportPageViewer pageViewer3 = this.m_PageViewer;
				pageViewer3.InternalBubbleUp = (InternalBubbleUpEventHandler)Delegate.Combine(pageViewer3.InternalBubbleUp, new InternalBubbleUpEventHandler(this.OnInternalBubbleUpEvent));
			}
			if (this.m_Toolbar != null)
			{
				ViewerToolbar toolbar = this.m_Toolbar;
				toolbar.Navigate = (NavigateEventHandler)Delegate.Combine(toolbar.Navigate, new NavigateEventHandler(this.OnRelayNavigateEvent));
				ViewerToolbar toolbar2 = this.m_Toolbar;
				toolbar2.Search = (SearchEventHandler)Delegate.Combine(toolbar2.Search, new SearchEventHandler(this.OnRelaySearchEvent));
				ViewerToolbar toolbar3 = this.m_Toolbar;
				toolbar3.Zoom = (ZoomEventHandler)Delegate.Combine(toolbar3.Zoom, new ZoomEventHandler(this.OnRelayZoomEvent));
				ViewerToolbar toolbar4 = this.m_Toolbar;
				toolbar4.DrillUp = (DrillEventHandler)Delegate.Combine(toolbar4.DrillUp, new DrillEventHandler(this.OnRelayDrillEvent));
				ViewerToolbar toolbar5 = this.m_Toolbar;
				toolbar5.Refresh = (RefreshEventHandler)Delegate.Combine(toolbar5.Refresh, new RefreshEventHandler(this.OnRelayRefreshEvent));
			}
		}

		// Token: 0x06000233 RID: 563 RVA: 0x0000E9AC File Offset: 0x0000D9AC
		private void DisconnectEventRelay()
		{
			this.EnsureChildControls();
			if (this.m_GroupTree != null)
			{
				CrystalReportGroupTree groupTree = this.m_GroupTree;
				groupTree.Navigate = (NavigateEventHandler)Delegate.Remove(groupTree.Navigate, new NavigateEventHandler(this.OnRelayNavigateEvent));
				CrystalReportGroupTree groupTree2 = this.m_GroupTree;
				groupTree2.DrillDown = (DrillEventHandler)Delegate.Remove(groupTree2.DrillDown, new DrillEventHandler(this.OnRelayDrillEvent));
			}
			if (this.m_PageViewer != null)
			{
				CrystalReportPageViewer pageViewer = this.m_PageViewer;
				pageViewer.DrillDown = (DrillEventHandler)Delegate.Remove(pageViewer.DrillDown, new DrillEventHandler(this.OnRelayDrillEvent));
				CrystalReportPageViewer pageViewer2 = this.m_PageViewer;
				pageViewer2.DrillDownSubreport = (DrillSubreportEventHandler)Delegate.Remove(pageViewer2.DrillDownSubreport, new DrillSubreportEventHandler(this.OnRelayDrillDownSubreportEvent));
				CrystalReportPageViewer pageViewer3 = this.m_PageViewer;
				pageViewer3.InternalBubbleUp = (InternalBubbleUpEventHandler)Delegate.Remove(pageViewer3.InternalBubbleUp, new InternalBubbleUpEventHandler(this.OnInternalBubbleUpEvent));
			}
			if (this.m_Toolbar != null)
			{
				ViewerToolbar toolbar = this.m_Toolbar;
				toolbar.Navigate = (NavigateEventHandler)Delegate.Remove(toolbar.Navigate, new NavigateEventHandler(this.OnRelayNavigateEvent));
				ViewerToolbar toolbar2 = this.m_Toolbar;
				toolbar2.Search = (SearchEventHandler)Delegate.Remove(toolbar2.Search, new SearchEventHandler(this.OnRelaySearchEvent));
				ViewerToolbar toolbar3 = this.m_Toolbar;
				toolbar3.Zoom = (ZoomEventHandler)Delegate.Remove(toolbar3.Zoom, new ZoomEventHandler(this.OnRelayZoomEvent));
				ViewerToolbar toolbar4 = this.m_Toolbar;
				toolbar4.DrillUp = (DrillEventHandler)Delegate.Remove(toolbar4.DrillUp, new DrillEventHandler(this.OnRelayDrillEvent));
				ViewerToolbar toolbar5 = this.m_Toolbar;
				toolbar5.Refresh = (RefreshEventHandler)Delegate.Remove(toolbar5.Refresh, new RefreshEventHandler(this.OnRelayRefreshEvent));
			}
		}

		// Token: 0x06000234 RID: 564 RVA: 0x0000EB84 File Offset: 0x0000DB84
		internal void OnRelayNavigateEvent(object source, NavigateEventArgs e)
		{
			NavigateEventHandler navigateEventHandler = (NavigateEventHandler)base.Events[CrystalReportViewer.EventNavigate];
			if (navigateEventHandler != null)
			{
				navigateEventHandler(source, e);
			}
		}

		// Token: 0x06000235 RID: 565 RVA: 0x0000EBBC File Offset: 0x0000DBBC
		internal void OnRelayRefreshEvent(object source, ViewerEventArgs e)
		{
			RefreshEventHandler refreshEventHandler = (RefreshEventHandler)base.Events[CrystalReportViewer.EventRefresh];
			if (refreshEventHandler != null)
			{
				refreshEventHandler(source, e);
			}
		}

		// Token: 0x06000236 RID: 566 RVA: 0x0000EBF4 File Offset: 0x0000DBF4
		internal void OnRelayZoomEvent(object source, ZoomEventArgs e)
		{
			ZoomEventHandler zoomEventHandler = (ZoomEventHandler)base.Events[CrystalReportViewer.EventZoom];
			if (zoomEventHandler != null)
			{
				zoomEventHandler(source, e);
			}
		}

		// Token: 0x06000237 RID: 567 RVA: 0x0000EC2C File Offset: 0x0000DC2C
		internal void OnRelayDrillEvent(object source, DrillEventArgs e)
		{
			DrillEventHandler drillEventHandler = (DrillEventHandler)base.Events[CrystalReportViewer.EventDrill];
			if (drillEventHandler != null)
			{
				drillEventHandler(source, e);
			}
		}

		// Token: 0x06000238 RID: 568 RVA: 0x0000EC64 File Offset: 0x0000DC64
		internal void OnRelayDrillDownSubreportEvent(object source, DrillSubreportEventArgs e)
		{
			DrillSubreportEventHandler drillSubreportEventHandler = (DrillSubreportEventHandler)base.Events[CrystalReportViewer.EventDrillDownSubreport];
			if (drillSubreportEventHandler != null)
			{
				drillSubreportEventHandler(source, e);
			}
		}

		// Token: 0x06000239 RID: 569 RVA: 0x0000EC9C File Offset: 0x0000DC9C
		internal void OnRelaySearchEvent(object source, SearchEventArgs e)
		{
			SearchEventHandler searchEventHandler = (SearchEventHandler)base.Events[CrystalReportViewer.EventSearch];
			if (searchEventHandler != null)
			{
				searchEventHandler(source, e);
			}
		}

		// Token: 0x0600023A RID: 570 RVA: 0x0000ECD1 File Offset: 0x0000DCD1
		internal void OnInternalBubbleUpEvent(object source, InternalBubbleUpEventArgs e)
		{
			base.HandleCrystalEvent(e.ArgumentTable);
		}

		// Token: 0x0600023B RID: 571 RVA: 0x0000ECE4 File Offset: 0x0000DCE4
		protected override void NavigateToInternal(string sUri, string sDataContext, string sObjectName, ref bool bRollbackRptSrc)
		{
			try
			{
				ReportPartBookmark reportPartBookmark = new ReportPartBookmark();
				reportPartBookmark.DataContext = sDataContext;
				reportPartBookmark.ObjectName = sObjectName;
				reportPartBookmark.ReportUri = sUri;
				ReportPartNavigationRequest reportPartNavigationRequest = new ReportPartNavigationRequest();
				reportPartNavigationRequest.ReportPart = new ReportPartID();
				reportPartNavigationRequest.ReportPart.DataContext = sDataContext;
				reportPartNavigationRequest.ReportPart.ObjectName = sObjectName;
				ReportPartNavigationResult navigationResult = this.m_ReportAgent.NavigateToReportPart(reportPartNavigationRequest);
				ReportPartBookmarkNavigationEventArgs reportPartBookmarkNavigationEventArgs = new ReportPartBookmarkNavigationEventArgs();
				reportPartBookmarkNavigationEventArgs.ReportPartBookmark = reportPartBookmark;
				reportPartBookmarkNavigationEventArgs.NavigationResult = navigationResult;
				base.FireReportPartBookmarkNavigationEvent(reportPartBookmarkNavigationEventArgs);
				bRollbackRptSrc = reportPartBookmarkNavigationEventArgs.Handled;
				if (!reportPartBookmarkNavigationEventArgs.Handled)
				{
					HighlightContent highlightContent = new HighlightContent();
					highlightContent.DataContext = reportPartBookmarkNavigationEventArgs.ReportPartBookmark.DataContext;
					string text = reportPartBookmarkNavigationEventArgs.ReportPartBookmark.ObjectName;
					int num = text.IndexOf(';');
					if (num > 0)
					{
						text = text.Substring(0, num);
					}
					highlightContent.Name = text;
					highlightContent.SectionNumber = reportPartBookmarkNavigationEventArgs.NavigationResult.SectionNumber;
					if (this.m_ReportAgent != null)
					{
						this.m_ReportAgent.Highlight = highlightContent;
					}
					PageRequestContext pageRequestContext = (PageRequestContext)this.m_ReportAgent.RequestContext;
					pageRequestContext.PageNumber = reportPartBookmarkNavigationEventArgs.NavigationResult.PageNumber;
					if (reportPartBookmarkNavigationEventArgs.NavigationResult.DrillDownContext != null && reportPartBookmarkNavigationEventArgs.NavigationResult.DrillDownContext.GroupLevel > 0)
					{
						pageRequestContext.ViewContext = reportPartBookmarkNavigationEventArgs.NavigationResult.DrillDownContext;
					}
					this.m_ReportAgent.RequestContext = pageRequestContext;
					if (sUri != null && sUri.Length > 0)
					{
						this.m_Toolbar.ClearViewList();
					}
				}
			}
			catch (Exception ex)
			{
				if (!(ex is LogOnException) && !(ex is ParameterFieldException))
				{
					if (!base.HandleError(ex, EnumAspNetLifeCycleStage.RaisePostBackEventStage))
					{
						bRollbackRptSrc = true;
					}
				}
			}
			catch
			{
				CrystalReportsException exception = new CrystalReportsException("Non-CLS Exception");
				base.HandleError(exception, EnumAspNetLifeCycleStage.RaisePostBackEventStage);
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x0600023C RID: 572 RVA: 0x0000EF34 File Offset: 0x0000DF34
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public ViewInfo ViewInfo
		{
			get
			{
				if (this.m_ReportAgent != null)
				{
					this.m_ViewInfo = new ViewInfo();
					this.m_ViewInfo.Context = this.m_ReportAgent.PageRequestContext;
					this.m_ViewInfo.setIsLastPageNumberKnown(this.m_ReportAgent.IsLastPageNumberKnown());
					if (this.m_ReportAgent.IsLastPageNumberKnown())
					{
						this.m_ViewInfo.setLastPageNumber(this.m_ReportAgent.LastPageNumber);
					}
				}
				return this.m_ViewInfo;
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x0600023D RID: 573 RVA: 0x0000EFC0 File Offset: 0x0000DFC0
		// (set) Token: 0x0600023E RID: 574 RVA: 0x0000EFD8 File Offset: 0x0000DFD8
		[ViewerSysDescription("ID_PrintModeDescr")]
		[DefaultValue(PrintMode.Pdf)]
		[Category("Behavior")]
		public PrintMode PrintMode
		{
			get
			{
				return this.m_PrintMode;
			}
			set
			{
				this.m_PrintMode = value;
			}
		}

		// Token: 0x0600023F RID: 575 RVA: 0x0000EFE4 File Offset: 0x0000DFE4
		public override void RaisePostBackEvent(string eventArgument)
		{
			if (eventArgument != null)
			{
				if (eventArgument == "export")
				{
					this.OnExport();
					return;
				}
				if (eventArgument == "print")
				{
					this.OnPrint();
					return;
				}
			}
			base.RaisePostBackEvent(eventArgument);
		}

		// Token: 0x06000240 RID: 576 RVA: 0x0000F030 File Offset: 0x0000E030
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		private void OnExport()
		{
			this.m_lowAspNetPermission.Assert();
			string strA = this.Page.Request.Params["isRange"];
			string text = this.Page.Request.Params["from"];
			string text2 = this.Page.Request.Params["to"];
			string text3 = this.Page.Request.Params["exportformat"];
			CodeAccessPermission.RevertAssert();
			bool flag = string.Compare(strA, "selection") == 0;
			int firstPageNumber = (text == null) ? 1 : int.Parse(text);
			int lastPageNumber = (text2 == null) ? 1 : int.Parse(text2);
			ExportOptions exportOptions = new ExportOptions();
			string text4 = text3;
			switch (text4)
			{
			case "CrystalReports":
				exportOptions.ExportFormatType = ExportFormatType.CrystalReport;
				goto IL_19A;
			case "PDF":
				exportOptions.ExportFormatType = ExportFormatType.PortableDocFormat;
				goto IL_19A;
			case "MSWord":
				exportOptions.ExportFormatType = ExportFormatType.WordForWindows;
				goto IL_19A;
			case "MSExcel":
				exportOptions.ExportFormatType = ExportFormatType.Excel;
				goto IL_19A;
			case "RTF":
				exportOptions.ExportFormatType = ExportFormatType.RichText;
				goto IL_19A;
			case "RecordToMSExcel":
				exportOptions.ExportFormatType = ExportFormatType.ExcelRecord;
				goto IL_19A;
			}
			exportOptions.ExportFormatType = ExportFormatType.NoFormat;
			IL_19A:
			switch (exportOptions.ExportFormatType)
			{
			case ExportFormatType.RichText:
			case ExportFormatType.WordForWindows:
			case ExportFormatType.PortableDocFormat:
			{
				PdfRtfWordFormatOptions pdfRtfWordFormatOptions = new PdfRtfWordFormatOptions();
				if (flag)
				{
					pdfRtfWordFormatOptions.UsePageRange = flag;
					pdfRtfWordFormatOptions.FirstPageNumber = firstPageNumber;
					pdfRtfWordFormatOptions.LastPageNumber = lastPageNumber;
				}
				exportOptions.FormatOptions = pdfRtfWordFormatOptions;
				break;
			}
			case ExportFormatType.Excel:
				exportOptions.FormatOptions = new ExcelFormatOptions
				{
					ExcelUseConstantColumnWidth = false,
					ExcelAreaType = AreaSectionKind.WholeReport,
					UsePageRange = flag,
					FirstPageNumber = firstPageNumber,
					LastPageNumber = lastPageNumber
				};
				break;
			}
			ExportRequestContext exportRequestContext = new ExportRequestContext();
			exportRequestContext.ExportInfo = exportOptions;
			if (this.ReportAgent.RequestContext is PageRequestContext)
			{
				PageRequestContext pageRequestContext = (PageRequestContext)this.ReportAgent.RequestContext;
				exportRequestContext.ViewContext = pageRequestContext.ViewContext;
				exportRequestContext.SubreportContext = pageRequestContext.SubreportContext;
				exportRequestContext.ReportState = new ReportStateInfo(pageRequestContext.ReportState);
				this.ReportAgent.FillReportState(exportRequestContext);
			}
			try
			{
				Stream stream = ((ReportAgent)this.ReportAgent).Export(exportRequestContext);
				if (stream == null)
				{
					this.m_ExportErrorMessage = ViewerSys.GetString("ID_InvalidExportOptions");
				}
				else
				{
					try
					{
						this.Page.Response.Clear();
						SharedUtils.SetResponseContent(this.Page.Response, exportOptions.ExportFormatType, false, this.ID);
						SharedUtils.WriteToResponse(this.Page.Response, stream, true);
					}
					finally
					{
						stream.Close();
					}
				}
			}
			catch (Exception ex)
			{
				this.OutputTrace(ex);
				base.HandleError(ex, EnumAspNetLifeCycleStage.RaisePostBackEventStage);
			}
		}

		// Token: 0x06000241 RID: 577 RVA: 0x0000F3E0 File Offset: 0x0000E3E0
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		private void OnPrint()
		{
			this.m_lowAspNetPermission.Assert();
			string text = this.Page.Request.Params["cmd"];
			CodeAccessPermission.RevertAssert();
			string text2 = text;
			if (text2 != null)
			{
				if (!(text2 == "get_pg"))
				{
					if (text2 == "finished")
					{
						this.OnPrintFinished();
					}
				}
				else
				{
					this.OnPrintGetPage();
				}
			}
		}

		// Token: 0x06000242 RID: 578 RVA: 0x0000F450 File Offset: 0x0000E450
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		private void OnPrintGetPage()
		{
			int pageNumber = 1;
			this.m_lowAspNetPermission.Assert();
			string text = this.Page.Request.Params["page"];
			CodeAccessPermission.RevertAssert();
			if (text != null)
			{
				pageNumber = int.Parse(text);
			}
			if (this.ReportAgent.ReportSource != null)
			{
				PageRequestContext pageRequestContext = new PageRequestContext(((ReportAgent)this.ReportAgent).PageRequestContext);
				pageRequestContext.PageNumber = pageNumber;
				this.ReportAgent.FillReportState(pageRequestContext);
				Stream stream = null;
				if (!(this.ReportAgent.ReportSource is IReportSource))
				{
					throw new CrystalReportsException(ViewerSys.GetString("ID_InvalidReportSourceErr"));
				}
				stream = ((IReportSource)this.ReportAgent.ReportSource).GetPage(pageRequestContext);
				if (stream == null)
				{
					throw new CrystalReportsException(ViewerSys.GetString("ID_InvalidPageErr"));
				}
				try
				{
					this.Page.Response.Clear();
					this.Page.Response.ContentType = CrystalReportViewer.EPF_MIME_TYPE;
					SharedUtils.WriteToResponse(this.Page.Response, stream, true);
				}
				finally
				{
					stream.Close();
				}
			}
		}

		// Token: 0x06000243 RID: 579 RVA: 0x0000F5A8 File Offset: 0x0000E5A8
		private void OnPrintFinished()
		{
			this.Page.Response.Clear();
			this.Page.Response.ContentType = CrystalReportViewer.ACK_MIME_TYPE;
			this.Page.Response.Flush();
			this.Page.Response.End();
		}

		// Token: 0x04000128 RID: 296
		private const string COMMAND = "cmd";

		// Token: 0x04000129 RID: 297
		private const string GET_PAGE = "get_pg";

		// Token: 0x0400012A RID: 298
		private const string FINISHED = "finished";

		// Token: 0x0400012B RID: 299
		private const string PAGE = "page";

		// Token: 0x0400012C RID: 300
		private const string POSTBACK_DATA = "postbackdata";

		// Token: 0x0400012D RID: 301
		private const string SCROLLTOHIGHLIGHTED_FUN_1 = "function ScrollToCrystalHighLighted() {";

		// Token: 0x0400012E RID: 302
		private const string SCROLLTOHIGHLIGHTED_FUN_2 = "\r\n                var highlighted = document.getElementById('CrystalHighLighted');\r\n                if(highlighted != null)\r\n                {\r\n                    var offset = highlighted.offsetTop;\r\n                    var myOffsetParent = highlighted.offsetParent;\r\n                    while( myOffsetParent )\r\n                    {\r\n                        offset += myOffsetParent.offsetTop;\r\n                        myOffsetParent = myOffsetParent.offsetParent;\r\n                    }\r\n                    window.scrollTo( 0, offset);\r\n                }\r\n            }";

		// Token: 0x0400012F RID: 303
		private const string SCROLLTOHIGHLIGHTED_UPDATEPANEL_REMOVEENDREQUEST = "if(typeof(Sys)!=='undefined') prm.remove_endRequest(ScrollToCrystalHighLighted);";

		// Token: 0x04000130 RID: 304
		private static TraceSwitch TRACESWITCH = new TraceSwitch(typeof(CrystalReportViewer).FullName, "Webform viewer trace switch");

		// Token: 0x04000131 RID: 305
		private static readonly object EventSeparatePagesChange = new object();

		// Token: 0x04000132 RID: 306
		private static readonly object EventWidthInternalChange = new object();

		// Token: 0x04000133 RID: 307
		private static readonly object EventHeightInternalChange = new object();

		// Token: 0x04000134 RID: 308
		private static readonly object EventNavigate = new object();

		// Token: 0x04000135 RID: 309
		private static readonly object EventSearch = new object();

		// Token: 0x04000136 RID: 310
		private static readonly object EventDrill = new object();

		// Token: 0x04000137 RID: 311
		private static readonly object EventDrillDownSubreport = new object();

		// Token: 0x04000138 RID: 312
		private static readonly object EventRefresh = new object();

		// Token: 0x04000139 RID: 313
		private static readonly object EventZoom = new object();

		// Token: 0x0400013A RID: 314
		private static readonly string VS_PAGE_TO_TREE_RATIO = "pttr";

		// Token: 0x0400013B RID: 315
		private static readonly string VS_ENABLE_DRILL_DOWN = "edd";

		// Token: 0x0400013C RID: 316
		private static readonly string VS_DRILL_DOWN_TARGET = "ddt";

		// Token: 0x0400013D RID: 317
		private static readonly string VS_PRINT_MODE = "pm";

		// Token: 0x0400013E RID: 318
		private double m_nPageToTreeRatio = 6.0;

		// Token: 0x0400013F RID: 319
		protected bool m_bDisplayToolbar = true;

		// Token: 0x04000140 RID: 320
		private CrystalReportGroupTree m_GroupTree = null;

		// Token: 0x04000141 RID: 321
		private CrystalReportPageViewer m_PageViewer = null;

		// Token: 0x04000142 RID: 322
		private ViewerToolbar m_Toolbar = null;

		// Token: 0x04000143 RID: 323
		private ReportAgent m_ReportAgent = null;

		// Token: 0x04000144 RID: 324
		private ViewInfo m_ViewInfo = null;

		// Token: 0x04000145 RID: 325
		private bool m_DoNotRenderPage = false;

		// Token: 0x04000146 RID: 326
		private string m_sDesignTimeWebFormPhysicalPath = string.Empty;

		// Token: 0x04000147 RID: 327
		private PrintMode m_PrintMode = PrintMode.Pdf;

		// Token: 0x04000148 RID: 328
		private static string EPF_MIME_TYPE = "application/x-epf";

		// Token: 0x04000149 RID: 329
		private static string ACK_MIME_TYPE = "application/x-ack";

		// Token: 0x0400014A RID: 330
		private string m_ExportErrorMessage = null;

		// Token: 0x0400014B RID: 331
		private AspNetHostingPermission m_lowAspNetPermission = new AspNetHostingPermission(AspNetHostingPermissionLevel.Low);
	}
}
