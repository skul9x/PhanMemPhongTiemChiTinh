using System;
using System.Net;
using HttpWebAdapters.Adapters;

namespace HttpWebAdapters
{
	// Token: 0x02000006 RID: 6
	public class HttpWebRequestFactory : IHttpWebRequestFactory
	{
		// Token: 0x060000A0 RID: 160 RVA: 0x00002874 File Offset: 0x00000A74
		public IHttpWebRequest Create(string url)
		{
			return new HttpWebRequestAdapter((HttpWebRequest)WebRequest.Create(url));
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00002898 File Offset: 0x00000A98
		public IHttpWebRequest Create(Uri url)
		{
			return new HttpWebRequestAdapter((HttpWebRequest)WebRequest.Create(url));
		}
	}
}
