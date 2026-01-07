using System;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace CrystalDecisions.ReportSource
{
	// Token: 0x02000004 RID: 4
	public interface ICachedReport
	{
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600001B RID: 27
		// (set) Token: 0x0600001C RID: 28
		bool IsCacheable { get; set; }

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600001D RID: 29
		// (set) Token: 0x0600001E RID: 30
		bool ShareDBLogonInfo { get; set; }

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600001F RID: 31
		// (set) Token: 0x06000020 RID: 32
		TimeSpan CacheTimeOut { get; set; }

		// Token: 0x06000021 RID: 33
		ReportDocument CreateReport();

		// Token: 0x06000022 RID: 34
		string GetCustomizedCacheKey(RequestContext request);
	}
}
