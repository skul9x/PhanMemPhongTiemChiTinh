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
	// Token: 0x02000008 RID: 8
	[CLSCompliant(true)]
	[ToolboxBitmap(typeof(EnterpriseReport), "report.bmp")]
	[Serializable]
	public class EnterpriseReport : ReportComponentBase
	{
		// Token: 0x06000026 RID: 38 RVA: 0x00002DA4 File Offset: 0x00001DA4
		public EnterpriseReport()
		{
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002E30 File Offset: 0x00001E30
		public EnterpriseReport(SerializationInfo info, StreamingContext context) : base(info, context)
		{
			this.m_sApsServer = info.GetString(EnterpriseReport.TAG_APS);
			this.m_sWebConnector = info.GetString(EnterpriseReport.TAG_WEBCONN);
			this.m_sUsername = info.GetString(EnterpriseReport.TAG_USERNAME);
			string @string = info.GetString(EnterpriseReport.TAG_PASSWORD);
			string sPassword = EncryptionManager2.DecryptDataFromBase64String(@string);
			this.m_sPassword = sPassword;
			this.m_sAuthenticationType = info.GetString(EnterpriseReport.TAG_AUTHTYPE);
			this.m_sObjectID = info.GetString(EnterpriseReport.TAG_OBJECTID);
			this.m_sObjectName = info.GetString(EnterpriseReport.TAG_OBJECTNAME);
			this.m_eObjectType = (EnumEnterpriseObjectType)info.GetValue(EnterpriseReport.TAG_OBJECTTYPE, typeof(EnumEnterpriseObjectType));
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000028 RID: 40 RVA: 0x00002F60 File Offset: 0x00001F60
		// (set) Token: 0x06000029 RID: 41 RVA: 0x00002F78 File Offset: 0x00001F78
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public virtual string ApsServer
		{
			get
			{
				return this.CmsServer;
			}
			set
			{
				this.CmsServer = value;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600002A RID: 42 RVA: 0x00002F84 File Offset: 0x00001F84
		// (set) Token: 0x0600002B RID: 43 RVA: 0x00002F9C File Offset: 0x00001F9C
		[Category("Data")]
		[SharedSysDescription("IDS_ENTRPT_APSSERVER")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual string CmsServer
		{
			get
			{
				return this.m_sApsServer;
			}
			set
			{
				this.m_sApsServer = value;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600002C RID: 44 RVA: 0x00002FA8 File Offset: 0x00001FA8
		// (set) Token: 0x0600002D RID: 45 RVA: 0x00002FC0 File Offset: 0x00001FC0
		[SharedSysDescription("IDS_ENTRPT_WCSSERVER")]
		[Category("Data")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		public virtual string WebConnector
		{
			get
			{
				return this.m_sWebConnector;
			}
			set
			{
				this.m_sWebConnector = value;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600002E RID: 46 RVA: 0x00002FCC File Offset: 0x00001FCC
		// (set) Token: 0x0600002F RID: 47 RVA: 0x00002FE4 File Offset: 0x00001FE4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[SharedSysDescription("IDS_ENTRPT_WEBSERVICEURL")]
		[Category("Data")]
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

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000030 RID: 48 RVA: 0x00002FF0 File Offset: 0x00001FF0
		// (set) Token: 0x06000031 RID: 49 RVA: 0x00003008 File Offset: 0x00002008
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[Category("Data")]
		[SharedSysDescription("IDS_ENTRPT_USERNAME")]
		public virtual string Username
		{
			get
			{
				return this.m_sUsername;
			}
			set
			{
				this.m_sUsername = value;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000032 RID: 50 RVA: 0x00003014 File Offset: 0x00002014
		// (set) Token: 0x06000033 RID: 51 RVA: 0x0000302C File Offset: 0x0000202C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[SharedSysDescription("IDS_ENTRPT_PASSWORD")]
		[Category("Data")]
		[Browsable(false)]
		public virtual string Password
		{
			get
			{
				return this.m_sPassword;
			}
			set
			{
				this.m_sPassword = value;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000034 RID: 52 RVA: 0x00003038 File Offset: 0x00002038
		// (set) Token: 0x06000035 RID: 53 RVA: 0x00003050 File Offset: 0x00002050
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[Category("Data")]
		[SharedSysDescription("IDS_ENTRPT_AUTHTYPE")]
		public virtual string AuthenticationType
		{
			get
			{
				return this.m_sAuthenticationType;
			}
			set
			{
				this.m_sAuthenticationType = value;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000036 RID: 54 RVA: 0x0000305C File Offset: 0x0000205C
		// (set) Token: 0x06000037 RID: 55 RVA: 0x00003074 File Offset: 0x00002074
		[SharedSysDescription("IDS_ENTRPT_OBJECTID")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[Category("Data")]
		public virtual string ObjectID
		{
			get
			{
				return this.m_sObjectID;
			}
			set
			{
				this.m_sObjectID = value;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000038 RID: 56 RVA: 0x00003080 File Offset: 0x00002080
		// (set) Token: 0x06000039 RID: 57 RVA: 0x00003098 File Offset: 0x00002098
		[SharedSysDescription("IDS_ENTRPT_OBJECTCUID")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[Category("Data")]
		public virtual string ObjectCUID
		{
			get
			{
				return this.m_sObjectCUID;
			}
			set
			{
				this.m_sObjectCUID = value;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600003A RID: 58 RVA: 0x000030A4 File Offset: 0x000020A4
		// (set) Token: 0x0600003B RID: 59 RVA: 0x000030BC File Offset: 0x000020BC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual string LogonToken
		{
			get
			{
				return this.m_sLogonToken;
			}
			set
			{
				this.m_sLogonToken = value;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600003C RID: 60 RVA: 0x000030C8 File Offset: 0x000020C8
		// (set) Token: 0x0600003D RID: 61 RVA: 0x000030E0 File Offset: 0x000020E0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual string ObjectName
		{
			get
			{
				return this.m_sObjectName;
			}
			set
			{
				this.m_sObjectName = value;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600003E RID: 62 RVA: 0x000030EC File Offset: 0x000020EC
		// (set) Token: 0x0600003F RID: 63 RVA: 0x00003104 File Offset: 0x00002104
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual EnumEnterpriseObjectType ObjectType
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

		// Token: 0x06000040 RID: 64 RVA: 0x00003110 File Offset: 0x00002110
		public static EnterpriseReport FromUri(string sReportUriParam)
		{
			int num = sReportUriParam.IndexOf(EnterpriseReport.OBJECTID_PREFIX);
			string text;
			if (num >= 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(sReportUriParam.Substring(0, num));
				stringBuilder.Append(EnterpriseReport.OBJECTID_PREFIX_ENCODED);
				int num2 = sReportUriParam.Length - (num + 1);
				if (num2 > 0)
				{
					stringBuilder.Append(sReportUriParam.Substring(num + 1, num2));
				}
				text = stringBuilder.ToString();
			}
			else
			{
				text = sReportUriParam;
			}
			Uri uri = new Uri(text);
			if (!uri.Scheme.Equals(ReportComponentFactory.SCHEME_ENTERPRISEREPORT))
			{
				string message = string.Format(SharedSys.GetString("IDS_RPTCOMP_INVALID_SCHEME"), uri.Scheme, text);
				throw new CrystalReportsException(message);
			}
			EnterpriseReport enterpriseReport = new EnterpriseReport();
			string text2 = HttpUtility.UrlDecode(uri.Host, Encoding.UTF8);
			text2 = HttpUtility.HtmlDecode(text2);
			if (text2 != null && text2.Length > 0 && text2[0] == EnterpriseReport.CLUSTER_PREFIX)
			{
				text2 = text2.Substring(1);
			}
			enterpriseReport.CmsServer = text2;
			string text3 = HttpUtility.UrlDecode(uri.AbsolutePath, Encoding.UTF8);
			if (text3 != null && text3.Length >= 2 && text3[0] == ReportComponentFactory.URI_PATHDELIMITER && text3[1] == EnterpriseReport.OBJECTID_PREFIX)
			{
				text3 = text3.Substring(2);
			}
			enterpriseReport.ObjectID = text3;
			ArrayList arrayList = ReportComponentFactory.ParseQueryString(uri.Query);
			for (int i = 0; i < arrayList.Count; i++)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)arrayList[i];
				string text4 = (string)dictionaryEntry.Key;
				text4 = text4.ToUpper();
				string text5 = (string)dictionaryEntry.Value;
				if (text4.Equals(EnterpriseReport.TAG_USERNAME))
				{
					string text6 = HttpUtility.UrlDecode(text5, Encoding.UTF8);
					text6 = HttpUtility.HtmlDecode(text6);
					enterpriseReport.Username = text6;
				}
				else if (text4.Equals(EnterpriseReport.TAG_PASSWORD))
				{
					string password = HttpUtility.UrlDecode(text5);
					enterpriseReport.Password = password;
				}
				else if (text4.Equals(EnterpriseReport.TAG_AUTHTYPE))
				{
					enterpriseReport.AuthenticationType = text5;
				}
				else if (text4.Equals(EnterpriseReport.TAG_LOGONTOKEN))
				{
					string text7 = HttpUtility.UrlDecode(text5, Encoding.UTF8);
					text7 = HttpUtility.HtmlDecode(text7);
					enterpriseReport.LogonToken = text7;
				}
				else if (text4.Equals(EnterpriseReport.TAG_OBJECTNAME))
				{
					enterpriseReport.ObjectName = HttpUtility.UrlDecode(text5);
				}
				else if (text4.Equals(EnterpriseReport.TAG_OBJECTTYPE))
				{
					object obj = Enum.Parse(typeof(EnumEnterpriseObjectType), text5, true);
					enterpriseReport.ObjectType = (EnumEnterpriseObjectType)obj;
				}
				else if (text4.Equals(EnterpriseReport.TAG_COOKIES))
				{
					enterpriseReport.m_Cookies = HttpUtility.UrlDecode(text5);
				}
			}
			return enterpriseReport;
		}

		// Token: 0x06000041 RID: 65 RVA: 0x0000345C File Offset: 0x0000245C
		private static void separateHostAndPort(string hostAndPort, out string host, out int port)
		{
			if (hostAndPort.Contains(":"))
			{
				Uri uri = new Uri("http://" + hostAndPort);
				host = uri.Host;
				port = uri.Port;
			}
			else
			{
				host = hostAndPort;
				port = -1;
			}
		}

		// Token: 0x06000042 RID: 66 RVA: 0x000034AC File Offset: 0x000024AC
		public override string ToUri()
		{
			UriBuilder uriBuilder = new UriBuilder();
			uriBuilder.Scheme = ReportComponentFactory.SCHEME_ENTERPRISEREPORT;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(EnterpriseReport.CLUSTER_PREFIX);
			string text;
			int port;
			EnterpriseReport.separateHostAndPort(this.CmsServer, out text, out port);
			text = HttpUtility.HtmlEncode(text);
			text = HttpUtility.UrlEncode(text, Encoding.UTF8);
			stringBuilder.Append(text);
			uriBuilder.Host = stringBuilder.ToString();
			uriBuilder.Port = port;
			stringBuilder.Length = 0;
			stringBuilder.Append('/');
			stringBuilder.Append(EnterpriseReport.OBJECTID_PREFIX);
			stringBuilder.Append(this.ObjectID);
			uriBuilder.Path = stringBuilder.ToString();
			stringBuilder.Length = 0;
			string text2 = this.Username;
			text2 = HttpUtility.HtmlEncode(text2);
			text2 = HttpUtility.UrlEncode(text2, Encoding.UTF8);
			stringBuilder.Append(EnterpriseReport.TAG_USERNAME.ToLower());
			stringBuilder.Append(ReportComponentFactory.URI_EQUALS);
			stringBuilder.Append(text2);
			stringBuilder.Append(ReportComponentFactory.URI_AND);
			stringBuilder.Append(EnterpriseReport.TAG_AUTHTYPE.ToLower());
			stringBuilder.Append(ReportComponentFactory.URI_EQUALS);
			stringBuilder.Append(this.AuthenticationType);
			if (this.LogonToken != null && this.LogonToken.Length > 0)
			{
				stringBuilder.Append(ReportComponentFactory.URI_AND);
				stringBuilder.Append(EnterpriseReport.TAG_LOGONTOKEN.ToLower());
				stringBuilder.Append(ReportComponentFactory.URI_EQUALS);
				string text3 = this.LogonToken;
				text3 = HttpUtility.HtmlEncode(text3);
				text3 = HttpUtility.UrlEncode(text3, Encoding.UTF8);
				stringBuilder.Append(text3);
			}
			if (this.ObjectName != null && this.ObjectName.Length > 0)
			{
				string value = HttpUtility.UrlEncode(this.ObjectName);
				stringBuilder.Append(ReportComponentFactory.URI_AND);
				stringBuilder.Append(EnterpriseReport.TAG_OBJECTNAME.ToLower());
				stringBuilder.Append(ReportComponentFactory.URI_EQUALS);
				stringBuilder.Append(value);
			}
			if (this.ObjectType != EnumEnterpriseObjectType.INVALID)
			{
				string name = Enum.GetName(typeof(EnumEnterpriseObjectType), this.ObjectType);
				stringBuilder.Append(ReportComponentFactory.URI_AND);
				stringBuilder.Append(EnterpriseReport.TAG_OBJECTTYPE.ToLower());
				stringBuilder.Append(ReportComponentFactory.URI_EQUALS);
				stringBuilder.Append(name);
			}
			if (this.m_Cookies.Length > 0)
			{
				stringBuilder.Append(ReportComponentFactory.URI_AND);
				stringBuilder.Append(EnterpriseReport.TAG_COOKIES);
				stringBuilder.Append(ReportComponentFactory.URI_EQUALS);
				stringBuilder.Append(HttpUtility.UrlEncode(this.m_Cookies));
			}
			uriBuilder.Query = stringBuilder.ToString();
			return uriBuilder.ToString();
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00003778 File Offset: 0x00002778
		public override NameValuePairs GetExtraData()
		{
			NameValuePairs extraData = base.GetExtraData();
			EnterpriseReport.GetExtraData(extraData, this.WebConnector, this.Password);
			extraData.Add(EnterpriseReport.TAG_COOKIES, this.m_Cookies);
			return extraData;
		}

		// Token: 0x06000044 RID: 68 RVA: 0x000037B8 File Offset: 0x000027B8
		public static void GetExtraData(NameValuePairs collection, string sWebConnector, string sPassword)
		{
			collection.Add(EnterpriseReport.TAG_WEBCONN, sWebConnector);
			string sValue = EncryptionManager2.EncryptDataToBase64String(sPassword);
			collection.Add(EnterpriseReport.TAG_PASSWORD, sValue);
		}

		// Token: 0x06000045 RID: 69 RVA: 0x000037E8 File Offset: 0x000027E8
		public override void SetExtraData(NameValuePairs collection)
		{
			base.SetExtraData(collection);
			NameValuePair nameValuePair = collection.Lookup(EnterpriseReport.TAG_WEBCONN);
			this.WebConnector = nameValuePair.Value;
			NameValuePair nameValuePair2 = collection.Lookup(EnterpriseReport.TAG_PASSWORD);
			string password = EncryptionManager2.DecryptDataFromBase64String(nameValuePair2.Value);
			this.Password = password;
			NameValuePair nameValuePair3 = collection.Lookup(EnterpriseReport.TAG_COOKIES);
			if (nameValuePair3 != null)
			{
				this.m_Cookies = nameValuePair3.Value;
			}
		}

		// Token: 0x06000046 RID: 70 RVA: 0x0000385C File Offset: 0x0000285C
		public override void UpdateDataWithResponse(ResponseContext response, out bool bUriUpdated)
		{
			bUriUpdated = false;
			NameValuePair nameValuePair = response.ExtraData.Lookup(EnterpriseReport.TAG_LOGONTOKEN);
			string value = nameValuePair.Value;
			if (value != null && value.Length > 0)
			{
				this.LogonToken = value;
				bUriUpdated = true;
			}
			NameValuePair nameValuePair2 = response.ExtraData.Lookup(EnterpriseReport.TAG_COOKIES);
			if (nameValuePair2 != null)
			{
				this.m_Cookies = nameValuePair2.Value;
				bUriUpdated = true;
			}
		}

		// Token: 0x06000047 RID: 71 RVA: 0x000038D4 File Offset: 0x000028D4
		public override bool Equals(object obj)
		{
			EnterpriseReport enterpriseReport = obj as EnterpriseReport;
			bool result;
			if (enterpriseReport == null)
			{
				result = false;
			}
			else
			{
				bool flag = object.Equals(this.ObjectID, enterpriseReport.ObjectID) && object.Equals(this.CmsServer, enterpriseReport.CmsServer) && object.Equals(this.WebConnector, enterpriseReport.WebConnector) && object.Equals(this.Username, enterpriseReport.Username) && object.Equals(this.Password, enterpriseReport.Password) && object.Equals(this.AuthenticationType, enterpriseReport.AuthenticationType) && object.Equals(this.LogonToken, enterpriseReport.LogonToken) && object.Equals(this.ObjectName, enterpriseReport.ObjectName) && base.Equals(enterpriseReport);
				result = flag;
			}
			return result;
		}

		// Token: 0x06000048 RID: 72 RVA: 0x000039A8 File Offset: 0x000029A8
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06000049 RID: 73 RVA: 0x000039C0 File Offset: 0x000029C0
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			base.GetObjectData(info, context);
			info.AddValue(EnterpriseReport.TAG_APS, this.m_sApsServer);
			info.AddValue(EnterpriseReport.TAG_WEBCONN, this.m_sWebConnector);
			info.AddValue(EnterpriseReport.TAG_USERNAME, this.m_sUsername);
			string value = EncryptionManager2.EncryptDataToBase64String(this.m_sPassword);
			info.AddValue(EnterpriseReport.TAG_PASSWORD, value);
			info.AddValue(EnterpriseReport.TAG_AUTHTYPE, this.m_sAuthenticationType);
			info.AddValue(EnterpriseReport.TAG_OBJECTID, this.m_sObjectID);
			info.AddValue(EnterpriseReport.TAG_OBJECTNAME, this.m_sObjectName);
			info.AddValue(EnterpriseReport.TAG_OBJECTTYPE, this.m_eObjectType);
		}

		// Token: 0x04000026 RID: 38
		public static string TAG_APS = "APS";

		// Token: 0x04000027 RID: 39
		public static string TAG_WEBCONN = "WEBCONN";

		// Token: 0x04000028 RID: 40
		public static string TAG_USERNAME = "USER";

		// Token: 0x04000029 RID: 41
		public static string TAG_PASSWORD = "PWD";

		// Token: 0x0400002A RID: 42
		public static string TAG_AUTHTYPE = "AUTH";

		// Token: 0x0400002B RID: 43
		public static string TAG_OBJECTID = "OBJECTID";

		// Token: 0x0400002C RID: 44
		public static string TAG_LOGONTOKEN = "TOKEN";

		// Token: 0x0400002D RID: 45
		public static string TAG_OBJECTNAME = "OBJECTNAME";

		// Token: 0x0400002E RID: 46
		public static string TAG_OBJECTTYPE = "OBJECTTYPE";

		// Token: 0x0400002F RID: 47
		public static readonly string TAG_COOKIES = "COOKIES";

		// Token: 0x04000030 RID: 48
		protected static char CLUSTER_PREFIX = '@';

		// Token: 0x04000031 RID: 49
		protected static char OBJECTID_PREFIX = '#';

		// Token: 0x04000032 RID: 50
		protected static string OBJECTID_PREFIX_ENCODED = HttpUtility.UrlEncode("#");

		// Token: 0x04000033 RID: 51
		protected string m_sApsServer = string.Empty;

		// Token: 0x04000034 RID: 52
		protected string m_sWebConnector = string.Empty;

		// Token: 0x04000035 RID: 53
		protected string m_sUsername = string.Empty;

		// Token: 0x04000036 RID: 54
		protected string m_sPassword = string.Empty;

		// Token: 0x04000037 RID: 55
		protected string m_sAuthenticationType = string.Empty;

		// Token: 0x04000038 RID: 56
		protected string m_sObjectID = string.Empty;

		// Token: 0x04000039 RID: 57
		protected string m_sObjectCUID = string.Empty;

		// Token: 0x0400003A RID: 58
		protected string m_sLogonToken = string.Empty;

		// Token: 0x0400003B RID: 59
		protected string m_sObjectName = string.Empty;

		// Token: 0x0400003C RID: 60
		protected EnumEnterpriseObjectType m_eObjectType = EnumEnterpriseObjectType.INVALID;

		// Token: 0x0400003D RID: 61
		private string m_Cookies = string.Empty;
	}
}
