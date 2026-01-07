using System;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x020001CC RID: 460
	public class PageInfo
	{
		// Token: 0x17000294 RID: 660
		// (get) Token: 0x060009CB RID: 2507 RVA: 0x000217AC File Offset: 0x000207AC
		// (set) Token: 0x060009CC RID: 2508 RVA: 0x000217C4 File Offset: 0x000207C4
		public string ReportName
		{
			get
			{
				return this.m_ReportName;
			}
			set
			{
				this.m_ReportName = value;
			}
		}

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x060009CD RID: 2509 RVA: 0x000217D0 File Offset: 0x000207D0
		// (set) Token: 0x060009CE RID: 2510 RVA: 0x000217E8 File Offset: 0x000207E8
		public TotallerNodeID DrillDownInfo
		{
			get
			{
				return this.m_DrillDownInfo;
			}
			set
			{
				this.m_DrillDownInfo = value;
			}
		}

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x060009CF RID: 2511 RVA: 0x000217F4 File Offset: 0x000207F4
		// (set) Token: 0x060009D0 RID: 2512 RVA: 0x0002180C File Offset: 0x0002080C
		public SubreportContext SubreportContext
		{
			get
			{
				return this.m_SubreportContext;
			}
			set
			{
				this.m_SubreportContext = value;
			}
		}

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x060009D1 RID: 2513 RVA: 0x00021818 File Offset: 0x00020818
		// (set) Token: 0x060009D2 RID: 2514 RVA: 0x00021830 File Offset: 0x00020830
		public string ReportTitle
		{
			get
			{
				return this.m_sReportTitle;
			}
			set
			{
				this.m_sReportTitle = value;
			}
		}

		// Token: 0x040010BD RID: 4285
		private string m_ReportName = null;

		// Token: 0x040010BE RID: 4286
		private TotallerNodeID m_DrillDownInfo = null;

		// Token: 0x040010BF RID: 4287
		private SubreportContext m_SubreportContext = null;

		// Token: 0x040010C0 RID: 4288
		private string m_sReportTitle = null;
	}
}
