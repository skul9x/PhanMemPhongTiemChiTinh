using System;
using CrystalDecisions.Enterprise;

namespace CrystalDecisions.ReportAppServer
{
	// Token: 0x02000047 RID: 71
	public interface IReportID
	{
		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x06000225 RID: 549
		// (set) Token: 0x06000226 RID: 550
		InternalEnterpriseLogonInfo EnterpriseLogonInfo { get; set; }

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x06000227 RID: 551
		// (set) Token: 0x06000228 RID: 552
		EnterpriseSession EnterpriseSession { get; set; }

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x06000229 RID: 553
		// (set) Token: 0x0600022A RID: 554
		string FileName { get; set; }

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x0600022B RID: 555
		// (set) Token: 0x0600022C RID: 556
		string ReportAppServer { get; set; }
	}
}
