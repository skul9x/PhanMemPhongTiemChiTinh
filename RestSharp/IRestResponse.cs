using System;
using System.Collections.Generic;
using System.Net;

namespace RestSharp
{
	// Token: 0x0200003F RID: 63
	public interface IRestResponse
	{
		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x06000348 RID: 840
		// (set) Token: 0x06000349 RID: 841
		IRestRequest Request { get; set; }

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x0600034A RID: 842
		// (set) Token: 0x0600034B RID: 843
		string ContentType { get; set; }

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x0600034C RID: 844
		// (set) Token: 0x0600034D RID: 845
		long ContentLength { get; set; }

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x0600034E RID: 846
		// (set) Token: 0x0600034F RID: 847
		string ContentEncoding { get; set; }

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x06000350 RID: 848
		// (set) Token: 0x06000351 RID: 849
		string Content { get; set; }

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x06000352 RID: 850
		// (set) Token: 0x06000353 RID: 851
		HttpStatusCode StatusCode { get; set; }

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x06000354 RID: 852
		// (set) Token: 0x06000355 RID: 853
		string StatusDescription { get; set; }

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x06000356 RID: 854
		// (set) Token: 0x06000357 RID: 855
		byte[] RawBytes { get; set; }

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x06000358 RID: 856
		// (set) Token: 0x06000359 RID: 857
		Uri ResponseUri { get; set; }

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x0600035A RID: 858
		// (set) Token: 0x0600035B RID: 859
		string Server { get; set; }

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x0600035C RID: 860
		IList<RestResponseCookie> Cookies { get; }

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x0600035D RID: 861
		IList<Parameter> Headers { get; }

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x0600035E RID: 862
		// (set) Token: 0x0600035F RID: 863
		ResponseStatus ResponseStatus { get; set; }

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x06000360 RID: 864
		// (set) Token: 0x06000361 RID: 865
		string ErrorMessage { get; set; }

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x06000362 RID: 866
		// (set) Token: 0x06000363 RID: 867
		Exception ErrorException { get; set; }
	}
}
