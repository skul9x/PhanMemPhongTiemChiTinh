using System;
using System.Net;
using System.Text;
using HttpWebAdapters.Adapters;

namespace HttpWebAdapters
{
	// Token: 0x02000003 RID: 3
	public class BasicAuthHttpWebRequestFactory : IHttpWebRequestFactory
	{
		// Token: 0x06000002 RID: 2 RVA: 0x00002050 File Offset: 0x00000250
		public BasicAuthHttpWebRequestFactory(string username, string password)
		{
			this.username = username;
			this.password = password;
		}

		// Token: 0x06000003 RID: 3 RVA: 0x0000206C File Offset: 0x0000026C
		public IHttpWebRequest Create(string url)
		{
			return this.Create(new Uri(url));
		}

		// Token: 0x06000004 RID: 4 RVA: 0x0000208C File Offset: 0x0000028C
		public IHttpWebRequest Create(Uri url)
		{
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(url);
			string str = Convert.ToBase64String(Encoding.ASCII.GetBytes(this.username + ":" + this.password));
			httpWebRequest.Headers.Add("Authorization", "Basic " + str);
			return new HttpWebRequestAdapter(httpWebRequest);
		}

		// Token: 0x04000001 RID: 1
		private readonly string username;

		// Token: 0x04000002 RID: 2
		private readonly string password;
	}
}
