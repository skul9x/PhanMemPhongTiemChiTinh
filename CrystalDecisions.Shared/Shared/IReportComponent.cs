using System;

namespace CrystalDecisions.Shared
{
	// Token: 0x02000006 RID: 6
	[CLSCompliant(true)]
	public interface IReportComponent
	{
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600000E RID: 14
		// (set) Token: 0x0600000F RID: 15
		string WebServiceUrl { get; set; }

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000010 RID: 16
		// (set) Token: 0x06000011 RID: 17
		IReportSource ReportSource { get; set; }

		// Token: 0x06000012 RID: 18
		string ToUri();

		// Token: 0x06000013 RID: 19
		NameValuePairs GetExtraData();

		// Token: 0x06000014 RID: 20
		void SetExtraData(NameValuePairs collection);

		// Token: 0x06000015 RID: 21
		void UpdateDataWithResponse(ResponseContext response, out bool bUriUpdated);
	}
}
