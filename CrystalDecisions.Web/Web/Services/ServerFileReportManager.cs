using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Security;
using System.Web.Services;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Web.Services
{
	// Token: 0x0200004D RID: 77
	[WebService(Namespace = "http://crystaldecisions.com/reportwebservicemanager/9.1/")]
	public class ServerFileReportManager : IReportServiceManager
	{
		// Token: 0x17000150 RID: 336
		// (get) Token: 0x06000506 RID: 1286 RVA: 0x0001D248 File Offset: 0x0001C248
		// (set) Token: 0x06000507 RID: 1287 RVA: 0x0001D289 File Offset: 0x0001C289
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

		// Token: 0x06000508 RID: 1288 RVA: 0x0001D294 File Offset: 0x0001C294
		[WebMethod]
		public ReportManagerResponse TestListChildObjects(string sReportPath)
		{
			ServerFileReport serverFileReport = new ServerFileReport();
			serverFileReport.ReportPath = sReportPath;
			return this.ListChildObjects(new ReportManagerRequest
			{
				ParentUri = serverFileReport.ToUri(),
				ExtraData = serverFileReport.GetExtraData()
			});
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x0001D2DC File Offset: 0x0001C2DC
		[WebMethod]
		public ReportManagerResponse ListChildObjects(ReportManagerRequest request)
		{
			ReportManagerResponse reportManagerResponse = new ReportManagerResponse();
			try
			{
				ServerFileReport serverFileReport = ServerFileReport.FromUri(request.ParentUri);
				serverFileReport.SetExtraData(request.ExtraData);
				string rootDirectory = this.RootDirectory;
				string text = Utils.RelativePathToAbsolutePath(rootDirectory, serverFileReport.ReportPath);
				text = Path.GetFullPath(text);
				if (0 != string.Compare(text, 0, rootDirectory, 0, rootDirectory.Length, true, CultureInfo.InvariantCulture))
				{
					throw new SecurityException();
				}
				string[] array = null;
				try
				{
					array = Directory.GetDirectories(text);
				}
				catch (DirectoryNotFoundException)
				{
					string message = string.Format(WebServicesSys.GetString("IDS_ERR_DIRECTORY_NOT_FOUND"), serverFileReport.ReportPath);
					throw new DirectoryNotFoundException(message);
				}
				string[] files = Directory.GetFiles(text, "*.rpt");
				int capacity = array.Length + files.Length;
				ArrayList arrayList = new ArrayList(capacity);
				ServerFileReport serverFileReport2 = new ServerFileReport();
				string sValue = Utils.MakeWebServiceUrl(ServerFileReportManager.SERVERFILEREPORTSERVICE_ASMX);
				for (int i = 0; i < array.Length; i++)
				{
					serverFileReport2.ReportPath = Utils.MakeRelativeToRootDir(rootDirectory, array[i]);
					serverFileReport2.ObjectType = EnumServerFileType.FOLDER;
					string value = serverFileReport2.ToUri();
					arrayList.Add(value);
				}
				for (int i = 0; i < files.Length; i++)
				{
					serverFileReport2.ReportPath = Utils.MakeRelativeToRootDir(rootDirectory, files[i]);
					serverFileReport2.ObjectType = EnumServerFileType.REPORT;
					string value = serverFileReport2.ToUri();
					arrayList.Add(value);
				}
				reportManagerResponse.ReportUris = arrayList;
				reportManagerResponse.ExtraData.Add(ReportComponentBase.TAG_WEBSERVICEURL, sValue);
			}
			catch (Exception ex)
			{
				reportManagerResponse.SetErrorInfo(ex.ToString());
			}
			catch
			{
				reportManagerResponse.SetErrorInfo("Non-CLS Exception");
			}
			return reportManagerResponse;
		}

		// Token: 0x040002A7 RID: 679
		protected static readonly string SERVERFILEREPORTSERVICE_ASMX = "ServerFileReportService.asmx";

		// Token: 0x040002A8 RID: 680
		protected string m_sRootDirectory = string.Empty;
	}
}
