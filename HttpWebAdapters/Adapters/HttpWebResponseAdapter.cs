using System;
using System.IO;
using System.Net;

namespace HttpWebAdapters.Adapters
{
	// Token: 0x02000009 RID: 9
	public class HttpWebResponseAdapter : IHttpWebResponse, IDisposable
	{
		// Token: 0x060000BC RID: 188 RVA: 0x00002951 File Offset: 0x00000B51
		public HttpWebResponseAdapter(WebResponse response)
		{
			this.response = response;
		}

		// Token: 0x060000BD RID: 189 RVA: 0x00002964 File Offset: 0x00000B64
		public string GetResponseHeader(string headerName)
		{
			string responseHeader;
			try
			{
				responseHeader = ((HttpWebResponse)this.response).GetResponseHeader(headerName);
			}
			catch (InvalidCastException)
			{
				responseHeader = ((WebResponseStub)this.response).GetResponseHeader(headerName);
			}
			return responseHeader;
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060000BE RID: 190 RVA: 0x000029B0 File Offset: 0x00000BB0
		// (set) Token: 0x060000BF RID: 191 RVA: 0x000029FC File Offset: 0x00000BFC
		public CookieCollection Cookies
		{
			get
			{
				CookieCollection cookies;
				try
				{
					cookies = ((HttpWebResponse)this.response).Cookies;
				}
				catch (InvalidCastException)
				{
					cookies = ((WebResponseStub)this.response).Cookies;
				}
				return cookies;
			}
			set
			{
				try
				{
					((HttpWebResponse)this.response).Cookies = value;
				}
				catch (InvalidCastException)
				{
					((WebResponseStub)this.response).Cookies = value;
				}
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060000C0 RID: 192 RVA: 0x00002A48 File Offset: 0x00000C48
		public string ContentEncoding
		{
			get
			{
				string contentEncoding;
				try
				{
					contentEncoding = ((HttpWebResponse)this.response).ContentEncoding;
				}
				catch (InvalidCastException)
				{
					contentEncoding = ((WebResponseStub)this.response).ContentEncoding;
				}
				return contentEncoding;
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060000C1 RID: 193 RVA: 0x00002A94 File Offset: 0x00000C94
		public string CharacterSet
		{
			get
			{
				string characterSet;
				try
				{
					characterSet = ((HttpWebResponse)this.response).CharacterSet;
				}
				catch (InvalidCastException)
				{
					characterSet = ((WebResponseStub)this.response).CharacterSet;
				}
				return characterSet;
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060000C2 RID: 194 RVA: 0x00002AE0 File Offset: 0x00000CE0
		public string Server
		{
			get
			{
				string server;
				try
				{
					server = ((HttpWebResponse)this.response).Server;
				}
				catch (InvalidCastException)
				{
					server = ((WebResponseStub)this.response).Server;
				}
				return server;
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x00002B2C File Offset: 0x00000D2C
		public DateTime LastModified
		{
			get
			{
				DateTime lastModified;
				try
				{
					lastModified = ((HttpWebResponse)this.response).LastModified;
				}
				catch (InvalidCastException)
				{
					lastModified = ((WebResponseStub)this.response).LastModified;
				}
				return lastModified;
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060000C4 RID: 196 RVA: 0x00002B78 File Offset: 0x00000D78
		public HttpStatusCode StatusCode
		{
			get
			{
				HttpStatusCode statusCode;
				try
				{
					statusCode = ((HttpWebResponse)this.response).StatusCode;
				}
				catch (InvalidCastException)
				{
					statusCode = ((WebResponseStub)this.response).StatusCode;
				}
				return statusCode;
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x00002BC4 File Offset: 0x00000DC4
		public string StatusDescription
		{
			get
			{
				string statusDescription;
				try
				{
					statusDescription = ((HttpWebResponse)this.response).StatusDescription;
				}
				catch (InvalidCastException)
				{
					statusDescription = ((WebResponseStub)this.response).StatusDescription;
				}
				return statusDescription;
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060000C6 RID: 198 RVA: 0x00002C10 File Offset: 0x00000E10
		public Version ProtocolVersion
		{
			get
			{
				Version protocolVersion;
				try
				{
					protocolVersion = ((HttpWebResponse)this.response).ProtocolVersion;
				}
				catch (InvalidCastException)
				{
					protocolVersion = ((WebResponseStub)this.response).ProtocolVersion;
				}
				return protocolVersion;
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x00002C5C File Offset: 0x00000E5C
		public string Method
		{
			get
			{
				string method;
				try
				{
					method = ((HttpWebResponse)this.response).Method;
				}
				catch (InvalidCastException)
				{
					method = ((WebResponseStub)this.response).Method;
				}
				return method;
			}
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x00002CA8 File Offset: 0x00000EA8
		public void Close()
		{
			this.response.Close();
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00002CB8 File Offset: 0x00000EB8
		public Stream GetResponseStream()
		{
			return this.response.GetResponseStream();
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060000CA RID: 202 RVA: 0x00002CD8 File Offset: 0x00000ED8
		public bool IsFromCache
		{
			get
			{
				return this.response.IsFromCache;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060000CB RID: 203 RVA: 0x00002CF8 File Offset: 0x00000EF8
		public bool IsMutuallyAuthenticated
		{
			get
			{
				return this.response.IsMutuallyAuthenticated;
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060000CC RID: 204 RVA: 0x00002D18 File Offset: 0x00000F18
		// (set) Token: 0x060000CD RID: 205 RVA: 0x00002D35 File Offset: 0x00000F35
		public long ContentLength
		{
			get
			{
				return this.response.ContentLength;
			}
			set
			{
				this.response.ContentLength = value;
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060000CE RID: 206 RVA: 0x00002D48 File Offset: 0x00000F48
		// (set) Token: 0x060000CF RID: 207 RVA: 0x00002D65 File Offset: 0x00000F65
		public string ContentType
		{
			get
			{
				return this.response.ContentType;
			}
			set
			{
				this.response.ContentType = value;
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060000D0 RID: 208 RVA: 0x00002D78 File Offset: 0x00000F78
		public Uri ResponseUri
		{
			get
			{
				return this.response.ResponseUri;
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060000D1 RID: 209 RVA: 0x00002D98 File Offset: 0x00000F98
		public WebHeaderCollection Headers
		{
			get
			{
				return this.response.Headers;
			}
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00002DB5 File Offset: 0x00000FB5
		public void Dispose()
		{
			this.response.Close();
		}

		// Token: 0x04000009 RID: 9
		private WebResponse response;
	}
}
