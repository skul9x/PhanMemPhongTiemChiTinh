using System;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace CrystalDecisions.ReportSource
{
	// Token: 0x0200000A RID: 10
	public class CachedObjectReportSource : LocalReportSourceBase
	{
		// Token: 0x0600005E RID: 94 RVA: 0x00003FFA File Offset: 0x00002FFA
		public CachedObjectReportSource(ICachedReport reportCreator, bool isDesignMode) : this(reportCreator, isDesignMode, true)
		{
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00004008 File Offset: 0x00003008
		public CachedObjectReportSource(ICachedReport reportCreator, bool isDesignMode, bool bLoadReportWhenRetrieved) : base(isDesignMode)
		{
			this.m_ReportCreator = reportCreator;
			this.m_RptFilename = null;
			this.m_bLoadReportWhenRetrieved = bLoadReportWhenRetrieved;
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00004038 File Offset: 0x00003038
		protected override ReportDocument GetReport(RequestContext context, bool bAddToCacheWhenCreated)
		{
			string objKeyInfo = null;
			ReportDocument reportDocument = null;
			TimeSpan default_TIMEOUT = CachedReportConstants.DEFAULT_TIMEOUT;
			try
			{
				this.PrepareToCache(context, out objKeyInfo, out default_TIMEOUT);
				object obj = CacheManager.LoadFromCache(objKeyInfo);
				if (obj != null && obj is ReportDocument)
				{
					return (ReportDocument)obj;
				}
				reportDocument = this.m_ReportCreator.CreateReport();
				if (reportDocument == null)
				{
					throw new CrystalReportsException(ReportSourceSys.GetString("IDS_EXCEPTION_CREATEREPORT_RETURNED_NULL"));
				}
				reportDocument.IncUseCount();
				if (this.m_bLoadReportWhenRetrieved && !reportDocument.IsLoaded)
				{
					reportDocument.Load(null);
				}
				if (bAddToCacheWhenCreated)
				{
					CacheManager.StoreInCache(objKeyInfo, reportDocument, default_TIMEOUT);
				}
			}
			catch
			{
				throw;
			}
			return reportDocument;
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00004110 File Offset: 0x00003110
		protected override void StoreReportInCache(RequestContext request, ReportDocument report)
		{
			string objKeyInfo = null;
			TimeSpan default_TIMEOUT = CachedReportConstants.DEFAULT_TIMEOUT;
			this.PrepareToCache(request, out objKeyInfo, out default_TIMEOUT);
			CacheManager.StoreInCache(objKeyInfo, report, default_TIMEOUT);
		}

		// Token: 0x06000062 RID: 98 RVA: 0x0000413C File Offset: 0x0000313C
		protected void PrepareToCache(RequestContext request, out string rsKey, out TimeSpan rCacheTimeOut)
		{
			rCacheTimeOut = CachedReportConstants.DEFAULT_TIMEOUT;
			rCacheTimeOut = this.m_ReportCreator.CacheTimeOut;
			Type type = this.m_ReportCreator.GetType();
			rsKey = this.m_ReportCreator.GetCustomizedCacheKey(request);
			if (rsKey == null)
			{
				rsKey = RequestContext.BuildCompleteCacheKey(request, null, type, this.m_ReportCreator.ShareDBLogonInfo);
			}
		}

		// Token: 0x06000063 RID: 99 RVA: 0x000041A8 File Offset: 0x000031A8
		protected override void DoRequestCleanup(ReportDocument rpt)
		{
			if (rpt != null)
			{
				rpt.DecUseCount();
			}
		}

		// Token: 0x06000064 RID: 100 RVA: 0x000041C8 File Offset: 0x000031C8
		public ReportDocument InternalGetReport(RequestContext context, bool bAddToCacheWhenCreated)
		{
			return this.GetReport(context, bAddToCacheWhenCreated);
		}

		// Token: 0x06000065 RID: 101 RVA: 0x000041E2 File Offset: 0x000031E2
		public void InternalStoreReportInCache(RequestContext request, ReportDocument report)
		{
			this.StoreReportInCache(request, report);
		}

		// Token: 0x04000012 RID: 18
		private ICachedReport m_ReportCreator = null;

		// Token: 0x04000013 RID: 19
		private bool m_bLoadReportWhenRetrieved = true;
	}
}
