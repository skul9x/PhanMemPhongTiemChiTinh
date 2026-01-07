using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using CrystalDecisions.VSDesigner;

namespace CrystalDecisions.Web.Design.Microsoft
{
	// Token: 0x0200002F RID: 47
	internal class ReportSourceBoundActionList : DesignerActionList
	{
		// Token: 0x060001EA RID: 490 RVA: 0x0000FA85 File Offset: 0x0000EA85
		public ReportSourceBoundActionList(VSReportSourceBoundDesignerHelper helper) : base(helper.Designer.Component)
		{
			this.m_helper = helper;
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060001EB RID: 491 RVA: 0x0000FAAC File Offset: 0x0000EAAC
		// (set) Token: 0x060001EC RID: 492 RVA: 0x0000FAE8 File Offset: 0x0000EAE8
		[TypeConverter(typeof(ReportSourceIDConverter))]
		public string ReportSourceID
		{
			get
			{
				string result;
				if (string.IsNullOrEmpty(this.m_helper.ReportSourceID))
				{
					result = ReportSourceBoundActionList.REPORT_SOURCE_ID_NONE;
				}
				else
				{
					result = this.m_helper.ReportSourceID;
				}
				return result;
			}
			set
			{
				this.m_helper.ReportSourceID = value;
			}
		}

		// Token: 0x060001ED RID: 493 RVA: 0x0000FAF8 File Offset: 0x0000EAF8
		public override DesignerActionItemCollection GetSortedActionItems()
		{
			return new DesignerActionItemCollection
			{
				new DesignerActionPropertyItem(ReportSourceBoundActionList.REPORT_SOURCE_ID_MEMBER_NAME, ReportSourceBoundActionList.REPORT_SOURCE_ID_DISPLAY_NAME, ReportSourceBoundActionList.CATEGORY_DATA, ReportSourceBoundActionList.REPORT_SOURCE_ID_DESC)
			};
		}

		// Token: 0x040001AD RID: 429
		private VSReportSourceBoundDesignerHelper m_helper = null;

		// Token: 0x040001AE RID: 430
		private static readonly string CATEGORY_DATA = VSShellSys.GetString("ID_CATEGORY_DATA");

		// Token: 0x040001AF RID: 431
		private static readonly string REPORT_SOURCE_ID_MEMBER_NAME = "ReportSourceID";

		// Token: 0x040001B0 RID: 432
		private static readonly string REPORT_SOURCE_ID_DISPLAY_NAME = VSShellSys.GetString("ID_REPORT_SOURCE_ID_DISPLAYNAME");

		// Token: 0x040001B1 RID: 433
		private static readonly string REPORT_SOURCE_ID_DESC = VSShellSys.GetString("ID_REPORT_SOURCE_ID_DESCR");

		// Token: 0x040001B2 RID: 434
		private static readonly string REPORT_SOURCE_ID_NONE = VSShellSys.GetString("ID_NONE");
	}
}
