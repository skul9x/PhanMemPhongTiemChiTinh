using System;
using System.ComponentModel;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Text;
using System.Web;

namespace CrystalDecisions.Shared
{
	// Token: 0x02000007 RID: 7
	[CLSCompliant(true)]
	[Serializable]
	public abstract class ReportComponentBase : Component, IReportComponent, ISerializable
	{
		// Token: 0x06000016 RID: 22 RVA: 0x00002B5C File Offset: 0x00001B5C
		public ReportComponentBase()
		{
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002B79 File Offset: 0x00001B79
		public ReportComponentBase(SerializationInfo info, StreamingContext context)
		{
			this.m_sWebServiceUrl = info.GetString(ReportComponentBase.TAG_WEBSERVICEURL);
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000018 RID: 24 RVA: 0x00002BA8 File Offset: 0x00001BA8
		// (set) Token: 0x06000019 RID: 25 RVA: 0x00002BC0 File Offset: 0x00001BC0
		public virtual string WebServiceUrl
		{
			get
			{
				return this.m_sWebServiceUrl;
			}
			set
			{
				this.m_sWebServiceUrl = value;
			}
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002BCC File Offset: 0x00001BCC
		public virtual string ToUri()
		{
			return null;
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600001B RID: 27 RVA: 0x00002BE0 File Offset: 0x00001BE0
		// (set) Token: 0x0600001C RID: 28 RVA: 0x00002BF8 File Offset: 0x00001BF8
		public virtual IReportSource ReportSource
		{
			get
			{
				return this.m_rptSource;
			}
			set
			{
				this.m_rptSource = value;
			}
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002C04 File Offset: 0x00001C04
		public virtual NameValuePairs GetExtraData()
		{
			return new NameValuePairs
			{
				{
					ReportComponentBase.TAG_WEBSERVICEURL,
					this.WebServiceUrl
				}
			};
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002C30 File Offset: 0x00001C30
		public virtual void SetExtraData(NameValuePairs collection)
		{
			NameValuePair nameValuePair = collection.Lookup(ReportComponentBase.TAG_WEBSERVICEURL);
			this.WebServiceUrl = nameValuePair.Value;
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002C57 File Offset: 0x00001C57
		public virtual void UpdateDataWithResponse(ResponseContext response, out bool bUriUpdated)
		{
			bUriUpdated = false;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002C60 File Offset: 0x00001C60
		public static bool FromStringHelper(string sKey, string sValue, IReportComponent rptComp)
		{
			bool result;
			if (sKey.Equals(ReportComponentBase.TAG_WEBSERVICEURL))
			{
				rptComp.WebServiceUrl = HttpUtility.UrlDecode(sValue);
				result = true;
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002C98 File Offset: 0x00001C98
		public void ToStringHelper(StringBuilder sb)
		{
			if (this.WebServiceUrl != null && this.WebServiceUrl.Length > 0)
			{
				if (sb.Length > 0)
				{
					sb.Append(ReportComponentFactory.URI_AND);
				}
				sb.Append(ReportComponentBase.TAG_WEBSERVICEURL);
				sb.Append(ReportComponentFactory.URI_EQUALS);
				string value = HttpUtility.UrlEncode(this.WebServiceUrl);
				sb.Append(value);
			}
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002D14 File Offset: 0x00001D14
		public override bool Equals(object obj)
		{
			ReportComponentBase reportComponentBase = obj as ReportComponentBase;
			bool result;
			if (reportComponentBase == null)
			{
				result = false;
			}
			else
			{
				bool flag = object.Equals(this.WebServiceUrl, reportComponentBase.WebServiceUrl) && object.Equals(this.m_rptSource, reportComponentBase.m_rptSource);
				result = flag;
			}
			return result;
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002D68 File Offset: 0x00001D68
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002D80 File Offset: 0x00001D80
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.AddValue(ReportComponentBase.TAG_WEBSERVICEURL, this.m_sWebServiceUrl);
		}

		// Token: 0x04000023 RID: 35
		public static string TAG_WEBSERVICEURL = "WEBSERVICEURL";

		// Token: 0x04000024 RID: 36
		protected string m_sWebServiceUrl = string.Empty;

		// Token: 0x04000025 RID: 37
		protected IReportSource m_rptSource = null;
	}
}
