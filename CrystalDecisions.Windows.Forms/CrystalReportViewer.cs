using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.IO;
using System.Security.Permissions;
using System.Threading;
using System.Windows.Forms;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Windows.Forms
{
	// Token: 0x0200000B RID: 11
	[DefaultProperty("ReportSource")]
	[Designer("CrystalDecisions.VSDesigner.Windows.Forms.ReportViewerDesigner, CrystalDecisions.VSDesigner, Version=10.5.3700.0, Culture=neutral, PublicKeyToken=692fbea5521e1304")]
	[ToolboxBitmap(typeof(CrystalReportViewer))]
	[ToolboxItemFilter("System.Windows.Forms")]
	[Docking(DockingBehavior.AutoDock)]
	public class CrystalReportViewer : UserControl, ICrystalReportViewer
	{
		// Token: 0x060000AA RID: 170 RVA: 0x000059FC File Offset: 0x000049FC
		public CrystalReportViewer()
		{
			this.InitReportViewer();
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00005ACC File Offset: 0x00004ACC
		protected override void Dispose(bool disposeManaged)
		{
			if (base.DesignMode)
			{
				ReportDocumentManager reportDocumentManager = this.pageView.ReportDocumentManager;
				if (reportDocumentManager != null)
				{
					reportDocumentManager.Dispose();
				}
				if (this.pageView != null && this.groupTree != null)
				{
					this.pageView.RemoveOnDocumentChange(new DocumentChangeEventHandler(this.groupTree.OnDocumentChange));
					this.groupTree.RemoveOnGroupTreeNode_Clicked(new GroupTreeEventHandler(this.pageView.OnGroupTreeNode_Clicked));
				}
				if (this.groupTree != null)
				{
					this.groupTree.Click -= this.FireClick;
					this.groupTree.DoubleClick -= this.FireDoubleClick;
				}
				if (this.pageView != null)
				{
					this.pageView.Click -= this.FireClick;
					this.pageView.DoubleClick -= this.FireDoubleClick;
				}
			}
			if (disposeManaged)
			{
				if (this.m_fontStatusBar != null)
				{
					this.m_fontStatusBar.Dispose();
					this.m_fontStatusBar = null;
				}
			}
			base.Dispose(disposeManaged);
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000AC RID: 172 RVA: 0x00005C10 File Offset: 0x00004C10
		// (set) Token: 0x060000AD RID: 173 RVA: 0x00005C4C File Offset: 0x00004C4C
		[Bindable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public string ReportSourceClassFactoryName
		{
			get
			{
				string result;
				if (this.pageView.GetActiveDocument() == null)
				{
					result = this.m_sReportSourceClassFactoryName;
				}
				else
				{
					result = this.pageView.ReportSourceClassFactoryName;
				}
				return result;
			}
			set
			{
				if (this.pageView.GetActiveDocument() == null)
				{
					this.m_sReportSourceClassFactoryName = value;
				}
				else
				{
					this.pageView.ReportSourceClassFactoryName = value;
					this.m_sReportSourceClassFactoryName = value;
				}
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000AE RID: 174 RVA: 0x00005C90 File Offset: 0x00004C90
		// (set) Token: 0x060000AF RID: 175 RVA: 0x00005CCC File Offset: 0x00004CCC
		[Bindable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public object EnterpriseLogon
		{
			get
			{
				object enterpriseLogon;
				if (this.pageView.GetActiveDocument() == null)
				{
					enterpriseLogon = this.m_enterpriseLogon;
				}
				else
				{
					enterpriseLogon = this.pageView.EnterpriseLogon;
				}
				return enterpriseLogon;
			}
			set
			{
				if (this.pageView.GetActiveDocument() == null)
				{
					this.m_enterpriseLogon = value;
				}
				else
				{
					this.pageView.EnterpriseLogon = value;
					this.m_enterpriseLogon = value;
				}
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000B0 RID: 176 RVA: 0x00005D10 File Offset: 0x00004D10
		// (set) Token: 0x060000B1 RID: 177 RVA: 0x00005D94 File Offset: 0x00004D94
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		[DefaultValue(null)]
		public ParameterFields ParameterFieldInfo
		{
			get
			{
				ParameterFields result;
				if (base.DesignMode && this.m_bAlreadyCallingRptClientDoc)
				{
					result = this.parameterFieldInfo;
				}
				else if (this.pageView.GetActiveDocument() == null)
				{
					result = this.parameterFieldInfo;
				}
				else
				{
					this.m_bAlreadyCallingRptClientDoc = true;
					try
					{
						result = this.pageView.ParameterFieldInfo;
					}
					finally
					{
						this.m_bAlreadyCallingRptClientDoc = false;
					}
				}
				return result;
			}
			set
			{
				if (this.pageView.GetActiveDocument() == null)
				{
					this.parameterFieldInfo = value;
				}
				else
				{
					this.pageView.ParameterFieldInfo = value;
					this.parameterFieldInfo = value;
				}
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000B2 RID: 178 RVA: 0x00005DD8 File Offset: 0x00004DD8
		// (set) Token: 0x060000B3 RID: 179 RVA: 0x00005E5C File Offset: 0x00004E5C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		[DefaultValue(null)]
		public TableLogOnInfos LogOnInfo
		{
			get
			{
				TableLogOnInfos result;
				if (base.DesignMode && this.m_bAlreadyCallingRptClientDoc)
				{
					result = this.logOnInfo;
				}
				else if (this.pageView.GetActiveDocument() == null)
				{
					result = this.logOnInfo;
				}
				else
				{
					this.m_bAlreadyCallingRptClientDoc = true;
					try
					{
						result = this.pageView.LogOnInfo;
					}
					finally
					{
						this.m_bAlreadyCallingRptClientDoc = false;
					}
				}
				return result;
			}
			set
			{
				if (this.pageView.GetActiveDocument() == null)
				{
					this.logOnInfo = value;
				}
				else
				{
					this.pageView.LogOnInfo = value;
					this.logOnInfo = value;
				}
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000B4 RID: 180 RVA: 0x00005EA0 File Offset: 0x00004EA0
		// (set) Token: 0x060000B5 RID: 181 RVA: 0x00005EF4 File Offset: 0x00004EF4
		[Category("Data")]
		[ViewerSysDescription("IDS_SELECTION_FORMULA_DESCRIPTION")]
		[DefaultValue(null)]
		public string SelectionFormula
		{
			get
			{
				string result;
				if (base.DesignMode)
				{
					result = this.selectionFormula;
				}
				else if (this.pageView.GetActiveDocument() == null)
				{
					result = this.selectionFormula;
				}
				else
				{
					result = this.pageView.SelectionFormula;
				}
				return result;
			}
			set
			{
				if (base.DesignMode)
				{
					this.selectionFormula = value;
				}
				else if (this.pageView.GetActiveDocument() == null)
				{
					this.selectionFormula = value;
				}
				else
				{
					this.pageView.SelectionFormula = value;
					this.selectionFormula = value;
				}
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000B6 RID: 182 RVA: 0x00005F50 File Offset: 0x00004F50
		// (set) Token: 0x060000B7 RID: 183 RVA: 0x00005FA4 File Offset: 0x00004FA4
		[ViewerSysDescription("IDS_VIEWTIME_SELECTION_FORMULA_DESCRIPTION")]
		[DefaultValue(null)]
		[Category("Data")]
		public string ViewTimeSelectionFormula
		{
			get
			{
				string result;
				if (base.DesignMode)
				{
					result = this.viewTimeSelectionFormula;
				}
				else if (this.pageView.GetActiveDocument() == null)
				{
					result = this.viewTimeSelectionFormula;
				}
				else
				{
					result = this.pageView.ViewTimeSelectionFormula;
				}
				return result;
			}
			set
			{
				if (base.DesignMode)
				{
					this.viewTimeSelectionFormula = value;
				}
				else if (this.pageView.GetActiveDocument() == null)
				{
					this.viewTimeSelectionFormula = value;
				}
				else
				{
					this.pageView.ViewTimeSelectionFormula = value;
					this.viewTimeSelectionFormula = value;
				}
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000B8 RID: 184 RVA: 0x00006000 File Offset: 0x00005000
		// (set) Token: 0x060000B9 RID: 185 RVA: 0x00006018 File Offset: 0x00005018
		[Category("Appearance")]
		[Localizable(true)]
		[Browsable(false)]
		public override RightToLeft RightToLeft
		{
			get
			{
				return base.RightToLeft;
			}
			set
			{
				base.RightToLeft = value;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000BA RID: 186 RVA: 0x00006024 File Offset: 0x00005024
		// (set) Token: 0x060000BB RID: 187 RVA: 0x0000603C File Offset: 0x0000503C
		[Category("Appearance")]
		[Browsable(false)]
		[Localizable(true)]
		public override Color BackColor
		{
			get
			{
				return base.BackColor;
			}
			set
			{
				base.BackColor = value;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000BC RID: 188 RVA: 0x00006048 File Offset: 0x00005048
		// (set) Token: 0x060000BD RID: 189 RVA: 0x00006060 File Offset: 0x00005060
		[Category("Appearance")]
		[Localizable(true)]
		[Browsable(false)]
		public override Image BackgroundImage
		{
			get
			{
				return base.BackgroundImage;
			}
			set
			{
				base.BackgroundImage = value;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000BE RID: 190 RVA: 0x0000606C File Offset: 0x0000506C
		// (set) Token: 0x060000BF RID: 191 RVA: 0x00006084 File Offset: 0x00005084
		[Localizable(true)]
		[Browsable(false)]
		[Category("Appearance")]
		public override ImageLayout BackgroundImageLayout
		{
			get
			{
				return base.BackgroundImageLayout;
			}
			set
			{
				base.BackgroundImageLayout = value;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000C0 RID: 192 RVA: 0x00006090 File Offset: 0x00005090
		// (set) Token: 0x060000C1 RID: 193 RVA: 0x000060AD File Offset: 0x000050AD
		[DefaultValue(true)]
		[Localizable(true)]
		[Category("Appearance")]
		[ViewerSysDescription("IDS_SHOW_PAGENAVIGATEBUTTONS_DESCRIPTION")]
		public bool ShowPageNavigateButtons
		{
			get
			{
				return this.pageView.ShowPageNavigateButtons;
			}
			set
			{
				this.pageView.ShowPageNavigateButtons = value;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000C2 RID: 194 RVA: 0x000060C0 File Offset: 0x000050C0
		[Browsable(false)]
		internal ToolStrip ViewerToolBar
		{
			get
			{
				return this.viewerToolBar;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x000060D8 File Offset: 0x000050D8
		[Browsable(false)]
		internal ReportGroupTree ViewerGroupTree
		{
			get
			{
				return this.groupTree;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000C4 RID: 196 RVA: 0x000060F0 File Offset: 0x000050F0
		[Browsable(false)]
		internal StatusBar ViewerStatusBar
		{
			get
			{
				return this.viewerStatusBar;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x00006108 File Offset: 0x00005108
		[Browsable(false)]
		internal bool IsDesignMode
		{
			get
			{
				return base.DesignMode;
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000C6 RID: 198 RVA: 0x00006120 File Offset: 0x00005120
		// (set) Token: 0x060000C7 RID: 199 RVA: 0x0000613D File Offset: 0x0000513D
		[DefaultValue(true)]
		[ViewerSysDescription("IDS_SHOW_GOTOPAGEBUTTON_DESCRIPTION")]
		[Localizable(true)]
		[Category("Appearance")]
		public bool ShowGotoPageButton
		{
			get
			{
				return this.pageView.ShowGotoPageButton;
			}
			set
			{
				this.pageView.ShowGotoPageButton = value;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000C8 RID: 200 RVA: 0x00006150 File Offset: 0x00005150
		// (set) Token: 0x060000C9 RID: 201 RVA: 0x0000616D File Offset: 0x0000516D
		[Category("Appearance")]
		[DefaultValue(true)]
		[ViewerSysDescription("IDS_SHOW_CLOSEBUTTON_DESCRIPTION")]
		[Localizable(true)]
		public bool ShowCloseButton
		{
			get
			{
				return this.pageView.ShowCloseButton;
			}
			set
			{
				this.pageView.ShowCloseButton = value;
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000CA RID: 202 RVA: 0x00006180 File Offset: 0x00005180
		// (set) Token: 0x060000CB RID: 203 RVA: 0x0000619D File Offset: 0x0000519D
		[DefaultValue(true)]
		[ViewerSysDescription("IDS_SHOW_PRINTBUTTON_DESCRIPTION")]
		[Category("Appearance")]
		[Localizable(true)]
		public bool ShowPrintButton
		{
			get
			{
				return this.pageView.ShowPrintButton;
			}
			set
			{
				this.pageView.ShowPrintButton = value;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000CC RID: 204 RVA: 0x000061B0 File Offset: 0x000051B0
		// (set) Token: 0x060000CD RID: 205 RVA: 0x000061CD File Offset: 0x000051CD
		[Category("Appearance")]
		[DefaultValue(true)]
		[ViewerSysDescription("IDS_SHOW_REFRESHBUTTON_DESCRIPTION")]
		[Localizable(true)]
		public bool ShowRefreshButton
		{
			get
			{
				return this.pageView.ShowRefreshButton;
			}
			set
			{
				this.pageView.ShowRefreshButton = value;
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000CE RID: 206 RVA: 0x000061E0 File Offset: 0x000051E0
		// (set) Token: 0x060000CF RID: 207 RVA: 0x000061FD File Offset: 0x000051FD
		[Category("Appearance")]
		[Localizable(true)]
		[ViewerSysDescription("IDS_SHOW_EXPORTBUTTON_DESCRIPTION")]
		[DefaultValue(true)]
		public bool ShowExportButton
		{
			get
			{
				return this.pageView.ShowExportButton;
			}
			set
			{
				this.pageView.ShowExportButton = value;
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000D0 RID: 208 RVA: 0x00006210 File Offset: 0x00005210
		// (set) Token: 0x060000D1 RID: 209 RVA: 0x0000622D File Offset: 0x0000522D
		[Localizable(true)]
		[Category("Appearance")]
		[DefaultValue(true)]
		[ViewerSysDescription("IDS_SHOW_GROUPTREEBUTTON_DESCRIPTION")]
		public bool ShowGroupTreeButton
		{
			get
			{
				return this.pageView.ShowGroupTreeButton;
			}
			set
			{
				this.pageView.ShowGroupTreeButton = value;
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000D2 RID: 210 RVA: 0x00006240 File Offset: 0x00005240
		// (set) Token: 0x060000D3 RID: 211 RVA: 0x0000625D File Offset: 0x0000525D
		[Localizable(true)]
		[Category("Appearance")]
		[DefaultValue(true)]
		[ViewerSysDescription("IDS_SHOW_ZOOMBUTTON_DESCRIPTION")]
		public bool ShowZoomButton
		{
			get
			{
				return this.pageView.ShowZoomButton;
			}
			set
			{
				this.pageView.ShowZoomButton = value;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000D4 RID: 212 RVA: 0x00006270 File Offset: 0x00005270
		// (set) Token: 0x060000D5 RID: 213 RVA: 0x0000628D File Offset: 0x0000528D
		[ViewerSysDescription("IDS_ENABLE_DRILLDOWN_DESCRIPTION")]
		[Localizable(true)]
		[DefaultValue(true)]
		public bool EnableDrillDown
		{
			get
			{
				return this.pageView.EnableDrillDown;
			}
			set
			{
				this.pageView.EnableDrillDown = value;
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060000D6 RID: 214 RVA: 0x000062A0 File Offset: 0x000052A0
		// (set) Token: 0x060000D7 RID: 215 RVA: 0x000062BD File Offset: 0x000052BD
		[ViewerSysDescription("IDS_SHOW_TEXTSEARCHBUTTON_DESCRIPTION")]
		[Category("Appearance")]
		[Localizable(true)]
		[DefaultValue(true)]
		public bool ShowTextSearchButton
		{
			get
			{
				return this.pageView.ShowTextSearchButton;
			}
			set
			{
				this.pageView.ShowTextSearchButton = value;
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060000D8 RID: 216 RVA: 0x000062D0 File Offset: 0x000052D0
		// (set) Token: 0x060000D9 RID: 217 RVA: 0x000062E8 File Offset: 0x000052E8
		[Localizable(true)]
		[Category("Appearance")]
		[ViewerSysDescription("IDS_DISPLAY_GROUPTREE_DESCRIPTION")]
		[DefaultValue(true)]
		public bool DisplayGroupTree
		{
			get
			{
				return this.GroupTreeVisible;
			}
			set
			{
				if (!value)
				{
					this.splitterPosition = this.splitter.Location;
				}
				else
				{
					this.splitter.Location = this.splitterPosition;
				}
				this.splitter.Visible = value;
				this.GroupTreeVisible = value;
				if (this.pageView != null)
				{
					this.pageView.DisplayGroupTree = value;
				}
				base.Controls.SetChildIndex(this.viewerToolBar, base.Controls.Count - 1);
				base.Invalidate();
				base.PerformLayout();
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000DA RID: 218 RVA: 0x0000637C File Offset: 0x0000537C
		// (set) Token: 0x060000DB RID: 219 RVA: 0x00006394 File Offset: 0x00005394
		internal bool GroupTreeVisible
		{
			get
			{
				return this.m_bGroupTreeVisible;
			}
			set
			{
				this.m_bGroupTreeVisible = value;
				this.ViewerGroupTree.Visible = value;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060000DC RID: 220 RVA: 0x000063AC File Offset: 0x000053AC
		// (set) Token: 0x060000DD RID: 221 RVA: 0x000063C4 File Offset: 0x000053C4
		[Category("Appearance")]
		[ViewerSysDescription("IDS_DISPLAY_TOOLBAR_DESCRIPTION")]
		[Localizable(true)]
		[DefaultValue(true)]
		public bool DisplayToolbar
		{
			get
			{
				return this.ToolbarVisible;
			}
			set
			{
				this.ToolbarVisible = value;
				base.Invalidate();
				base.PerformLayout();
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060000DE RID: 222 RVA: 0x000063E0 File Offset: 0x000053E0
		// (set) Token: 0x060000DF RID: 223 RVA: 0x000063F8 File Offset: 0x000053F8
		internal bool ToolbarVisible
		{
			get
			{
				return this.m_bViewerToolBarVisible;
			}
			set
			{
				this.m_bViewerToolBarVisible = value;
				this.ViewerToolBar.Visible = value;
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060000E0 RID: 224 RVA: 0x00006410 File Offset: 0x00005410
		// (set) Token: 0x060000E1 RID: 225 RVA: 0x00006428 File Offset: 0x00005428
		[Editor("CrystalDecisions.ReportSource.ReportSourceEditor, CrystalDecisions.ReportSource, Version=10.5.3700.0, Culture=neutral, PublicKeyToken=692fbea5521e1304", typeof(UITypeEditor))]
		[Browsable(true)]
		[Category("Data")]
		[DefaultValue(null)]
		[TypeConverter("CrystalDecisions.ReportSource.ReportSourceConverter, CrystalDecisions.ReportSource, Version=10.5.3700.0, Culture=neutral, PublicKeyToken=692fbea5521e1304")]
		[ViewerSysDescription("IDS_REPORT_SOURCE_DESCRIPTION")]
		public object ReportSource
		{
			get
			{
				return this.reportSource;
			}
			set
			{
				if (this.reportSourceAccessCount != 1)
				{
					Interlocked.Increment(ref this.reportSourceAccessCount);
					try
					{
						this.reportSource = value;
						if (this.pageView != null)
						{
							this.pageView.RemoveExistingReport();
						}
						if (this.groupTree != null)
						{
							this.groupTree.Reset();
						}
						if (this.pageView != null && this.groupTree != null)
						{
							this.pageView.RemoveOnDocumentChange(new DocumentChangeEventHandler(this.groupTree.OnDocumentChange));
							this.groupTree.RemoveOnGroupTreeNode_Clicked(new GroupTreeEventHandler(this.pageView.OnGroupTreeNode_Clicked));
						}
						if (!base.DesignMode || !(this.reportSource is string) || File.Exists(this.reportSource.ToString()))
						{
							this.CreateReportSource(this.reportSource);
						}
					}
					finally
					{
						Interlocked.Decrement(ref this.reportSourceAccessCount);
					}
				}
			}
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00006544 File Offset: 0x00005544
		private void CreateReportSource(object reportSource)
		{
			if (reportSource == null)
			{
				if (this.viewerToolBar != null)
				{
					this.enableToolBar(false);
				}
			}
			else
			{
				ReportDocumentManager reportDocumentManager;
				if (reportSource is ReportDocumentManager)
				{
					reportDocumentManager = (ReportDocumentManager)reportSource;
				}
				else
				{
					IntPtr ownerHWnd = base.Created ? base.Handle : IntPtr.Zero;
					reportDocumentManager = new ReportDocumentManager(ownerHWnd);
					reportDocumentManager.Viewer = this;
					if (!reportDocumentManager.AddReport(reportSource, base.DesignMode, this.DesignTimeWinFormDirectory))
					{
						this.DisplayGroupTree = false;
						if (this.viewerToolBar != null)
						{
							this.enableToolBar(false);
						}
						return;
					}
				}
				string @string = CRViewerSys.GetString("IDS_MAIN_REPORT");
				if (this.pageView.ReportDocumentManager != null)
				{
					this.pageView.ReportDocumentManager.Dispose();
				}
				this.pageView.ReportDocumentManager = reportDocumentManager;
				this.groupTree.ReportDocumentManager = reportDocumentManager;
				DocumentControl documentControl = this.pageView.CreateNewReportDocument(@string);
				this.pageView.AddOnDocumentChange(new DocumentChangeEventHandler(this.groupTree.OnDocumentChange));
				this.groupTree.AddOnGroupTreeNode_Clicked(new GroupTreeEventHandler(this.pageView.OnGroupTreeNode_Clicked));
				if (documentControl != null)
				{
					if (this.viewerToolBar == null)
					{
						if (this.viewerToolBar != null)
						{
							this.enableToolBar(false);
						}
						return;
					}
					this.enableToolBar(true);
				}
				if (this.selectionFormula != null)
				{
					this.pageView.SelectionFormula = this.selectionFormula;
					this.selectionFormula = null;
				}
				if (this.viewTimeSelectionFormula != null)
				{
					this.pageView.ViewTimeSelectionFormula = this.viewTimeSelectionFormula;
					this.viewTimeSelectionFormula = null;
				}
				if (this.parameterFieldInfo != null)
				{
					this.pageView.ParameterFieldInfo = this.parameterFieldInfo;
					this.parameterFieldInfo = null;
				}
				if (this.logOnInfo != null)
				{
					this.pageView.LogOnInfo = this.logOnInfo;
					this.logOnInfo = null;
				}
				if (base.DesignMode || base.Created)
				{
					if (this.pageView != null)
					{
						this.m_bReportSourceChanged = true;
						base.Invalidate();
					}
				}
			}
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x000067B8 File Offset: 0x000057B8
		private void enableToolBar(bool isEnable)
		{
			if (this.viewerToolBar != null)
			{
				if (isEnable && !this.viewerToolBar.Enabled)
				{
					this.viewerToolBar.Enabled = true;
					for (int i = 0; i < this.viewerToolBar.Items.Count; i++)
					{
						this.viewerToolBar.Items[i].Enabled = true;
					}
				}
				if (!isEnable && this.viewerToolBar.Enabled)
				{
					this.viewerToolBar.Enabled = false;
					for (int i = 0; i < this.viewerToolBar.Items.Count; i++)
					{
						this.viewerToolBar.Items[i].Enabled = false;
					}
				}
			}
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00006894 File Offset: 0x00005894
		public virtual void InitReportViewer()
		{
			base.SuspendLayout();
			base.BorderStyle = BorderStyle.FixedSingle;
			this.pageView = new PageView();
			this.pageView.Viewer = this;
			this.pageView.Dock = DockStyle.Fill;
			this.pageView.ForeColor = SystemColors.WindowText;
			this.pageView.Location = new Point(146, 0);
			this.pageView.AllowDrop = false;
			this.pageView.TabIndex = 2;
			this.pageView.Size = new Size(259, 321);
			this.groupTree = new ReportGroupTree();
			this.groupTree.Viewer = this;
			this.groupTree.Dock = DockStyle.Left;
			this.groupTree.ForeColor = SystemColors.WindowText;
			this.groupTree.Location = new Point(0, 0);
			this.groupTree.AllowDrop = false;
			this.groupTree.TabIndex = 0;
			this.groupTree.Size = new Size(144, 321);
			this.GroupTreeVisible = true;
			this.viewerToolBar = new ToolStrip();
			this.viewerToolBar.Dock = DockStyle.Top;
			this.viewerToolBar.Size = new Size(792, 26);
			this.viewerToolBar.TabStop = true;
			this.viewerToolBar.TabIndex = 0;
			this.viewerToolBar.ShowItemToolTips = true;
			this.viewerToolBar.GripStyle = ToolStripGripStyle.Hidden;
			this.ToolbarVisible = true;
			this.splitter = new Splitter();
			this.splitter.TabIndex = 1;
			this.splitter.Dock = DockStyle.Left;
			this.splitter.Location = new Point(144, 0);
			this.splitter.Size = new Size(2, 321);
			base.Controls.Add(this.pageView);
			base.Controls.Add(this.splitter);
			base.Controls.Add(this.groupTree);
			base.Controls.Add(this.viewerToolBar);
			this.pageView.InitToolBar();
			this.createStatusBar();
			base.Controls.Add(this.viewerStatusBar);
			this.GroupTreeVisible = true;
			this.splitter.Visible = true;
			this.ToolbarVisible = true;
			this.StatusBarVisible = true;
			base.ResumeLayout(false);
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00006B14 File Offset: 0x00005B14
		private void createStatusBar()
		{
			this.viewerStatusBar = new StatusBar();
			this.StatusBarVisible = true;
			if (this.m_fontStatusBar == null)
			{
				this.m_fontStatusBar = SharedUtils.GetSystemStatusFont(SharedUtils.NonClientMetricsFontType.StatusFont);
			}
			this.viewerStatusBar.Font = this.m_fontStatusBar;
			StatusBarPanel statusBarPanel = new StatusBarPanel();
			StatusBarPanel statusBarPanel2 = new StatusBarPanel();
			StatusBarPanel statusBarPanel3 = new StatusBarPanel();
			statusBarPanel.BeginInit();
			statusBarPanel3.BeginInit();
			statusBarPanel2.BeginInit();
			statusBarPanel.AutoSize = StatusBarPanelAutoSize.Spring;
			statusBarPanel3.AutoSize = StatusBarPanelAutoSize.Spring;
			statusBarPanel2.AutoSize = StatusBarPanelAutoSize.Spring;
			statusBarPanel3.Text = CRViewerSys.GetString("IDS_CURRENT_PAGENUMBER");
			statusBarPanel2.Text = CRViewerSys.GetString("IDS_TOTAL_PAGENUMBER");
			statusBarPanel.Text = CRViewerSys.GetString("IDS_ZOOM_FACTOR_DEFAULT");
			statusBarPanel3.Width = 200;
			statusBarPanel2.Width = 200;
			statusBarPanel.Width = 200;
			this.viewerStatusBar.BackColor = SystemColors.Control;
			this.viewerStatusBar.Size = new Size(792, 26);
			this.viewerStatusBar.Panels.Add(statusBarPanel3);
			this.viewerStatusBar.Panels.Add(statusBarPanel2);
			this.viewerStatusBar.Panels.Add(statusBarPanel);
			this.viewerStatusBar.ShowPanels = true;
			this.viewerStatusBar.SizingGrip = false;
			statusBarPanel.EndInit();
			statusBarPanel3.EndInit();
			statusBarPanel2.EndInit();
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00006C89 File Offset: 0x00005C89
		public virtual void ShowFirstPage()
		{
			this.pageView.ShowFirstPage();
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x00006C98 File Offset: 0x00005C98
		public virtual void ShowNextPage()
		{
			this.pageView.ShowNextPage();
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00006CA7 File Offset: 0x00005CA7
		public virtual void ShowPreviousPage()
		{
			this.pageView.ShowPreviousPage();
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00006CB6 File Offset: 0x00005CB6
		public virtual void ShowLastPage()
		{
			this.pageView.ShowLastPage();
		}

		// Token: 0x060000EA RID: 234 RVA: 0x00006CC5 File Offset: 0x00005CC5
		public virtual void ShowNthPage(int PageNumber)
		{
			this.pageView.ShowNthPage(PageNumber);
		}

		// Token: 0x060000EB RID: 235 RVA: 0x00006CD5 File Offset: 0x00005CD5
		public virtual void ShowGroupTree()
		{
			this.groupTree.ShowGroupTree(this.pageView.GetActiveDocument().DocumentURI);
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060000EC RID: 236 RVA: 0x00006CF4 File Offset: 0x00005CF4
		// (set) Token: 0x060000ED RID: 237 RVA: 0x00006D11 File Offset: 0x00005D11
		[ViewerSysDescription("IDS_DISPLAY_BACKGROUNDEDGE_DESCRIPTION")]
		[Category("Appearance")]
		[Localizable(true)]
		[DefaultValue(true)]
		public bool DisplayBackgroundEdge
		{
			get
			{
				return this.pageView.DisplayBackgroundEdge;
			}
			set
			{
				this.pageView.DisplayBackgroundEdge = value;
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060000EE RID: 238 RVA: 0x00006D24 File Offset: 0x00005D24
		// (set) Token: 0x060000EF RID: 239 RVA: 0x00006D41 File Offset: 0x00005D41
		[Category("Appearance")]
		[ViewerSysDescription("IDS_ENABLE_TOOLTIP_DESCRIPTION")]
		[DefaultValue(true)]
		public bool EnableToolTips
		{
			get
			{
				return this.pageView.EnableToolTips;
			}
			set
			{
				this.pageView.EnableToolTips = value;
				this.viewerToolBar.ShowItemToolTips = value;
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060000F0 RID: 240 RVA: 0x00006D60 File Offset: 0x00005D60
		// (set) Token: 0x060000F1 RID: 241 RVA: 0x00006D78 File Offset: 0x00005D78
		[DefaultValue(true)]
		[Category("Appearance")]
		[ViewerSysDescription("IDS_ENABLE_STATUSBAR_DESCRIPTION")]
		public bool DisplayStatusBar
		{
			get
			{
				return this.StatusBarVisible;
			}
			set
			{
				this.StatusBarVisible = value;
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060000F2 RID: 242 RVA: 0x00006D84 File Offset: 0x00005D84
		// (set) Token: 0x060000F3 RID: 243 RVA: 0x00006D9C File Offset: 0x00005D9C
		internal bool StatusBarVisible
		{
			get
			{
				return this.m_bViewerStatusBarVisible;
			}
			set
			{
				this.m_bViewerStatusBarVisible = value;
				this.ViewerStatusBar.Visible = value;
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060000F4 RID: 244 RVA: 0x00006DB4 File Offset: 0x00005DB4
		// (set) Token: 0x060000F5 RID: 245 RVA: 0x00006DD1 File Offset: 0x00005DD1
		[Browsable(false)]
		public int ActiveViewIndex
		{
			get
			{
				return this.pageView.ActiveViewIndex;
			}
			set
			{
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000F6 RID: 246 RVA: 0x00006DD4 File Offset: 0x00005DD4
		[Browsable(false)]
		public int ViewCount
		{
			get
			{
				return this.pageView.ViewCount;
			}
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00006DF1 File Offset: 0x00005DF1
		public virtual void CloseView(object viewURI)
		{
			this.pageView.CloseView(viewURI);
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00006E01 File Offset: 0x00005E01
		public virtual void PrintReport()
		{
			this.pageView.PrintReport();
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00006E10 File Offset: 0x00005E10
		public virtual void RefreshReport()
		{
			this.pageView.RefreshReport();
			this.enableToolBar(true);
		}

		// Token: 0x060000FA RID: 250 RVA: 0x00006E27 File Offset: 0x00005E27
		public virtual void ExportReport()
		{
			this.pageView.ExportReport();
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00006E38 File Offset: 0x00005E38
		public virtual bool SearchForText(string text)
		{
			return this.pageView.SearchForText(text);
		}

		// Token: 0x060000FC RID: 252 RVA: 0x00006E56 File Offset: 0x00005E56
		public virtual void Zoom(int ZoomLevel)
		{
			this.pageView.Zoom(ZoomLevel);
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00006E68 File Offset: 0x00005E68
		public virtual int GetCurrentPageNumber()
		{
			return this.pageView.GetCurrentPageNumber();
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00006E85 File Offset: 0x00005E85
		public void DrillDownOnGroup(TotallerNodeID groupInfo)
		{
			this.pageView.DrillDownOnGroup(groupInfo);
		}

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x060000FF RID: 255 RVA: 0x00006E95 File Offset: 0x00005E95
		// (remove) Token: 0x06000100 RID: 256 RVA: 0x00006EA5 File Offset: 0x00005EA5
		[ViewerSysDescription("ID_OnSearchDescr")]
		[Category("Action")]
		public event SearchEventHandler Search
		{
			add
			{
				this.pageView.AddOnSearchEvent(value);
			}
			remove
			{
				this.pageView.RemoveOnSearchEvent(value);
			}
		}

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06000101 RID: 257 RVA: 0x00006EB5 File Offset: 0x00005EB5
		// (remove) Token: 0x06000102 RID: 258 RVA: 0x00006EC5 File Offset: 0x00005EC5
		[ViewerSysDescription("ID_OnZoomDescr")]
		[Category("Action")]
		public event ZoomEventHandler ViewZoom
		{
			add
			{
				this.pageView.AddOnZoomEvent(value);
			}
			remove
			{
				this.pageView.RemoveOnZoomEvent(value);
			}
		}

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x06000103 RID: 259 RVA: 0x00006ED5 File Offset: 0x00005ED5
		// (remove) Token: 0x06000104 RID: 260 RVA: 0x00006EE5 File Offset: 0x00005EE5
		[Category("Action")]
		[ViewerSysDescription("ID_OnRefreshDescr")]
		public event RefreshEventHandler ReportRefresh
		{
			add
			{
				this.pageView.AddOnRefreshEvent(value);
			}
			remove
			{
				this.pageView.RemoveOnRefreshEvent(value);
			}
		}

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x06000105 RID: 261 RVA: 0x00006EF5 File Offset: 0x00005EF5
		// (remove) Token: 0x06000106 RID: 262 RVA: 0x00006F05 File Offset: 0x00005F05
		[ViewerSysDescription("ID_OnPageNavigateDescr")]
		[Category("Action")]
		public event NavigateEventHandler Navigate
		{
			add
			{
				this.pageView.AddOnNavigateEvent(value);
			}
			remove
			{
				this.pageView.RemoveOnNavigateEvent(value);
			}
		}

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x06000107 RID: 263 RVA: 0x00006F15 File Offset: 0x00005F15
		// (remove) Token: 0x06000108 RID: 264 RVA: 0x00006F25 File Offset: 0x00005F25
		[ViewerSysDescription("ID_OnDrillDescr")]
		[Category("Action")]
		public event DrillEventHandler Drill
		{
			add
			{
				this.pageView.AddOnDrillEvent(value);
			}
			remove
			{
				this.pageView.RemoveOnDrillEvent(value);
			}
		}

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x06000109 RID: 265 RVA: 0x00006F35 File Offset: 0x00005F35
		// (remove) Token: 0x0600010A RID: 266 RVA: 0x00006F45 File Offset: 0x00005F45
		[Category("Action")]
		[ViewerSysDescription("ID_OnSubreportDrillDownDescr")]
		public event DrillSubreportEventHandler DrillDownSubreport
		{
			add
			{
				this.pageView.AddOnSubreportDrillDownEvent(value);
			}
			remove
			{
				this.pageView.RemoveOnSubreportDrillDownEvent(value);
			}
		}

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x0600010B RID: 267 RVA: 0x00006F58 File Offset: 0x00005F58
		// (remove) Token: 0x0600010C RID: 268 RVA: 0x00006F98 File Offset: 0x00005F98
		[ViewerSysDescription("ID_OnHandleExceptionDescr")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		[Category("Action")]
		public event ExceptionEventHandler HandleException
		{
			add
			{
				if (this.errorEventHandler == null)
				{
					this.errorEventHandler = value;
				}
				else
				{
					this.errorEventHandler = (ExceptionEventHandler)Delegate.Combine(this.errorEventHandler, value);
				}
			}
			remove
			{
				if (this.errorEventHandler != null)
				{
					this.errorEventHandler = (ExceptionEventHandler)Delegate.Remove(this.errorEventHandler, value);
				}
			}
		}

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x0600010D RID: 269 RVA: 0x00006FD0 File Offset: 0x00005FD0
		// (remove) Token: 0x0600010E RID: 270 RVA: 0x00007010 File Offset: 0x00006010
		[Category("Action")]
		[ViewerSysDescription("ID_OnHandleExceptionDescr")]
		public event ExceptionEventHandler Error
		{
			add
			{
				if (this.errorEventHandler == null)
				{
					this.errorEventHandler = value;
				}
				else
				{
					this.errorEventHandler = (ExceptionEventHandler)Delegate.Combine(this.errorEventHandler, value);
				}
			}
			remove
			{
				if (this.errorEventHandler != null)
				{
					this.errorEventHandler = (ExceptionEventHandler)Delegate.Remove(this.errorEventHandler, value);
				}
			}
		}

		// Token: 0x0600010F RID: 271 RVA: 0x00007048 File Offset: 0x00006048
		internal void FireHandleExceptionEvent(object eventSource, ExceptionEventArgs ev)
		{
			if (ev != null && eventSource != null)
			{
				if (this.errorEventHandler != null)
				{
					this.errorEventHandler(eventSource, ev);
				}
			}
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00007084 File Offset: 0x00006084
		internal bool HandleExceptionEvent(object eventSource, Exception e)
		{
			return this.HandleExceptionEvent(eventSource, e, false);
		}

		// Token: 0x06000111 RID: 273 RVA: 0x000070A0 File Offset: 0x000060A0
		internal bool HandleExceptionEvent(object eventSource, Exception e, bool suppressMessage)
		{
			ExceptionEventArgs exceptionEventArgs = new ExceptionEventArgs(e);
			this.FireHandleExceptionEvent(eventSource, exceptionEventArgs);
			if (exceptionEventArgs != null && !exceptionEventArgs.Handled)
			{
				string text = string.Empty;
				if (!suppressMessage)
				{
					text = e.Message;
				}
				if (exceptionEventArgs.UserData != null && exceptionEventArgs.UserData is string)
				{
					text = (string)exceptionEventArgs.UserData;
				}
				if (text != null && text.Length > 0)
				{
					MessageBox.Show(text, CRViewerSys.GetString("IDS_MSG_TITLE"), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
			}
			return exceptionEventArgs != null && exceptionEventArgs.Handled;
		}

		// Token: 0x06000112 RID: 274 RVA: 0x00007150 File Offset: 0x00006150
		internal void ExceptionEventAdapter(object source, ExceptionEventArgs e)
		{
			if (e != null && source != null)
			{
				if (this.errorEventHandler != null)
				{
					ExceptionEventArgs exceptionEventArgs = new ExceptionEventArgs(e.Exception);
					this.errorEventHandler(source, exceptionEventArgs);
					e.Handled = exceptionEventArgs.Handled;
					e.UserData = exceptionEventArgs.UserData;
				}
			}
		}

		// Token: 0x06000113 RID: 275 RVA: 0x000071B8 File Offset: 0x000061B8
		protected override void OnCreateControl()
		{
			this.viewerStatusBar.Height = 20;
			this.viewerStatusBar.Invalidate();
			this.m_bControlCreated = false;
			if (this.groupTree != null)
			{
				this.groupTree.Click += this.FireClick;
				this.groupTree.DoubleClick += this.FireDoubleClick;
			}
			if (this.pageView != null)
			{
				this.pageView.Click += this.FireClick;
				this.pageView.DoubleClick += this.FireDoubleClick;
			}
			base.OnCreateControl();
			this.m_bControlCreated = true;
			this.m_bReportSourceChanged = true;
		}

		// Token: 0x06000114 RID: 276 RVA: 0x0000727C File Offset: 0x0000627C
		protected override void OnPaint(PaintEventArgs evtArgs)
		{
			if (!this.m_bPainting)
			{
				try
				{
					this.m_bPainting = true;
					if (base.DesignMode && this.m_bAlreadyCallingRptClientDoc)
					{
						return;
					}
					LocalDataStoreSlot namedDataSlot = Thread.GetNamedDataSlot("DisablePaint");
					if (Thread.GetData(namedDataSlot) is bool)
					{
						if (Convert.ToBoolean(Thread.GetData(namedDataSlot)))
						{
							base.OnPaint(evtArgs);
							return;
						}
					}
					if (this.m_bReportSourceChanged)
					{
						this.m_bAlreadyCallingRptClientDoc = true;
						try
						{
							this.ShowReport();
							this.m_bReportSourceChanged = false;
						}
						finally
						{
							this.m_bAlreadyCallingRptClientDoc = false;
						}
					}
				}
				finally
				{
					this.m_bPainting = false;
				}
			}
			base.OnPaint(evtArgs);
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00007364 File Offset: 0x00006364
		private void FireClick(object sender, EventArgs e)
		{
			this.OnClick(e);
		}

		// Token: 0x06000116 RID: 278 RVA: 0x0000736F File Offset: 0x0000636F
		private void FireDoubleClick(object sender, EventArgs e)
		{
			this.OnDoubleClick(e);
		}

		// Token: 0x06000117 RID: 279 RVA: 0x0000737C File Offset: 0x0000637C
		[DummyPermission(SecurityAction.Demand)]
		protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
		{
			if (keyData == (Keys)131142)
			{
				if (this.pageView != null)
				{
					this.pageView.SearchText();
					return true;
				}
			}
			return base.ProcessCmdKey(ref msg, keyData);
		}

		// Token: 0x06000118 RID: 280 RVA: 0x000073C8 File Offset: 0x000063C8
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		protected override void WndProc(ref Message msg)
		{
			if (!base.Disposing && !base.IsDisposed)
			{
				try
				{
					base.WndProc(ref msg);
				}
				catch
				{
					if (!base.Disposing && !base.IsDisposed)
					{
						throw;
					}
				}
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000119 RID: 281 RVA: 0x00007428 File Offset: 0x00006428
		// (set) Token: 0x0600011A RID: 282 RVA: 0x00007440 File Offset: 0x00006440
		[Browsable(false)]
		[DesignOnly(true)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string DesignTimeWinFormDirectory
		{
			get
			{
				return this.m_sDesignTimeWinFormDirectory;
			}
			set
			{
				this.m_sDesignTimeWinFormDirectory = value;
			}
		}

		// Token: 0x0600011B RID: 283 RVA: 0x0000744C File Offset: 0x0000644C
		private void ShowReport()
		{
			if (!base.DesignMode || !(this.ReportSource is EnterpriseReport))
			{
				if (this.pageView != null)
				{
					this.pageView.InitializeDocument();
					if (this.m_bControlCreated)
					{
						bool flag = this.pageView.ShowFirstPageEx();
						if (!flag)
						{
							this.enableToolBar(false);
						}
						if (this.groupTree != null && flag)
						{
							this.ShowGroupTree();
						}
					}
				}
			}
		}

		// Token: 0x04000030 RID: 48
		private PageView pageView = null;

		// Token: 0x04000031 RID: 49
		private ReportGroupTree groupTree = null;

		// Token: 0x04000032 RID: 50
		private Splitter splitter = null;

		// Token: 0x04000033 RID: 51
		private ToolStrip viewerToolBar = null;

		// Token: 0x04000034 RID: 52
		private StatusBar viewerStatusBar = null;

		// Token: 0x04000035 RID: 53
		private Font m_fontStatusBar = null;

		// Token: 0x04000036 RID: 54
		private string selectionFormula = string.Empty;

		// Token: 0x04000037 RID: 55
		private string viewTimeSelectionFormula = string.Empty;

		// Token: 0x04000038 RID: 56
		private ParameterFields parameterFieldInfo = null;

		// Token: 0x04000039 RID: 57
		private TableLogOnInfos logOnInfo = null;

		// Token: 0x0400003A RID: 58
		private string m_sReportSourceClassFactoryName = ReportSourceFactory.DEFAULT_REPORTSOURCEFACTORYCLASSNAME;

		// Token: 0x0400003B RID: 59
		private object m_enterpriseLogon = null;

		// Token: 0x0400003C RID: 60
		private Point splitterPosition;

		// Token: 0x0400003D RID: 61
		private object reportSource = null;

		// Token: 0x0400003E RID: 62
		private int reportSourceAccessCount = 0;

		// Token: 0x0400003F RID: 63
		private bool m_bReportSourceChanged = false;

		// Token: 0x04000040 RID: 64
		private bool m_bAlreadyCallingRptClientDoc = false;

		// Token: 0x04000041 RID: 65
		private bool m_bControlCreated = false;

		// Token: 0x04000042 RID: 66
		private string m_sDesignTimeWinFormDirectory = string.Empty;

		// Token: 0x04000043 RID: 67
		private ExceptionEventHandler errorEventHandler = null;

		// Token: 0x04000044 RID: 68
		private bool m_bGroupTreeVisible = true;

		// Token: 0x04000045 RID: 69
		private bool m_bViewerToolBarVisible = true;

		// Token: 0x04000046 RID: 70
		private bool m_bViewerStatusBarVisible = true;

		// Token: 0x04000047 RID: 71
		private bool m_bPainting = false;
	}
}
