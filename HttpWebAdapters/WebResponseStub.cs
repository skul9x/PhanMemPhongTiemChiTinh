using System;
using System.Net;

namespace HttpWebAdapters
{
	// Token: 0x0200000A RID: 10
	public class WebResponseStub : WebResponse, IHttpWebResponse, IDisposable
	{
		// Token: 0x060000D3 RID: 211 RVA: 0x00002DC4 File Offset: 0x00000FC4
		public string GetResponseHeader(string headerName)
		{
			throw new NotImplementedException();
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060000D4 RID: 212 RVA: 0x00002DCC File Offset: 0x00000FCC
		// (set) Token: 0x060000D5 RID: 213 RVA: 0x00002DE4 File Offset: 0x00000FE4
		public CookieCollection Cookies
		{
			get
			{
				return this.cookies;
			}
			set
			{
				this.cookies = value;
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060000D6 RID: 214 RVA: 0x00002DF0 File Offset: 0x00000FF0
		// (set) Token: 0x060000D7 RID: 215 RVA: 0x00002E08 File Offset: 0x00001008
		public string ContentEncoding
		{
			get
			{
				return this.contentEncoding;
			}
			set
			{
				this.contentEncoding = value;
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060000D8 RID: 216 RVA: 0x00002E14 File Offset: 0x00001014
		// (set) Token: 0x060000D9 RID: 217 RVA: 0x00002E2C File Offset: 0x0000102C
		public string CharacterSet
		{
			get
			{
				return this.characterSet;
			}
			set
			{
				this.characterSet = value;
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060000DA RID: 218 RVA: 0x00002E38 File Offset: 0x00001038
		// (set) Token: 0x060000DB RID: 219 RVA: 0x00002E50 File Offset: 0x00001050
		public string Server
		{
			get
			{
				return this.server;
			}
			set
			{
				this.server = value;
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060000DC RID: 220 RVA: 0x00002E5C File Offset: 0x0000105C
		// (set) Token: 0x060000DD RID: 221 RVA: 0x00002E74 File Offset: 0x00001074
		public DateTime LastModified
		{
			get
			{
				return this.lastModified;
			}
			set
			{
				this.lastModified = value;
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060000DE RID: 222 RVA: 0x00002E80 File Offset: 0x00001080
		// (set) Token: 0x060000DF RID: 223 RVA: 0x00002E98 File Offset: 0x00001098
		public HttpStatusCode StatusCode
		{
			get
			{
				return this.statusCode;
			}
			set
			{
				this.statusCode = value;
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060000E0 RID: 224 RVA: 0x00002EA4 File Offset: 0x000010A4
		// (set) Token: 0x060000E1 RID: 225 RVA: 0x00002EBC File Offset: 0x000010BC
		public string StatusDescription
		{
			get
			{
				return this.statusDescription;
			}
			set
			{
				this.statusDescription = value;
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060000E2 RID: 226 RVA: 0x00002EC8 File Offset: 0x000010C8
		// (set) Token: 0x060000E3 RID: 227 RVA: 0x00002EE0 File Offset: 0x000010E0
		public Version ProtocolVersion
		{
			get
			{
				return this.protocolVersion;
			}
			set
			{
				this.protocolVersion = value;
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060000E4 RID: 228 RVA: 0x00002EEC File Offset: 0x000010EC
		// (set) Token: 0x060000E5 RID: 229 RVA: 0x00002F04 File Offset: 0x00001104
		public string Method
		{
			get
			{
				return this.method;
			}
			set
			{
				this.method = value;
			}
		}

		// Token: 0x0400000A RID: 10
		private CookieCollection cookies;

		// Token: 0x0400000B RID: 11
		private string contentEncoding;

		// Token: 0x0400000C RID: 12
		private string characterSet;

		// Token: 0x0400000D RID: 13
		private string server;

		// Token: 0x0400000E RID: 14
		private DateTime lastModified;

		// Token: 0x0400000F RID: 15
		private HttpStatusCode statusCode;

		// Token: 0x04000010 RID: 16
		private string statusDescription;

		// Token: 0x04000011 RID: 17
		private Version protocolVersion;

		// Token: 0x04000012 RID: 18
		private string method;
	}
}
