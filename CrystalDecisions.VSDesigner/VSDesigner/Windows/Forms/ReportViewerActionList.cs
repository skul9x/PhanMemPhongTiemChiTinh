using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using CrystalDecisions.Windows.Forms;

namespace CrystalDecisions.VSDesigner.Windows.Forms
{
	// Token: 0x02000032 RID: 50
	internal class ReportViewerActionList : DesignerActionList
	{
		// Token: 0x06000203 RID: 515 RVA: 0x00010034 File Offset: 0x0000F034
		public ReportViewerActionList(ReportViewerDesigner designer) : base(designer.Component)
		{
			this.m_Designer = designer;
			this.designerActionUISvc = (base.GetService(typeof(DesignerActionUIService)) as DesignerActionUIService);
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000204 RID: 516 RVA: 0x00010080 File Offset: 0x0000F080
		// (set) Token: 0x06000205 RID: 517 RVA: 0x000100A2 File Offset: 0x0000F0A2
		public bool DisplayToolbar
		{
			get
			{
				return this.m_Designer.Viewer.DisplayToolbar;
			}
			set
			{
				this.SetViewerProperty(ReportViewerActionList.ENABLE_TOOLBAR_MEMBER_NAME, value);
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000206 RID: 518 RVA: 0x000100B8 File Offset: 0x0000F0B8
		// (set) Token: 0x06000207 RID: 519 RVA: 0x000100DA File Offset: 0x0000F0DA
		public bool DisplayGroupTree
		{
			get
			{
				return this.m_Designer.Viewer.DisplayGroupTree;
			}
			set
			{
				this.SetViewerProperty(ReportViewerActionList.ENABLE_GROUPTREE_MEMBER_NAME, value);
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000208 RID: 520 RVA: 0x000100F0 File Offset: 0x0000F0F0
		// (set) Token: 0x06000209 RID: 521 RVA: 0x00010112 File Offset: 0x0000F112
		public bool DisplayStatusBar
		{
			get
			{
				return this.m_Designer.Viewer.DisplayStatusBar;
			}
			set
			{
				this.SetViewerProperty(ReportViewerActionList.ENABLE_STATUSBAR_MEMBER_NAME, value);
			}
		}

		// Token: 0x0600020A RID: 522 RVA: 0x00010128 File Offset: 0x0000F128
		private void SetViewerProperty(string PropertyName, object Value)
		{
			PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(typeof(CrystalReportViewer));
			if (properties != null)
			{
				PropertyDescriptor propertyDescriptor = properties.Find(PropertyName, true);
				if (propertyDescriptor != null)
				{
					propertyDescriptor.SetValue(this.m_Designer.Viewer, Value);
				}
			}
		}

		// Token: 0x0600020B RID: 523 RVA: 0x00010176 File Offset: 0x0000F176
		public void CreateReport()
		{
			this.m_Designer.OnCreateReportSource(null, EventArgs.Empty);
			this.designerActionUISvc.Refresh(base.Component);
		}

		// Token: 0x0600020C RID: 524 RVA: 0x0001019D File Offset: 0x0000F19D
		public void BrowseReport()
		{
			this.m_Designer.OnBrowseReportSource(null, EventArgs.Empty);
			this.designerActionUISvc.Refresh(base.Component);
		}

		// Token: 0x0600020D RID: 525 RVA: 0x000101C4 File Offset: 0x0000F1C4
		public void EditReport()
		{
			this.m_Designer.OnEditReportSource(null, EventArgs.Empty);
		}

		// Token: 0x0600020E RID: 526 RVA: 0x000101D9 File Offset: 0x0000F1D9
		public void ClearReport()
		{
			this.m_Designer.OnClearReportSource(null, EventArgs.Empty);
			this.designerActionUISvc.Refresh(base.Component);
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x0600020F RID: 527 RVA: 0x00010200 File Offset: 0x0000F200
		private object ReportSource
		{
			get
			{
				object result;
				if (this.m_Designer != null && this.m_Designer.Viewer != null)
				{
					result = this.m_Designer.Viewer.ReportSource;
				}
				else
				{
					result = null;
				}
				return result;
			}
		}

		// Token: 0x06000210 RID: 528 RVA: 0x00010244 File Offset: 0x0000F244
		public override DesignerActionItemCollection GetSortedActionItems()
		{
			DesignerActionItemCollection designerActionItemCollection = new DesignerActionItemCollection();
			EnumProjLang projLang = EnumProjLang.Unknown;
			if (this.m_Designer.Component != null && this.m_Designer.Component.Site != null)
			{
				projLang = DesignerUtils.GetCurrentProjLang(this.m_Designer.Component.Site);
			}
			if (DesignerUtils.CanCreateStronglyTypedReports(projLang))
			{
				designerActionItemCollection.Add(new DesignerActionMethodItem(this, "CreateReport", VSShellSys.GetString("IDS_TASK_CREATE_REPORTSOURCE_TEXT"), "CreateReport", VSShellSys.GetString("IDS_TASK_CREATE_REPORTSOURCE_DESCRIPTION")));
			}
			designerActionItemCollection.Add(new DesignerActionMethodItem(this, "BrowseReport", VSShellSys.GetString("IDS_TASK_BROWSE_REPORTSOURCE_TEXT"), "ConfigureReport", VSShellSys.GetString("IDS_TASK_BROWSE_REPORTSOURCE_DESCRIPTION")));
			if (this.ReportSource != null)
			{
				designerActionItemCollection.Add(new DesignerActionMethodItem(this, "ClearReport", VSShellSys.GetString("IDS_TASK_CLEAR_REPORTSOURCE_TEXT"), "ConfigureReport", VSShellSys.GetString("IDS_TASK_CLEAR_REPORTSOURCE_DESCRIPTION")));
			}
			if (this.ReportSource != null)
			{
				designerActionItemCollection.Add(new DesignerActionMethodItem(this, "EditReport", VSShellSys.GetString("IDS_TASK_EDIT_REPORTSOURCE_TEXT"), "CreateReport", VSShellSys.GetString("IDS_TASK_EDIT_REPORTSOURCE_DESCRIPTION")));
			}
			designerActionItemCollection.Add(new DesignerActionPropertyItem(ReportViewerActionList.ENABLE_TOOLBAR_MEMBER_NAME, ReportViewerActionList.ENABLE_TOOLBAR_DISPLAY_NAME, ReportViewerActionList.CATEGORY_APPEARANCE, ReportViewerActionList.ENABLE_TOOLBAR_DESC));
			designerActionItemCollection.Add(new DesignerActionPropertyItem(ReportViewerActionList.ENABLE_GROUPTREE_MEMBER_NAME, ReportViewerActionList.ENABLE_GROUPTREE_DISPLAY_NAME, ReportViewerActionList.CATEGORY_APPEARANCE, ReportViewerActionList.ENABLE_GROUPTREE_DESC));
			designerActionItemCollection.Add(new DesignerActionPropertyItem(ReportViewerActionList.ENABLE_STATUSBAR_MEMBER_NAME, ReportViewerActionList.ENABLE_STATUSBAR_DISPLAY_NAME, ReportViewerActionList.CATEGORY_APPEARANCE, ReportViewerActionList.ENABLE_STATUSBAR_DESC));
			return designerActionItemCollection;
		}

		// Token: 0x040001D0 RID: 464
		private const string CREATE_REPORT_CATEGORY = "CreateReport";

		// Token: 0x040001D1 RID: 465
		private const string CONFIGURE_REPORT_CATEGORY = "ConfigureReport";

		// Token: 0x040001D2 RID: 466
		private ReportViewerDesigner m_Designer = null;

		// Token: 0x040001D3 RID: 467
		private DesignerActionUIService designerActionUISvc = null;

		// Token: 0x040001D4 RID: 468
		private static readonly string CATEGORY_APPEARANCE = VSShellSys.GetString("ID_CATEGORY_APPEARANCE");

		// Token: 0x040001D5 RID: 469
		private static readonly string CATEGORY_BEHAVIOR = VSShellSys.GetString("ID_CATEGORY_BEHAVIOR");

		// Token: 0x040001D6 RID: 470
		private static readonly string ENABLE_TOOLBAR_MEMBER_NAME = "DisplayToolbar";

		// Token: 0x040001D7 RID: 471
		private static readonly string ENABLE_TOOLBAR_DISPLAY_NAME = VSShellSys.GetString("ID_DISPLAY_TOOLBAR_DISPLAYNAME");

		// Token: 0x040001D8 RID: 472
		private static readonly string ENABLE_TOOLBAR_DESC = VSShellSys.GetString("ID_DISPLAY_TOOLBAR_DESCR");

		// Token: 0x040001D9 RID: 473
		private static readonly string ENABLE_GROUPTREE_MEMBER_NAME = "DisplayGroupTree";

		// Token: 0x040001DA RID: 474
		private static readonly string ENABLE_GROUPTREE_DISPLAY_NAME = VSShellSys.GetString("ID_DISPLAY_GROUPTREE_DISPLAYNAME");

		// Token: 0x040001DB RID: 475
		private static readonly string ENABLE_GROUPTREE_DESC = VSShellSys.GetString("ID_DISPLAY_GROUPTREE_DESCR");

		// Token: 0x040001DC RID: 476
		private static readonly string ENABLE_STATUSBAR_MEMBER_NAME = "DisplayStatusBar";

		// Token: 0x040001DD RID: 477
		private static readonly string ENABLE_STATUSBAR_DISPLAY_NAME = VSShellSys.GetString("ID_DISPLAY_STATUSBAR_DISPLAYNAME");

		// Token: 0x040001DE RID: 478
		private static readonly string ENABLE_STATUSBAR_DESC = VSShellSys.GetString("ID_DISPLAY_STATUSBAR_DESCR");
	}
}
