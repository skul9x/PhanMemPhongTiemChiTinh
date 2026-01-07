using System;
using System.Net;

namespace RestSharp
{
	// Token: 0x02000045 RID: 69
	public class RestRequestAsyncHandle
	{
		// Token: 0x06000445 RID: 1093 RVA: 0x0000CBE9 File Offset: 0x0000ADE9
		public RestRequestAsyncHandle()
		{
		}

		// Token: 0x06000446 RID: 1094 RVA: 0x0000CBF1 File Offset: 0x0000ADF1
		public RestRequestAsyncHandle(HttpWebRequest webRequest)
		{
			this.WebRequest = webRequest;
		}

		// Token: 0x06000447 RID: 1095 RVA: 0x0000CC00 File Offset: 0x0000AE00
		public void Abort()
		{
			if (this.WebRequest != null)
			{
				this.WebRequest.Abort();
			}
		}

		// Token: 0x0400013A RID: 314
		public HttpWebRequest WebRequest;
	}
}
