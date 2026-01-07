using System;

namespace SolrNet
{
	// Token: 0x02000093 RID: 147
	public abstract class SolrMLTQuery
	{
		// Token: 0x06000331 RID: 817 RVA: 0x00009F38 File Offset: 0x00008138
		internal SolrMLTQuery()
		{
		}

		// Token: 0x06000332 RID: 818 RVA: 0x00009F44 File Offset: 0x00008144
		public static SolrMoreLikeThisHandlerStreamUrlQuery FromStreamUrl(string url)
		{
			return new SolrMoreLikeThisHandlerStreamUrlQuery(url);
		}

		// Token: 0x06000333 RID: 819 RVA: 0x00009F5C File Offset: 0x0000815C
		public static SolrMoreLikeThisHandlerStreamBodyQuery FromStreamBody(string body)
		{
			return new SolrMoreLikeThisHandlerStreamBodyQuery(body);
		}

		// Token: 0x06000334 RID: 820 RVA: 0x00009F74 File Offset: 0x00008174
		public static SolrMoreLikeThisHandlerQuery FromQuery(ISolrQuery q)
		{
			return new SolrMoreLikeThisHandlerQuery(q);
		}

		// Token: 0x06000335 RID: 821
		public abstract T Switch<T>(Func<ISolrQuery, T> query, Func<string, T> streamBody, Func<Uri, T> streamUrl);
	}
}
