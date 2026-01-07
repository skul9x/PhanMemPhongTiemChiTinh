using System;
using System.Collections.Generic;
using System.Net;
using RestSharp.Extensions;

namespace RestSharp
{
	// Token: 0x0200003B RID: 59
	public class HttpResponse : IHttpResponse
	{
		// Token: 0x060002BB RID: 699 RVA: 0x0000A51E File Offset: 0x0000871E
		public HttpResponse()
		{
			this.ResponseStatus = ResponseStatus.None;
			this.Headers = new List<HttpHeader>();
			this.Cookies = new List<HttpCookie>();
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x060002BC RID: 700 RVA: 0x0000A543 File Offset: 0x00008743
		// (set) Token: 0x060002BD RID: 701 RVA: 0x0000A54B File Offset: 0x0000874B
		public string ContentType { get; set; }

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x060002BE RID: 702 RVA: 0x0000A554 File Offset: 0x00008754
		// (set) Token: 0x060002BF RID: 703 RVA: 0x0000A55C File Offset: 0x0000875C
		public long ContentLength { get; set; }

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x060002C0 RID: 704 RVA: 0x0000A565 File Offset: 0x00008765
		// (set) Token: 0x060002C1 RID: 705 RVA: 0x0000A56D File Offset: 0x0000876D
		public string ContentEncoding { get; set; }

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x060002C2 RID: 706 RVA: 0x0000A578 File Offset: 0x00008778
		public string Content
		{
			get
			{
				string result;
				if ((result = this.content) == null)
				{
					result = (this.content = this.RawBytes.AsString());
				}
				return result;
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x060002C3 RID: 707 RVA: 0x0000A5A3 File Offset: 0x000087A3
		// (set) Token: 0x060002C4 RID: 708 RVA: 0x0000A5AB File Offset: 0x000087AB
		public HttpStatusCode StatusCode { get; set; }

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x060002C5 RID: 709 RVA: 0x0000A5B4 File Offset: 0x000087B4
		// (set) Token: 0x060002C6 RID: 710 RVA: 0x0000A5BC File Offset: 0x000087BC
		public string StatusDescription { get; set; }

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x060002C7 RID: 711 RVA: 0x0000A5C5 File Offset: 0x000087C5
		// (set) Token: 0x060002C8 RID: 712 RVA: 0x0000A5CD File Offset: 0x000087CD
		public byte[] RawBytes { get; set; }

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x060002C9 RID: 713 RVA: 0x0000A5D6 File Offset: 0x000087D6
		// (set) Token: 0x060002CA RID: 714 RVA: 0x0000A5DE File Offset: 0x000087DE
		public Uri ResponseUri { get; set; }

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x060002CB RID: 715 RVA: 0x0000A5E7 File Offset: 0x000087E7
		// (set) Token: 0x060002CC RID: 716 RVA: 0x0000A5EF File Offset: 0x000087EF
		public string Server { get; set; }

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x060002CD RID: 717 RVA: 0x0000A5F8 File Offset: 0x000087F8
		// (set) Token: 0x060002CE RID: 718 RVA: 0x0000A600 File Offset: 0x00008800
		public IList<HttpHeader> Headers { get; private set; }

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x060002CF RID: 719 RVA: 0x0000A609 File Offset: 0x00008809
		// (set) Token: 0x060002D0 RID: 720 RVA: 0x0000A611 File Offset: 0x00008811
		public IList<HttpCookie> Cookies { get; private set; }

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x060002D1 RID: 721 RVA: 0x0000A61A File Offset: 0x0000881A
		// (set) Token: 0x060002D2 RID: 722 RVA: 0x0000A622 File Offset: 0x00008822
		public ResponseStatus ResponseStatus { get; set; }

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x060002D3 RID: 723 RVA: 0x0000A62B File Offset: 0x0000882B
		// (set) Token: 0x060002D4 RID: 724 RVA: 0x0000A633 File Offset: 0x00008833
		public string ErrorMessage { get; set; }

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x060002D5 RID: 725 RVA: 0x0000A63C File Offset: 0x0000883C
		// (set) Token: 0x060002D6 RID: 726 RVA: 0x0000A644 File Offset: 0x00008844
		public Exception ErrorException { get; set; }

		// Token: 0x040000F2 RID: 242
		private string content;
	}
}
