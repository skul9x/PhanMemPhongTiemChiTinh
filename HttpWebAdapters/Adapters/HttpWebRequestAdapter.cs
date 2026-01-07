using System;
using System.IO;
using System.Net;
using System.Security.Cryptography.X509Certificates;

namespace HttpWebAdapters.Adapters
{
	// Token: 0x02000005 RID: 5
	public class HttpWebRequestAdapter : IHttpWebRequest
	{
		// Token: 0x06000052 RID: 82 RVA: 0x000020F2 File Offset: 0x000002F2
		public HttpWebRequestAdapter(HttpWebRequest request)
		{
			this.request = request;
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000053 RID: 83 RVA: 0x00002104 File Offset: 0x00000304
		// (set) Token: 0x06000054 RID: 84 RVA: 0x00002126 File Offset: 0x00000326
		public HttpWebRequestMethod Method
		{
			get
			{
				return HttpWebRequestMethod.Parse(this.request.Method);
			}
			set
			{
				this.request.Method = value.ToString();
			}
		}

		// Token: 0x06000055 RID: 85 RVA: 0x0000213C File Offset: 0x0000033C
		public IHttpWebResponse GetResponse()
		{
			return new HttpWebResponseAdapter(this.request.GetResponse());
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00002160 File Offset: 0x00000360
		public IAsyncResult BeginGetResponse(AsyncCallback callback, object state)
		{
			return this.request.BeginGetResponse(callback, state);
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00002180 File Offset: 0x00000380
		public IHttpWebResponse EndGetResponse(IAsyncResult result)
		{
			return new HttpWebResponseAdapter(this.request.EndGetResponse(result));
		}

		// Token: 0x06000058 RID: 88 RVA: 0x000021A4 File Offset: 0x000003A4
		public IAsyncResult BeginGetRequestStream(AsyncCallback callback, object state)
		{
			return this.request.BeginGetRequestStream(callback, state);
		}

		// Token: 0x06000059 RID: 89 RVA: 0x000021C4 File Offset: 0x000003C4
		public Stream EndGetRequestStream(IAsyncResult result)
		{
			return this.request.EndGetRequestStream(result);
		}

		// Token: 0x0600005A RID: 90 RVA: 0x000021E4 File Offset: 0x000003E4
		public Stream GetRequestStream()
		{
			return this.request.GetRequestStream();
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00002201 File Offset: 0x00000401
		public void Abort()
		{
			this.request.Abort();
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00002210 File Offset: 0x00000410
		public void AddRange(int from, int to)
		{
			this.request.AddRange(from, to);
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00002221 File Offset: 0x00000421
		public void AddRange(int range)
		{
			this.request.AddRange(range);
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00002231 File Offset: 0x00000431
		public void AddRange(string rangeSpecifier, int from, int to)
		{
			this.request.AddRange(rangeSpecifier, from, to);
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00002243 File Offset: 0x00000443
		public void AddRange(string rangeSpecifier, int range)
		{
			this.request.AddRange(rangeSpecifier, range);
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000060 RID: 96 RVA: 0x00002254 File Offset: 0x00000454
		// (set) Token: 0x06000061 RID: 97 RVA: 0x00002271 File Offset: 0x00000471
		public bool AllowAutoRedirect
		{
			get
			{
				return this.request.AllowAutoRedirect;
			}
			set
			{
				this.request.AllowAutoRedirect = value;
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000062 RID: 98 RVA: 0x00002284 File Offset: 0x00000484
		// (set) Token: 0x06000063 RID: 99 RVA: 0x000022A1 File Offset: 0x000004A1
		public bool AllowWriteStreamBuffering
		{
			get
			{
				return this.request.AllowWriteStreamBuffering;
			}
			set
			{
				this.request.AllowWriteStreamBuffering = value;
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000064 RID: 100 RVA: 0x000022B4 File Offset: 0x000004B4
		public bool HaveResponse
		{
			get
			{
				return this.request.HaveResponse;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000065 RID: 101 RVA: 0x000022D4 File Offset: 0x000004D4
		// (set) Token: 0x06000066 RID: 102 RVA: 0x000022F1 File Offset: 0x000004F1
		public bool KeepAlive
		{
			get
			{
				return this.request.KeepAlive;
			}
			set
			{
				this.request.KeepAlive = value;
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000067 RID: 103 RVA: 0x00002304 File Offset: 0x00000504
		// (set) Token: 0x06000068 RID: 104 RVA: 0x00002321 File Offset: 0x00000521
		public bool Pipelined
		{
			get
			{
				return this.request.Pipelined;
			}
			set
			{
				this.request.Pipelined = value;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000069 RID: 105 RVA: 0x00002334 File Offset: 0x00000534
		// (set) Token: 0x0600006A RID: 106 RVA: 0x00002351 File Offset: 0x00000551
		public bool PreAuthenticate
		{
			get
			{
				return this.request.PreAuthenticate;
			}
			set
			{
				this.request.PreAuthenticate = value;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600006B RID: 107 RVA: 0x00002364 File Offset: 0x00000564
		// (set) Token: 0x0600006C RID: 108 RVA: 0x00002381 File Offset: 0x00000581
		public bool UnsafeAuthenticatedConnectionSharing
		{
			get
			{
				return this.request.UnsafeAuthenticatedConnectionSharing;
			}
			set
			{
				this.request.UnsafeAuthenticatedConnectionSharing = value;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600006D RID: 109 RVA: 0x00002394 File Offset: 0x00000594
		// (set) Token: 0x0600006E RID: 110 RVA: 0x000023B1 File Offset: 0x000005B1
		public bool SendChunked
		{
			get
			{
				return this.request.SendChunked;
			}
			set
			{
				this.request.SendChunked = value;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x0600006F RID: 111 RVA: 0x000023C4 File Offset: 0x000005C4
		// (set) Token: 0x06000070 RID: 112 RVA: 0x000023E1 File Offset: 0x000005E1
		public DecompressionMethods AutomaticDecompression
		{
			get
			{
				return this.request.AutomaticDecompression;
			}
			set
			{
				this.request.AutomaticDecompression = value;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000071 RID: 113 RVA: 0x000023F4 File Offset: 0x000005F4
		// (set) Token: 0x06000072 RID: 114 RVA: 0x00002411 File Offset: 0x00000611
		public int MaximumResponseHeadersLength
		{
			get
			{
				return this.request.MaximumResponseHeadersLength;
			}
			set
			{
				this.request.MaximumResponseHeadersLength = value;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000073 RID: 115 RVA: 0x00002424 File Offset: 0x00000624
		// (set) Token: 0x06000074 RID: 116 RVA: 0x00002441 File Offset: 0x00000641
		public X509CertificateCollection ClientCertificates
		{
			get
			{
				return this.request.ClientCertificates;
			}
			set
			{
				this.request.ClientCertificates = value;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000075 RID: 117 RVA: 0x00002454 File Offset: 0x00000654
		// (set) Token: 0x06000076 RID: 118 RVA: 0x00002471 File Offset: 0x00000671
		public CookieContainer CookieContainer
		{
			get
			{
				return this.request.CookieContainer;
			}
			set
			{
				this.request.CookieContainer = value;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000077 RID: 119 RVA: 0x00002484 File Offset: 0x00000684
		public Uri RequestUri
		{
			get
			{
				return this.request.RequestUri;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000078 RID: 120 RVA: 0x000024A4 File Offset: 0x000006A4
		// (set) Token: 0x06000079 RID: 121 RVA: 0x000024C1 File Offset: 0x000006C1
		public long ContentLength
		{
			get
			{
				return this.request.ContentLength;
			}
			set
			{
				this.request.ContentLength = value;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600007A RID: 122 RVA: 0x000024D4 File Offset: 0x000006D4
		// (set) Token: 0x0600007B RID: 123 RVA: 0x000024F1 File Offset: 0x000006F1
		public int Timeout
		{
			get
			{
				return this.request.Timeout;
			}
			set
			{
				this.request.Timeout = value;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600007C RID: 124 RVA: 0x00002504 File Offset: 0x00000704
		// (set) Token: 0x0600007D RID: 125 RVA: 0x00002521 File Offset: 0x00000721
		public int ReadWriteTimeout
		{
			get
			{
				return this.request.ReadWriteTimeout;
			}
			set
			{
				this.request.ReadWriteTimeout = value;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x0600007E RID: 126 RVA: 0x00002534 File Offset: 0x00000734
		public Uri Address
		{
			get
			{
				return this.request.Address;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x0600007F RID: 127 RVA: 0x00002554 File Offset: 0x00000754
		public ServicePoint ServicePoint
		{
			get
			{
				return this.request.ServicePoint;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000080 RID: 128 RVA: 0x00002574 File Offset: 0x00000774
		// (set) Token: 0x06000081 RID: 129 RVA: 0x00002591 File Offset: 0x00000791
		public int MaximumAutomaticRedirections
		{
			get
			{
				return this.request.MaximumAutomaticRedirections;
			}
			set
			{
				this.request.MaximumAutomaticRedirections = value;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000082 RID: 130 RVA: 0x000025A4 File Offset: 0x000007A4
		// (set) Token: 0x06000083 RID: 131 RVA: 0x000025C1 File Offset: 0x000007C1
		public ICredentials Credentials
		{
			get
			{
				return this.request.Credentials;
			}
			set
			{
				this.request.Credentials = value;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000084 RID: 132 RVA: 0x000025D4 File Offset: 0x000007D4
		// (set) Token: 0x06000085 RID: 133 RVA: 0x000025F1 File Offset: 0x000007F1
		public bool UseDefaultCredentials
		{
			get
			{
				return this.request.UseDefaultCredentials;
			}
			set
			{
				this.request.UseDefaultCredentials = value;
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000086 RID: 134 RVA: 0x00002604 File Offset: 0x00000804
		// (set) Token: 0x06000087 RID: 135 RVA: 0x00002621 File Offset: 0x00000821
		public string ConnectionGroupName
		{
			get
			{
				return this.request.ConnectionGroupName;
			}
			set
			{
				this.request.ConnectionGroupName = value;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000088 RID: 136 RVA: 0x00002634 File Offset: 0x00000834
		// (set) Token: 0x06000089 RID: 137 RVA: 0x00002651 File Offset: 0x00000851
		public WebHeaderCollection Headers
		{
			get
			{
				return this.request.Headers;
			}
			set
			{
				this.request.Headers = value;
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x0600008A RID: 138 RVA: 0x00002664 File Offset: 0x00000864
		// (set) Token: 0x0600008B RID: 139 RVA: 0x00002681 File Offset: 0x00000881
		public IWebProxy Proxy
		{
			get
			{
				return this.request.Proxy;
			}
			set
			{
				this.request.Proxy = value;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x0600008C RID: 140 RVA: 0x00002694 File Offset: 0x00000894
		// (set) Token: 0x0600008D RID: 141 RVA: 0x000026B1 File Offset: 0x000008B1
		public Version ProtocolVersion
		{
			get
			{
				return this.request.ProtocolVersion;
			}
			set
			{
				this.request.ProtocolVersion = value;
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x0600008E RID: 142 RVA: 0x000026C4 File Offset: 0x000008C4
		// (set) Token: 0x0600008F RID: 143 RVA: 0x000026E1 File Offset: 0x000008E1
		public string ContentType
		{
			get
			{
				return this.request.ContentType;
			}
			set
			{
				this.request.ContentType = value;
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000090 RID: 144 RVA: 0x000026F4 File Offset: 0x000008F4
		// (set) Token: 0x06000091 RID: 145 RVA: 0x00002711 File Offset: 0x00000911
		public string MediaType
		{
			get
			{
				return this.request.MediaType;
			}
			set
			{
				this.request.MediaType = value;
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000092 RID: 146 RVA: 0x00002724 File Offset: 0x00000924
		// (set) Token: 0x06000093 RID: 147 RVA: 0x00002741 File Offset: 0x00000941
		public string TransferEncoding
		{
			get
			{
				return this.request.TransferEncoding;
			}
			set
			{
				this.request.TransferEncoding = value;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000094 RID: 148 RVA: 0x00002754 File Offset: 0x00000954
		// (set) Token: 0x06000095 RID: 149 RVA: 0x00002771 File Offset: 0x00000971
		public string Connection
		{
			get
			{
				return this.request.Connection;
			}
			set
			{
				this.request.Connection = value;
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000096 RID: 150 RVA: 0x00002784 File Offset: 0x00000984
		// (set) Token: 0x06000097 RID: 151 RVA: 0x000027A1 File Offset: 0x000009A1
		public string Accept
		{
			get
			{
				return this.request.Accept;
			}
			set
			{
				this.request.Accept = value;
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000098 RID: 152 RVA: 0x000027B4 File Offset: 0x000009B4
		// (set) Token: 0x06000099 RID: 153 RVA: 0x000027D1 File Offset: 0x000009D1
		public string Referer
		{
			get
			{
				return this.request.Referer;
			}
			set
			{
				this.request.Referer = value;
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x0600009A RID: 154 RVA: 0x000027E4 File Offset: 0x000009E4
		// (set) Token: 0x0600009B RID: 155 RVA: 0x00002801 File Offset: 0x00000A01
		public string UserAgent
		{
			get
			{
				return this.request.UserAgent;
			}
			set
			{
				this.request.UserAgent = value;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x0600009C RID: 156 RVA: 0x00002814 File Offset: 0x00000A14
		// (set) Token: 0x0600009D RID: 157 RVA: 0x00002831 File Offset: 0x00000A31
		public string Expect
		{
			get
			{
				return this.request.Expect;
			}
			set
			{
				this.request.Expect = value;
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x0600009E RID: 158 RVA: 0x00002844 File Offset: 0x00000A44
		// (set) Token: 0x0600009F RID: 159 RVA: 0x00002861 File Offset: 0x00000A61
		public DateTime IfModifiedSince
		{
			get
			{
				return this.request.IfModifiedSince;
			}
			set
			{
				this.request.IfModifiedSince = value;
			}
		}

		// Token: 0x04000003 RID: 3
		private HttpWebRequest request;
	}
}
