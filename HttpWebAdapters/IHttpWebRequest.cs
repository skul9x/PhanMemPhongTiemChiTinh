using System;
using System.IO;
using System.Net;
using System.Security.Cryptography.X509Certificates;

namespace HttpWebAdapters
{
	// Token: 0x02000004 RID: 4
	public interface IHttpWebRequest
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000005 RID: 5
		// (set) Token: 0x06000006 RID: 6
		HttpWebRequestMethod Method { get; set; }

		// Token: 0x06000007 RID: 7
		IHttpWebResponse GetResponse();

		// Token: 0x06000008 RID: 8
		Stream GetRequestStream();

		// Token: 0x06000009 RID: 9
		void Abort();

		// Token: 0x0600000A RID: 10
		void AddRange(int from, int to);

		// Token: 0x0600000B RID: 11
		void AddRange(int range);

		// Token: 0x0600000C RID: 12
		void AddRange(string rangeSpecifier, int from, int to);

		// Token: 0x0600000D RID: 13
		void AddRange(string rangeSpecifier, int range);

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000E RID: 14
		// (set) Token: 0x0600000F RID: 15
		bool AllowAutoRedirect { get; set; }

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000010 RID: 16
		// (set) Token: 0x06000011 RID: 17
		bool AllowWriteStreamBuffering { get; set; }

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000012 RID: 18
		bool HaveResponse { get; }

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000013 RID: 19
		// (set) Token: 0x06000014 RID: 20
		bool KeepAlive { get; set; }

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000015 RID: 21
		// (set) Token: 0x06000016 RID: 22
		bool Pipelined { get; set; }

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000017 RID: 23
		// (set) Token: 0x06000018 RID: 24
		bool PreAuthenticate { get; set; }

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000019 RID: 25
		// (set) Token: 0x0600001A RID: 26
		bool UnsafeAuthenticatedConnectionSharing { get; set; }

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600001B RID: 27
		// (set) Token: 0x0600001C RID: 28
		bool SendChunked { get; set; }

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600001D RID: 29
		// (set) Token: 0x0600001E RID: 30
		DecompressionMethods AutomaticDecompression { get; set; }

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600001F RID: 31
		// (set) Token: 0x06000020 RID: 32
		int MaximumResponseHeadersLength { get; set; }

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000021 RID: 33
		// (set) Token: 0x06000022 RID: 34
		X509CertificateCollection ClientCertificates { get; set; }

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000023 RID: 35
		// (set) Token: 0x06000024 RID: 36
		CookieContainer CookieContainer { get; set; }

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000025 RID: 37
		Uri RequestUri { get; }

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000026 RID: 38
		// (set) Token: 0x06000027 RID: 39
		long ContentLength { get; set; }

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000028 RID: 40
		// (set) Token: 0x06000029 RID: 41
		int Timeout { get; set; }

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600002A RID: 42
		// (set) Token: 0x0600002B RID: 43
		int ReadWriteTimeout { get; set; }

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600002C RID: 44
		Uri Address { get; }

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600002D RID: 45
		ServicePoint ServicePoint { get; }

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600002E RID: 46
		// (set) Token: 0x0600002F RID: 47
		int MaximumAutomaticRedirections { get; set; }

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000030 RID: 48
		// (set) Token: 0x06000031 RID: 49
		ICredentials Credentials { get; set; }

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000032 RID: 50
		// (set) Token: 0x06000033 RID: 51
		bool UseDefaultCredentials { get; set; }

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000034 RID: 52
		// (set) Token: 0x06000035 RID: 53
		string ConnectionGroupName { get; set; }

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000036 RID: 54
		// (set) Token: 0x06000037 RID: 55
		WebHeaderCollection Headers { get; set; }

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000038 RID: 56
		// (set) Token: 0x06000039 RID: 57
		IWebProxy Proxy { get; set; }

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600003A RID: 58
		// (set) Token: 0x0600003B RID: 59
		Version ProtocolVersion { get; set; }

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600003C RID: 60
		// (set) Token: 0x0600003D RID: 61
		string ContentType { get; set; }

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600003E RID: 62
		// (set) Token: 0x0600003F RID: 63
		string MediaType { get; set; }

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000040 RID: 64
		// (set) Token: 0x06000041 RID: 65
		string TransferEncoding { get; set; }

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000042 RID: 66
		// (set) Token: 0x06000043 RID: 67
		string Connection { get; set; }

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000044 RID: 68
		// (set) Token: 0x06000045 RID: 69
		string Accept { get; set; }

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000046 RID: 70
		// (set) Token: 0x06000047 RID: 71
		string Referer { get; set; }

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000048 RID: 72
		// (set) Token: 0x06000049 RID: 73
		string UserAgent { get; set; }

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x0600004A RID: 74
		// (set) Token: 0x0600004B RID: 75
		string Expect { get; set; }

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600004C RID: 76
		// (set) Token: 0x0600004D RID: 77
		DateTime IfModifiedSince { get; set; }

		// Token: 0x0600004E RID: 78
		IAsyncResult BeginGetResponse(AsyncCallback callback, object state);

		// Token: 0x0600004F RID: 79
		IHttpWebResponse EndGetResponse(IAsyncResult result);

		// Token: 0x06000050 RID: 80
		IAsyncResult BeginGetRequestStream(AsyncCallback callback, object state);

		// Token: 0x06000051 RID: 81
		Stream EndGetRequestStream(IAsyncResult result);
	}
}
