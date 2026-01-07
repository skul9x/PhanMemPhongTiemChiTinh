using System;
using System.Collections;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace CrystalDecisions.ReportSource
{
	// Token: 0x0200000B RID: 11
	public class CachedFilenameReportSource : LocalReportSourceBase
	{
		// Token: 0x06000066 RID: 102 RVA: 0x000041EE File Offset: 0x000031EE
		public CachedFilenameReportSource(string sRptFilename, bool isDesignMode) : base(isDesignMode)
		{
			this.m_RptFilename = sRptFilename;
			this.CreatedFromReportUri = true;
		}

		// Token: 0x06000067 RID: 103 RVA: 0x0000420C File Offset: 0x0000320C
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
				reportDocument = new ReportDocument();
				if (reportDocument != null)
				{
					reportDocument.IncUseCount();
				}
				reportDocument.Load(this.m_RptFilename);
				if (bAddToCacheWhenCreated)
				{
					CacheManager.StoreInCache(objKeyInfo, reportDocument, CachedReportConstants.DEFAULT_TIMEOUT);
				}
			}
			catch
			{
				throw;
			}
			return reportDocument;
		}

		// Token: 0x06000068 RID: 104 RVA: 0x000042BC File Offset: 0x000032BC
		protected override void StoreReportInCache(RequestContext request, ReportDocument report)
		{
			string objKeyInfo = null;
			TimeSpan default_TIMEOUT = CachedReportConstants.DEFAULT_TIMEOUT;
			this.PrepareToCache(request, out objKeyInfo, out default_TIMEOUT);
			CacheManager.StoreInCache(objKeyInfo, report, default_TIMEOUT);
		}

		// Token: 0x06000069 RID: 105 RVA: 0x000042E8 File Offset: 0x000032E8
		protected void PrepareToCache(RequestContext request, out string rsKey, out TimeSpan rsTimeOut)
		{
			rsTimeOut = CachedReportConstants.DEFAULT_TIMEOUT;
			if (this.m_RptFilename == null || this.m_RptFilename.Equals(string.Empty))
			{
				throw new CrystalReportsException(ReportSourceSys.GetString("IDS_EXCEPTION_NO_REPORT_FILENAME"));
			}
			rsKey = RequestContext.BuildCompleteCacheKey(request, this.m_RptFilename, null, false);
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00004344 File Offset: 0x00003344
		protected override void DoRequestCleanup(ReportDocument rpt)
		{
			if (rpt != null)
			{
				rpt.DecUseCount();
			}
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00004363 File Offset: 0x00003363
		public override void SaveToViewState(Hashtable viewStateTable)
		{
			base.SaveToViewState(viewStateTable);
			this.SaveToViewStateInternal(viewStateTable);
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00004376 File Offset: 0x00003376
		public override void SaveToViewStateForPrinting(Hashtable viewStateTable)
		{
			base.SaveToViewStateForPrinting(viewStateTable);
			this.SaveToViewStateInternal(viewStateTable);
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00004389 File Offset: 0x00003389
		private void SaveToViewStateInternal(Hashtable viewStateTable)
		{
			viewStateTable[ReportSourceBase.VIEWSTATEKEY_DESIGNMODE] = this.m_IsDesignMode;
			viewStateTable[ReportSourceBase.VIEWSTATEKEY_REPORTURI] = this.m_RptFilename;
		}

		// Token: 0x0600006E RID: 110 RVA: 0x000043B8 File Offset: 0x000033B8
		public static IReportSource CreateFromViewState(Hashtable viewStateTable)
		{
			bool isDesignMode = (bool)viewStateTable[ReportSourceBase.VIEWSTATEKEY_DESIGNMODE];
			string sRptFilename = (string)viewStateTable[ReportSourceBase.VIEWSTATEKEY_REPORTURI];
			return new CachedFilenameReportSource(sRptFilename, isDesignMode);
		}

		// Token: 0x0600006F RID: 111 RVA: 0x000043F8 File Offset: 0x000033F8
		public override string GetReportUri()
		{
			return this.m_RptFilename;
		}
	}
}
