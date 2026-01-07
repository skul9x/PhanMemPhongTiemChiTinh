using System;
using System.IO;
using System.Net;

namespace HttpWebAdapters
{
	// Token: 0x02000008 RID: 8
	public interface IHttpWebResponse : IDisposable
	{
		// Token: 0x060000A7 RID: 167
		string GetResponseHeader(string headerName);

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060000A8 RID: 168
		// (set) Token: 0x060000A9 RID: 169
		CookieCollection Cookies { get; set; }

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060000AA RID: 170
		string ContentEncoding { get; }

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060000AB RID: 171
		string CharacterSet { get; }

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060000AC RID: 172
		string Server { get; }

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060000AD RID: 173
		DateTime LastModified { get; }

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060000AE RID: 174
		HttpStatusCode StatusCode { get; }

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000AF RID: 175
		string StatusDescription { get; }

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060000B0 RID: 176
		Version ProtocolVersion { get; }

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060000B1 RID: 177
		string Method { get; }

		// Token: 0x060000B2 RID: 178
		void Close();

		// Token: 0x060000B3 RID: 179
		Stream GetResponseStream();

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060000B4 RID: 180
		bool IsFromCache { get; }

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060000B5 RID: 181
		bool IsMutuallyAuthenticated { get; }

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060000B6 RID: 182
		// (set) Token: 0x060000B7 RID: 183
		long ContentLength { get; set; }

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060000B8 RID: 184
		// (set) Token: 0x060000B9 RID: 185
		string ContentType { get; set; }

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060000BA RID: 186
		Uri ResponseUri { get; }

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060000BB RID: 187
		WebHeaderCollection Headers { get; }
	}
}
