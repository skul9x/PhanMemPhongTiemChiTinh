using System;
using CrystalDecisions.Shared;

namespace CrystalDecisions.ReportSource
{
	// Token: 0x02000007 RID: 7
	public class RemoteReportSource : ProxyReportSource
	{
		// Token: 0x0600004C RID: 76 RVA: 0x000034F8 File Offset: 0x000024F8
		public RemoteReportSource(IReportComponent rptComponent, bool bIsDesignMode) : base(bIsDesignMode, null, null, new ReportSourceFactory())
		{
			string webServiceUrl = rptComponent.WebServiceUrl;
			base.WebServiceUrl = webServiceUrl;
			string sReportUri = rptComponent.ToUri();
			this.m_sReportUri = sReportUri;
			this.m_ExtraData = rptComponent.GetExtraData();
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00003551 File Offset: 0x00002551
		protected override void PrepareRequestObj(RequestContext reqObj)
		{
			base.PrepareRequestObj(reqObj);
			reqObj.ReportUri = this.m_sReportUri;
			reqObj.ExtraData = this.m_ExtraData;
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00003578 File Offset: 0x00002578
		protected override void FinishRequest(ResponseContext response)
		{
			IReportComponent reportComponent = ReportComponentFactory.FromUri(this.m_sReportUri);
			reportComponent.SetExtraData(this.m_ExtraData);
			bool flag = false;
			reportComponent.UpdateDataWithResponse(response, out flag);
			if (flag)
			{
				this.m_sReportUri = reportComponent.ToUri();
				this.m_ExtraData = reportComponent.GetExtraData();
			}
		}

		// Token: 0x0400000C RID: 12
		private string m_sReportUri = string.Empty;

		// Token: 0x0400000D RID: 13
		private NameValuePairs m_ExtraData = null;
	}
}
