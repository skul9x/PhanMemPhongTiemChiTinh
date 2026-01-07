using System;
using System.ComponentModel.Design;
using CrystalDecisions.VSDesigner;

namespace CrystalDecisions.Web.Design.Microsoft
{
	// Token: 0x02000031 RID: 49
	internal class ReportViewerActionList : DesignerActionList
	{
		// Token: 0x060001F4 RID: 500 RVA: 0x0000FCF8 File Offset: 0x0000ECF8
		public ReportViewerActionList(VSReportViewerDesignerHelper helper) : base(helper.Designer.Component)
		{
			this.m_helper = helper;
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060001F5 RID: 501 RVA: 0x0000FD1C File Offset: 0x0000ED1C
		// (set) Token: 0x060001F6 RID: 502 RVA: 0x0000FD39 File Offset: 0x0000ED39
		public bool EnableToolbar
		{
			get
			{
				return this.m_helper.EnableToolbar;
			}
			set
			{
				this.m_helper.EnableToolbar = value;
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060001F7 RID: 503 RVA: 0x0000FD4C File Offset: 0x0000ED4C
		// (set) Token: 0x060001F8 RID: 504 RVA: 0x0000FD69 File Offset: 0x0000ED69
		public bool EnableGroupTree
		{
			get
			{
				return this.m_helper.EnableGroupTree;
			}
			set
			{
				this.m_helper.EnableGroupTree = value;
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060001F9 RID: 505 RVA: 0x0000FD7C File Offset: 0x0000ED7C
		// (set) Token: 0x060001FA RID: 506 RVA: 0x0000FD99 File Offset: 0x0000ED99
		public bool EnableReportView
		{
			get
			{
				return this.m_helper.EnableReportView;
			}
			set
			{
				this.m_helper.EnableReportView = value;
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060001FB RID: 507 RVA: 0x0000FDAC File Offset: 0x0000EDAC
		// (set) Token: 0x060001FC RID: 508 RVA: 0x0000FDC9 File Offset: 0x0000EDC9
		public bool EnableDatabaseLogonPrompt
		{
			get
			{
				return this.m_helper.EnableDatabaseLogonPrompt;
			}
			set
			{
				this.m_helper.EnableDatabaseLogonPrompt = value;
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060001FD RID: 509 RVA: 0x0000FDDC File Offset: 0x0000EDDC
		// (set) Token: 0x060001FE RID: 510 RVA: 0x0000FDF9 File Offset: 0x0000EDF9
		public bool EnableParameterPrompt
		{
			get
			{
				return this.m_helper.EnableParameterPrompt;
			}
			set
			{
				this.m_helper.EnableParameterPrompt = value;
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060001FF RID: 511 RVA: 0x0000FE0C File Offset: 0x0000EE0C
		// (set) Token: 0x06000200 RID: 512 RVA: 0x0000FE29 File Offset: 0x0000EE29
		public bool ReuseParameterValuesOnRefresh
		{
			get
			{
				return this.m_helper.ReuseParameterValuesOnRefresh;
			}
			set
			{
				this.m_helper.ReuseParameterValuesOnRefresh = value;
			}
		}

		// Token: 0x06000201 RID: 513 RVA: 0x0000FE3C File Offset: 0x0000EE3C
		public override DesignerActionItemCollection GetSortedActionItems()
		{
			return new DesignerActionItemCollection
			{
				new DesignerActionPropertyItem(ReportViewerActionList.ENABLE_TOOLBAR_MEMBER_NAME, ReportViewerActionList.ENABLE_TOOLBAR_DISPLAY_NAME, ReportViewerActionList.CATEGORY_APPEARANCE, ReportViewerActionList.ENABLE_TOOLBAR_DESC),
				new DesignerActionPropertyItem(ReportViewerActionList.ENABLE_GROUPTREE_MEMBER_NAME, ReportViewerActionList.ENABLE_GROUPTREE_DISPLAY_NAME, ReportViewerActionList.CATEGORY_APPEARANCE, ReportViewerActionList.ENABLE_GROUPTREE_DESC),
				new DesignerActionPropertyItem(ReportViewerActionList.ENABLE_REPORTVIEW_MEMBER_NAME, ReportViewerActionList.ENABLE_REPORTVIEW_DISPLAY_NAME, ReportViewerActionList.CATEGORY_APPEARANCE, ReportViewerActionList.ENABLE_REPORTVIEW_DESC),
				new DesignerActionPropertyItem(ReportViewerActionList.ENABLE_LOGON_PROMPT_MEMBER_NAME, ReportViewerActionList.ENABLE_LOGON_PROMPT_DISPLAY_NAME, ReportViewerActionList.CATEGORY_BEHAVIOR, ReportViewerActionList.ENABLE_LOGON_PROMPT_DESC),
				new DesignerActionPropertyItem(ReportViewerActionList.ENABLE_PARAM_PROMPT_MEMBER_NAME, ReportViewerActionList.ENABLE_PARAM_PROMPT_DISPLAY_NAME, ReportViewerActionList.CATEGORY_BEHAVIOR, ReportViewerActionList.ENABLE_PARAM_PROMPT_DESC),
				new DesignerActionPropertyItem(ReportViewerActionList.ENABLE_REUSE_PARAM_VALUE_MEMBER_NAME, ReportViewerActionList.ENABLE_REUSE_PARAM_VALUE_DISPLAY_NAME, ReportViewerActionList.CATEGORY_BEHAVIOR, ReportViewerActionList.ENABLE_REUSE_PARAM_VALUE_DESC)
			};
		}

		// Token: 0x040001BB RID: 443
		private VSReportViewerDesignerHelper m_helper = null;

		// Token: 0x040001BC RID: 444
		private static readonly string CATEGORY_APPEARANCE = VSShellSys.GetString("ID_CATEGORY_APPEARANCE");

		// Token: 0x040001BD RID: 445
		private static readonly string CATEGORY_BEHAVIOR = VSShellSys.GetString("ID_CATEGORY_BEHAVIOR");

		// Token: 0x040001BE RID: 446
		private static readonly string ENABLE_TOOLBAR_MEMBER_NAME = "EnableToolbar";

		// Token: 0x040001BF RID: 447
		private static readonly string ENABLE_TOOLBAR_DISPLAY_NAME = VSShellSys.GetString("ID_ENABLE_TOOLBAR_DISPLAYNAME");

		// Token: 0x040001C0 RID: 448
		private static readonly string ENABLE_TOOLBAR_DESC = VSShellSys.GetString("ID_ENABLE_TOOLBAR_DESCR");

		// Token: 0x040001C1 RID: 449
		private static readonly string ENABLE_GROUPTREE_MEMBER_NAME = "EnableGroupTree";

		// Token: 0x040001C2 RID: 450
		private static readonly string ENABLE_GROUPTREE_DISPLAY_NAME = VSShellSys.GetString("ID_ENABLE_GROUPTREE_DISPLAYNAME");

		// Token: 0x040001C3 RID: 451
		private static readonly string ENABLE_GROUPTREE_DESC = VSShellSys.GetString("ID_ENABLE_GROUPTREE_DESCR");

		// Token: 0x040001C4 RID: 452
		private static readonly string ENABLE_REPORTVIEW_MEMBER_NAME = "EnableReportView";

		// Token: 0x040001C5 RID: 453
		private static readonly string ENABLE_REPORTVIEW_DISPLAY_NAME = VSShellSys.GetString("ID_ENABLE_REPORTVIEW_DISPLAYNAME");

		// Token: 0x040001C6 RID: 454
		private static readonly string ENABLE_REPORTVIEW_DESC = VSShellSys.GetString("ID_ENABLE_REPORTVIEW_DESCR");

		// Token: 0x040001C7 RID: 455
		private static readonly string ENABLE_LOGON_PROMPT_MEMBER_NAME = "EnableDatabaseLogonPrompt";

		// Token: 0x040001C8 RID: 456
		private static readonly string ENABLE_LOGON_PROMPT_DISPLAY_NAME = VSShellSys.GetString("ID_ENABLE_LOGON_PROMPT_DISPLAYNAME");

		// Token: 0x040001C9 RID: 457
		private static readonly string ENABLE_LOGON_PROMPT_DESC = VSShellSys.GetString("ID_ENABLE_LOGON_PROMPT_DESCR");

		// Token: 0x040001CA RID: 458
		private static readonly string ENABLE_PARAM_PROMPT_MEMBER_NAME = "EnableParameterPrompt";

		// Token: 0x040001CB RID: 459
		private static readonly string ENABLE_PARAM_PROMPT_DISPLAY_NAME = VSShellSys.GetString("ID_ENABLE_PARAM_PROMPT_DISPLAYNAME");

		// Token: 0x040001CC RID: 460
		private static readonly string ENABLE_PARAM_PROMPT_DESC = VSShellSys.GetString("ID_ENABLE_PARAM_PROMPT_DESCR");

		// Token: 0x040001CD RID: 461
		private static readonly string ENABLE_REUSE_PARAM_VALUE_MEMBER_NAME = "ReuseParameterValuesOnRefresh";

		// Token: 0x040001CE RID: 462
		private static readonly string ENABLE_REUSE_PARAM_VALUE_DISPLAY_NAME = VSShellSys.GetString("ID_REUSE_PARAM_VALUE_DISPLAYNAME");

		// Token: 0x040001CF RID: 463
		private static readonly string ENABLE_REUSE_PARAM_VALUE_DESC = VSShellSys.GetString("ID_REUSE_PARAM_VALUE_DESCR");
	}
}
