using System;
using System.Web.Services;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Web.Services
{
	// Token: 0x0200004E RID: 78
	[WebService(Namespace = "http://crystaldecisions.com/reportwebservice/9.1/")]
	public class ServerFileReportService : ReportServiceBase
	{
		// Token: 0x17000151 RID: 337
		// (get) Token: 0x0600050D RID: 1293 RVA: 0x0001D518 File Offset: 0x0001C518
		// (set) Token: 0x0600050E RID: 1294 RVA: 0x0001D559 File Offset: 0x0001C559
		protected virtual string RootDirectory
		{
			get
			{
				if (this.m_sRootDirectory.Length == 0)
				{
					ServerFileConfig serverFileConfig = ServerFileConfig.ReadServerFileConfig();
					this.m_sRootDirectory = serverFileConfig.RootDirectory;
				}
				return this.m_sRootDirectory;
			}
			set
			{
				this.m_sRootDirectory = value;
			}
		}

		// Token: 0x0600050F RID: 1295 RVA: 0x0001D564 File Offset: 0x0001C564
		protected override IReportSource SetupReportSource(RequestContext request)
		{
			ServerFileReport serverFileReport = ServerFileReport.FromUri(request.ReportUri);
			serverFileReport.SetExtraData(request.ExtraData);
			string text = serverFileReport.ReportPath;
			string rootDirectory = this.RootDirectory;
			text = Utils.RelativePathToAbsolutePath(rootDirectory, text);
			this.m_RawReportSource = text;
			return base.SetupReportSource(request);
		}

		// Token: 0x06000510 RID: 1296 RVA: 0x0001D5B4 File Offset: 0x0001C5B4
		[WebMethod]
		public ResponseContext TestGetPage(string sReportPath, int pageNumber)
		{
			PageRequestContext pageRequestContext = new PageRequestContext();
			ServerFileReport serverFileReport = new ServerFileReport();
			serverFileReport.ReportPath = sReportPath;
			pageRequestContext.ReportUri = serverFileReport.ToUri();
			pageRequestContext.ExtraData = serverFileReport.GetExtraData();
			pageRequestContext.PageNumber = pageNumber;
			return this.GetPage(pageRequestContext);
		}

		// Token: 0x06000511 RID: 1297 RVA: 0x0001D604 File Offset: 0x0001C604
		[WebMethod]
		public ResponseContext TestGetTotaller(string sReportPath)
		{
			TotallerRequestContext totallerRequestContext = new TotallerRequestContext();
			ServerFileReport serverFileReport = new ServerFileReport();
			serverFileReport.ReportPath = sReportPath;
			totallerRequestContext.ReportUri = serverFileReport.ToUri();
			totallerRequestContext.ExtraData = serverFileReport.GetExtraData();
			return this.GetTotaller(totallerRequestContext);
		}

		// Token: 0x040002A9 RID: 681
		protected string m_sRootDirectory = string.Empty;
	}
}
