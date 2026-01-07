using System;
using System.ComponentModel.Design;
using CrystalDecisions.VSDesigner;

namespace CrystalDecisions.Web.Design.Microsoft
{
	// Token: 0x02000030 RID: 48
	internal class ReportSourceActionList : DesignerActionList
	{
		// Token: 0x060001EF RID: 495 RVA: 0x0000FB87 File Offset: 0x0000EB87
		public ReportSourceActionList(ReportSourceDesigner designer) : base(designer.Component)
		{
			this.m_designer = designer;
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x0000FBA8 File Offset: 0x0000EBA8
		public virtual void Configure()
		{
			if (this.m_designer != null)
			{
				this.m_designer.Configure();
			}
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x0000FBD0 File Offset: 0x0000EBD0
		public virtual void Edit()
		{
			if (this.m_designer != null)
			{
				this.m_designer.Edit();
			}
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x0000FBF8 File Offset: 0x0000EBF8
		public override DesignerActionItemCollection GetSortedActionItems()
		{
			DesignerActionItemCollection designerActionItemCollection = new DesignerActionItemCollection();
			designerActionItemCollection.Add(new DesignerActionMethodItem(this, ReportSourceActionList.CONFIGURE_REPORT_SRC_MEMBER_NAME, ReportSourceActionList.CONFIGURE_REPORT_SRC_DISPLAY_NAME, ReportSourceActionList.CATEGORY_DATA, ReportSourceActionList.CONFIGURE_REPORT_SRC_DESC, true));
			Report report = this.m_designer.ReportSource.Report;
			if (report != null && report.FileName != null && report.FileName.Length > 0)
			{
				designerActionItemCollection.Add(new DesignerActionMethodItem(this, ReportSourceActionList.EDIT_REPORT_SRC_MEMBER_NAME, ReportSourceActionList.EDIT_REPORT_SRC_DISPLAY_NAME, ReportSourceActionList.CATEGORY_DATA, ReportSourceActionList.EDIT_REPORT_SRC_DESC, true));
			}
			return designerActionItemCollection;
		}

		// Token: 0x040001B3 RID: 435
		private ReportSourceDesigner m_designer = null;

		// Token: 0x040001B4 RID: 436
		private static readonly string CATEGORY_DATA = VSShellSys.GetString("ID_CATEGORY_DATA");

		// Token: 0x040001B5 RID: 437
		private static readonly string CONFIGURE_REPORT_SRC_MEMBER_NAME = "Configure";

		// Token: 0x040001B6 RID: 438
		private static readonly string CONFIGURE_REPORT_SRC_DISPLAY_NAME = VSShellSys.GetString("ID_REPORT_SOURCE_DISPLAYNAME");

		// Token: 0x040001B7 RID: 439
		private static readonly string CONFIGURE_REPORT_SRC_DESC = VSShellSys.GetString("ID_REPORT_SOURCE_DESCR");

		// Token: 0x040001B8 RID: 440
		private static readonly string EDIT_REPORT_SRC_MEMBER_NAME = "Edit";

		// Token: 0x040001B9 RID: 441
		private static readonly string EDIT_REPORT_SRC_DISPLAY_NAME = VSShellSys.GetString("ID_EDIT_REPORT_DISPLAYNAME");

		// Token: 0x040001BA RID: 442
		private static readonly string EDIT_REPORT_SRC_DESC = VSShellSys.GetString("ID_EDIT_REPORT_DESCR");
	}
}
