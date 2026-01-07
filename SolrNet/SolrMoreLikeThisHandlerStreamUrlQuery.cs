using System;
using SolrNet.Utils;

namespace SolrNet
{
	// Token: 0x0200009A RID: 154
	public class SolrMoreLikeThisHandlerStreamUrlQuery : SolrMLTQuery
	{
		// Token: 0x06000353 RID: 851 RVA: 0x0000B056 File Offset: 0x00009256
		public SolrMoreLikeThisHandlerStreamUrlQuery(string url)
		{
			this.url = new Uri(UriValidator.ValidateHTTP(url));
		}

		// Token: 0x06000354 RID: 852 RVA: 0x0000B072 File Offset: 0x00009272
		public SolrMoreLikeThisHandlerStreamUrlQuery(Uri url)
		{
			this.url = url;
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000355 RID: 853 RVA: 0x0000B084 File Offset: 0x00009284
		public Uri Url
		{
			get
			{
				return this.url;
			}
		}

		// Token: 0x06000356 RID: 854 RVA: 0x0000B09C File Offset: 0x0000929C
		public override T Switch<T>(Func<ISolrQuery, T> query, Func<string, T> streamBody, Func<Uri, T> streamUrl)
		{
			return streamUrl(this.url);
		}

		// Token: 0x0400015E RID: 350
		private readonly Uri url;
	}
}
