using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Text;
using System.Web;

namespace CrystalDecisions.Shared
{
	// Token: 0x02000149 RID: 329
	[ToolboxBitmap(typeof(ServerFileReport), "report.bmp")]
	[Serializable]
	public class ServerFileReport : ReportComponentBase
	{
		// Token: 0x06000506 RID: 1286 RVA: 0x00014921 File Offset: 0x00013921
		public ServerFileReport()
		{
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x00014940 File Offset: 0x00013940
		public ServerFileReport(SerializationInfo info, StreamingContext context) : base(info, context)
		{
			this.m_sReportPath = info.GetString(ServerFileReport.TAG_RPTPATH);
			this.m_eObjectType = (EnumServerFileType)info.GetValue(ServerFileReport.TAG_OBJECTTYPE, typeof(EnumServerFileType));
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x06000508 RID: 1288 RVA: 0x0001499C File Offset: 0x0001399C
		// (set) Token: 0x06000509 RID: 1289 RVA: 0x000149B4 File Offset: 0x000139B4
		[Category("Data")]
		[SharedSysDescription("IDS_SERVRPT_WEBSERVICEURL")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		public override string WebServiceUrl
		{
			get
			{
				return base.WebServiceUrl;
			}
			set
			{
				base.WebServiceUrl = value;
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x0600050A RID: 1290 RVA: 0x000149C0 File Offset: 0x000139C0
		// (set) Token: 0x0600050B RID: 1291 RVA: 0x000149D8 File Offset: 0x000139D8
		[Category("Data")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[SharedSysDescription("IDS_SERVRPT_RPTPATH")]
		public string ReportPath
		{
			get
			{
				return this.m_sReportPath;
			}
			set
			{
				this.m_sReportPath = value;
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x0600050C RID: 1292 RVA: 0x000149E4 File Offset: 0x000139E4
		// (set) Token: 0x0600050D RID: 1293 RVA: 0x000149FC File Offset: 0x000139FC
		public EnumServerFileType ObjectType
		{
			get
			{
				return this.m_eObjectType;
			}
			set
			{
				this.m_eObjectType = value;
			}
		}

		// Token: 0x0600050E RID: 1294 RVA: 0x00014A08 File Offset: 0x00013A08
		public static ServerFileReport FromUri(string sReportUri)
		{
			Uri uri = new Uri(sReportUri);
			if (!uri.Scheme.Equals(ReportComponentFactory.SCHEME_SERVERFILEREPORT))
			{
				string message = string.Format(SharedSys.GetString("IDS_RPTCOMP_INVALID_SCHEME"), uri.Scheme, sReportUri);
				throw new CrystalReportsException(message);
			}
			ServerFileReport serverFileReport = new ServerFileReport();
			string text = uri.AbsolutePath;
			text = HttpUtility.UrlDecode(text, Encoding.UTF8);
			serverFileReport.ReportPath = text.Replace(ReportComponentFactory.URI_PATHDELIMITER, ServerFileReport.PATH_DELIMITER);
			ArrayList arrayList = ReportComponentFactory.ParseQueryString(uri.Query);
			for (int i = 0; i < arrayList.Count; i++)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)arrayList[i];
				string text2 = (string)dictionaryEntry.Key;
				text2 = text2.ToUpper();
				string value = (string)dictionaryEntry.Value;
				if (text2.Equals(ServerFileReport.TAG_OBJECTTYPE))
				{
					object obj = Enum.Parse(typeof(EnumServerFileType), value, true);
					serverFileReport.ObjectType = (EnumServerFileType)obj;
				}
			}
			return serverFileReport;
		}

		// Token: 0x0600050F RID: 1295 RVA: 0x00014B28 File Offset: 0x00013B28
		public override string ToUri()
		{
			UriBuilder uriBuilder = new UriBuilder();
			uriBuilder.Scheme = ReportComponentFactory.SCHEME_SERVERFILEREPORT;
			uriBuilder.Path = this.ReportPath.Replace(ServerFileReport.PATH_DELIMITER, ReportComponentFactory.URI_PATHDELIMITER);
			StringBuilder stringBuilder = new StringBuilder();
			if (this.ObjectType != EnumServerFileType.INVALID)
			{
				string name = Enum.GetName(typeof(EnumServerFileType), this.ObjectType);
				stringBuilder.Append(ServerFileReport.TAG_OBJECTTYPE);
				stringBuilder.Append(ReportComponentFactory.URI_EQUALS);
				stringBuilder.Append(name);
			}
			uriBuilder.Query = stringBuilder.ToString();
			return uriBuilder.ToString();
		}

		// Token: 0x06000510 RID: 1296 RVA: 0x00014BD0 File Offset: 0x00013BD0
		public override bool Equals(object obj)
		{
			ServerFileReport serverFileReport = obj as ServerFileReport;
			bool result;
			if (serverFileReport == null)
			{
				result = false;
			}
			else
			{
				bool flag = object.Equals(this.ReportPath, serverFileReport.ReportPath) && object.Equals(this.ObjectType, serverFileReport.ObjectType) && base.Equals(serverFileReport);
				result = flag;
			}
			return result;
		}

		// Token: 0x06000511 RID: 1297 RVA: 0x00014C38 File Offset: 0x00013C38
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06000512 RID: 1298 RVA: 0x00014C50 File Offset: 0x00013C50
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			base.GetObjectData(info, context);
			info.AddValue(ServerFileReport.TAG_RPTPATH, this.m_sReportPath);
			info.AddValue(ServerFileReport.TAG_OBJECTTYPE, this.m_eObjectType);
		}

		// Token: 0x04000E52 RID: 3666
		public static char PATH_DELIMITER = '\\';

		// Token: 0x04000E53 RID: 3667
		protected static string TAG_RPTPATH = "RPTPATH";

		// Token: 0x04000E54 RID: 3668
		protected static string TAG_OBJECTTYPE = "OBJECTTYPE";

		// Token: 0x04000E55 RID: 3669
		protected string m_sReportPath = string.Empty;

		// Token: 0x04000E56 RID: 3670
		protected EnumServerFileType m_eObjectType = EnumServerFileType.INVALID;
	}
}
