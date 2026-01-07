using System;
using System.Collections.Generic;
using System.Net;

namespace RestSharp
{
	// Token: 0x0200003A RID: 58
	public interface IHttpResponse
	{
		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x060002A2 RID: 674
		// (set) Token: 0x060002A3 RID: 675
		string ContentType { get; set; }

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x060002A4 RID: 676
		// (set) Token: 0x060002A5 RID: 677
		long ContentLength { get; set; }

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x060002A6 RID: 678
		// (set) Token: 0x060002A7 RID: 679
		string ContentEncoding { get; set; }

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x060002A8 RID: 680
		string Content { get; }

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x060002A9 RID: 681
		// (set) Token: 0x060002AA RID: 682
		HttpStatusCode StatusCode { get; set; }

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x060002AB RID: 683
		// (set) Token: 0x060002AC RID: 684
		string StatusDescription { get; set; }

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x060002AD RID: 685
		// (set) Token: 0x060002AE RID: 686
		byte[] RawBytes { get; set; }

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x060002AF RID: 687
		// (set) Token: 0x060002B0 RID: 688
		Uri ResponseUri { get; set; }

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x060002B1 RID: 689
		// (set) Token: 0x060002B2 RID: 690
		string Server { get; set; }

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x060002B3 RID: 691
		IList<HttpHeader> Headers { get; }

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x060002B4 RID: 692
		IList<HttpCookie> Cookies { get; }

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x060002B5 RID: 693
		// (set) Token: 0x060002B6 RID: 694
		ResponseStatus ResponseStatus { get; set; }

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x060002B7 RID: 695
		// (set) Token: 0x060002B8 RID: 696
		string ErrorMessage { get; set; }

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x060002B9 RID: 697
		// (set) Token: 0x060002BA RID: 698
		Exception ErrorException { get; set; }
	}
}
