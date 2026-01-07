using System;
using System.Data;
using System.IO;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace CrystalDecisions.ReportSource
{
	// Token: 0x02000002 RID: 2
	public class LocalReportSourceBase : ReportSourceBase
	{
		// Token: 0x06000001 RID: 1 RVA: 0x000020D0 File Offset: 0x000010D0
		public LocalReportSourceBase(bool isDesignMode)
		{
			this.m_IsDesignMode = isDesignMode;
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000020F4 File Offset: 0x000010F4
		protected virtual ReportDocument GetReport(RequestContext context, bool bAddToCacheWhenCreated)
		{
			return null;
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002107 File Offset: 0x00001107
		protected virtual void PrepareRequestObj(RequestContext context)
		{
			context.ReportState.DataSource = this.m_DataSource;
		}

		// Token: 0x06000004 RID: 4 RVA: 0x0000211C File Offset: 0x0000111C
		protected virtual void StoreReportInCache(RequestContext request, ReportDocument report)
		{
		}

		// Token: 0x06000005 RID: 5 RVA: 0x0000211F File Offset: 0x0000111F
		protected virtual void DoRequestCleanup(ReportDocument rpt)
		{
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002122 File Offset: 0x00001122
		public override void Dispose()
		{
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002128 File Offset: 0x00001128
		public override Stream GetPage(PageRequestContext pageReqContext)
		{
			MemoryStream result = null;
			ReportDocument reportDocument = null;
			try
			{
				pageReqContext.IsForDesignMode = this.m_IsDesignMode;
				this.PrepareRequestObj(pageReqContext);
				reportDocument = this.GetReport(pageReqContext, false);
				lock (reportDocument)
				{
					FormatEngine formatEngine = reportDocument.FormatEngine;
					((IReportSource)formatEngine).ClientVersionHeader = this.ClientVersionHeader;
					result = (MemoryStream)formatEngine.GetPage(pageReqContext);
				}
				this.StoreReportInCache(pageReqContext, reportDocument);
			}
			catch
			{
				throw;
			}
			finally
			{
				this.DoRequestCleanup(reportDocument);
			}
			return result;
		}

		// Token: 0x06000008 RID: 8 RVA: 0x000021E0 File Offset: 0x000011E0
		public override Stream GetTotaller(TotallerRequestContext totallerReqContext)
		{
			MemoryStream result = null;
			ReportDocument reportDocument = null;
			try
			{
				totallerReqContext.IsForDesignMode = this.m_IsDesignMode;
				this.PrepareRequestObj(totallerReqContext);
				reportDocument = this.GetReport(totallerReqContext, false);
				lock (reportDocument)
				{
					FormatEngine formatEngine = reportDocument.FormatEngine;
					((IReportSource)formatEngine).ClientVersionHeader = this.ClientVersionHeader;
					result = (MemoryStream)formatEngine.GetTotaller(totallerReqContext);
				}
				this.StoreReportInCache(totallerReqContext, reportDocument);
			}
			catch
			{
				throw;
			}
			finally
			{
				this.DoRequestCleanup(reportDocument);
			}
			return result;
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002298 File Offset: 0x00001298
		public override int GetLastPageNumber(ReportPageRequestContext reqContext)
		{
			int result = 0;
			ReportDocument reportDocument = null;
			try
			{
				reqContext.IsForDesignMode = this.m_IsDesignMode;
				this.PrepareRequestObj(reqContext);
				reportDocument = this.GetReport(reqContext, false);
				lock (reportDocument)
				{
					FormatEngine formatEngine = reportDocument.FormatEngine;
					((IReportSource)formatEngine).ClientVersionHeader = this.ClientVersionHeader;
					result = formatEngine.GetLastPageNumber(reqContext);
				}
				this.StoreReportInCache(reqContext, reportDocument);
			}
			catch
			{
				throw;
			}
			finally
			{
				this.DoRequestCleanup(reportDocument);
			}
			return result;
		}

		// Token: 0x0600000A RID: 10 RVA: 0x0000234C File Offset: 0x0000134C
		public override int FindText(FindTextRequestContext reqContext)
		{
			ReportDocument reportDocument = null;
			int result = 0;
			try
			{
				reqContext.IsForDesignMode = this.m_IsDesignMode;
				this.PrepareRequestObj(reqContext);
				reportDocument = this.GetReport(reqContext, false);
				lock (reportDocument)
				{
					FormatEngine formatEngine = reportDocument.FormatEngine;
					((IReportSource)formatEngine).ClientVersionHeader = this.ClientVersionHeader;
					result = formatEngine.FindText(reqContext);
				}
				this.StoreReportInCache(reqContext, reportDocument);
			}
			finally
			{
				this.DoRequestCleanup(reportDocument);
			}
			return result;
		}

		// Token: 0x0600000B RID: 11 RVA: 0x000023EC File Offset: 0x000013EC
		public override int FindGroup(FindGroupContext reqContext)
		{
			ReportDocument reportDocument = null;
			int result = 0;
			try
			{
				reqContext.IsForDesignMode = this.m_IsDesignMode;
				this.PrepareRequestObj(reqContext);
				reportDocument = this.GetReport(reqContext, false);
				lock (reportDocument)
				{
					FormatEngine formatEngine = reportDocument.FormatEngine;
					((IReportSource)formatEngine).ClientVersionHeader = this.ClientVersionHeader;
					result = formatEngine.FindGroup(reqContext);
				}
				this.StoreReportInCache(reqContext, reportDocument);
			}
			finally
			{
				this.DoRequestCleanup(reportDocument);
			}
			return result;
		}

		// Token: 0x0600000C RID: 12 RVA: 0x0000248C File Offset: 0x0000148C
		public override TotallerNodeID DrillGraph(DrillDownRequestContext reqContext)
		{
			ReportDocument reportDocument = null;
			TotallerNodeID result = null;
			try
			{
				reqContext.IsForDesignMode = this.m_IsDesignMode;
				this.PrepareRequestObj(reqContext);
				reportDocument = this.GetReport(reqContext, false);
				lock (reportDocument)
				{
					FormatEngine formatEngine = reportDocument.FormatEngine;
					((IReportSource)formatEngine).ClientVersionHeader = this.ClientVersionHeader;
					result = formatEngine.DrillGraph(reqContext);
				}
				this.StoreReportInCache(reqContext, reportDocument);
			}
			finally
			{
				this.DoRequestCleanup(reportDocument);
			}
			return result;
		}

		// Token: 0x0600000D RID: 13 RVA: 0x0000252C File Offset: 0x0000152C
		public override void Refresh(RequestContext reqContext)
		{
			ReportDocument reportDocument = null;
			try
			{
				reqContext.IsForDesignMode = this.m_IsDesignMode;
				this.PrepareRequestObj(reqContext);
				reportDocument = this.GetReport(reqContext, false);
				lock (reportDocument)
				{
					reportDocument.Refresh();
				}
				this.StoreReportInCache(reqContext, reportDocument);
			}
			finally
			{
				this.DoRequestCleanup(reportDocument);
			}
		}

		// Token: 0x0600000E RID: 14 RVA: 0x000025AC File Offset: 0x000015AC
		public override Stream ExportToStream(ExportRequestContext reqContext)
		{
			ReportDocument reportDocument = null;
			Stream result = null;
			try
			{
				reqContext.IsForDesignMode = this.m_IsDesignMode;
				this.PrepareRequestObj(reqContext);
				reportDocument = this.GetReport(reqContext, false);
				lock (reportDocument)
				{
					FormatEngine formatEngine = reportDocument.FormatEngine;
					((IReportSource)formatEngine).ClientVersionHeader = this.ClientVersionHeader;
					result = formatEngine.ExportToStream(reqContext);
				}
				this.StoreReportInCache(reqContext, reportDocument);
			}
			finally
			{
				this.DoRequestCleanup(reportDocument);
			}
			return result;
		}

		// Token: 0x0600000F RID: 15 RVA: 0x0000264C File Offset: 0x0000164C
		public override ReportInfo GetReportInfo(RequestContext reqContext)
		{
			ReportDocument reportDocument = null;
			ReportInfo result = null;
			try
			{
				reqContext.IsForDesignMode = this.m_IsDesignMode;
				this.PrepareRequestObj(reqContext);
				reportDocument = this.GetReport(reqContext, true);
				lock (reportDocument)
				{
					FormatEngine formatEngine = reportDocument.FormatEngine;
					((IReportSource)formatEngine).ClientVersionHeader = this.ClientVersionHeader;
					result = formatEngine.GetReportInfo(reqContext);
				}
			}
			finally
			{
				this.DoRequestCleanup(reportDocument);
			}
			return result;
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000010 RID: 16 RVA: 0x000026E4 File Offset: 0x000016E4
		// (set) Token: 0x06000011 RID: 17 RVA: 0x000026FC File Offset: 0x000016FC
		public override object DataSource
		{
			get
			{
				return this.m_DataSource;
			}
			set
			{
				this.m_DataSource = value;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000012 RID: 18 RVA: 0x00002708 File Offset: 0x00001708
		// (set) Token: 0x06000013 RID: 19 RVA: 0x0000271F File Offset: 0x0000171F
		public override string ProjectDirectory
		{
			get
			{
				return string.Empty;
			}
			set
			{
			}
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002724 File Offset: 0x00001724
		public override DataSet GetGroupLevelData(GroupLevelDataRequest request)
		{
			ReportDocument reportDocument = null;
			DataSet result = null;
			try
			{
				request.IsForDesignMode = this.m_IsDesignMode;
				this.PrepareRequestObj(request);
				reportDocument = this.GetReport(request, false);
				lock (reportDocument)
				{
					FormatEngine formatEngine = reportDocument.FormatEngine;
					((IReportSource)formatEngine).ClientVersionHeader = this.ClientVersionHeader;
					result = formatEngine.GetGroupLevelData(request);
				}
				this.StoreReportInCache(request, reportDocument);
			}
			finally
			{
				this.DoRequestCleanup(reportDocument);
			}
			return result;
		}

		// Token: 0x06000015 RID: 21 RVA: 0x000027C4 File Offset: 0x000017C4
		public override Stream GetReportParts(ReportPartRequestContext context)
		{
			MemoryStream result = null;
			ReportDocument reportDocument = null;
			try
			{
				context.IsForDesignMode = this.m_IsDesignMode;
				this.PrepareRequestObj(context);
				reportDocument = this.GetReport(context, false);
				lock (reportDocument)
				{
					FormatEngine formatEngine = reportDocument.FormatEngine;
					((IReportSource)formatEngine).ClientVersionHeader = this.ClientVersionHeader;
					result = (MemoryStream)formatEngine.GetReportParts(context);
				}
				this.StoreReportInCache(context, reportDocument);
			}
			catch
			{
				throw;
			}
			finally
			{
				this.DoRequestCleanup(reportDocument);
			}
			return result;
		}

		// Token: 0x06000016 RID: 22 RVA: 0x0000287C File Offset: 0x0000187C
		public override TotallerNodeID DrillPartGraph(DrillReportPartRequestContext reqContext)
		{
			TotallerNodeID result = null;
			ReportDocument reportDocument = null;
			try
			{
				reqContext.IsForDesignMode = this.m_IsDesignMode;
				this.PrepareRequestObj(reqContext);
				reportDocument = this.GetReport(reqContext, false);
				lock (reportDocument)
				{
					FormatEngine formatEngine = reportDocument.FormatEngine;
					((IReportSource)formatEngine).ClientVersionHeader = this.ClientVersionHeader;
					result = formatEngine.DrillPartGraph(reqContext);
				}
				this.StoreReportInCache(reqContext, reportDocument);
			}
			finally
			{
				this.DoRequestCleanup(reportDocument);
			}
			return result;
		}

		// Token: 0x06000017 RID: 23 RVA: 0x0000291C File Offset: 0x0000191C
		public override ReportPartIDs GetInitialReportParts(RequestContext request)
		{
			ReportPartIDs result = null;
			ReportDocument reportDocument = null;
			try
			{
				this.PrepareRequestObj(request);
				reportDocument = this.GetReport(request, false);
				lock (reportDocument)
				{
					FormatEngine formatEngine = reportDocument.FormatEngine;
					((IReportSource)formatEngine).ClientVersionHeader = this.ClientVersionHeader;
					result = formatEngine.GetInitialReportParts(request);
				}
				this.StoreReportInCache(request, reportDocument);
			}
			finally
			{
				this.DoRequestCleanup(reportDocument);
			}
			return result;
		}

		// Token: 0x06000018 RID: 24 RVA: 0x000029B0 File Offset: 0x000019B0
		public override ReportPartNavigationResult NavigateToReportPart(ReportPartNavigationRequest request)
		{
			ReportPartNavigationResult result = null;
			ReportDocument reportDocument = null;
			try
			{
				this.PrepareRequestObj(request);
				reportDocument = this.GetReport(request, false);
				lock (reportDocument)
				{
					FormatEngine formatEngine = reportDocument.FormatEngine;
					((IReportSource)formatEngine).ClientVersionHeader = this.ClientVersionHeader;
					result = formatEngine.NavigateToReportPart(request);
				}
				this.StoreReportInCache(request, reportDocument);
			}
			finally
			{
				this.DoRequestCleanup(reportDocument);
			}
			return result;
		}

		// Token: 0x04000001 RID: 1
		protected bool m_IsDesignMode;

		// Token: 0x04000002 RID: 2
		protected string m_RptFilename = string.Empty;

		// Token: 0x04000003 RID: 3
		protected object m_DataSource = null;
	}
}
