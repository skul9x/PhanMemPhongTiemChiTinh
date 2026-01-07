using System;

namespace SolrNet
{
	// Token: 0x02000099 RID: 153
	public class SolrMoreLikeThisHandlerStreamBodyQuery : SolrMLTQuery
	{
		// Token: 0x06000350 RID: 848 RVA: 0x0000B00E File Offset: 0x0000920E
		public SolrMoreLikeThisHandlerStreamBodyQuery(string body)
		{
			this.body = body;
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000351 RID: 849 RVA: 0x0000B020 File Offset: 0x00009220
		public string Body
		{
			get
			{
				return this.body;
			}
		}

		// Token: 0x06000352 RID: 850 RVA: 0x0000B038 File Offset: 0x00009238
		public override T Switch<T>(Func<ISolrQuery, T> query, Func<string, T> streamBody, Func<Uri, T> streamUrl)
		{
			return streamBody(this.body);
		}

		// Token: 0x0400015D RID: 349
		private readonly string body;
	}
}
