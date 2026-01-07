using System;

namespace SolrNet
{
	// Token: 0x02000098 RID: 152
	public class SolrMoreLikeThisHandlerQuery : SolrMLTQuery
	{
		// Token: 0x0600034D RID: 845 RVA: 0x0000AFC4 File Offset: 0x000091C4
		public SolrMoreLikeThisHandlerQuery(ISolrQuery query)
		{
			this.query = query;
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x0600034E RID: 846 RVA: 0x0000AFD8 File Offset: 0x000091D8
		public ISolrQuery Query
		{
			get
			{
				return this.query;
			}
		}

		// Token: 0x0600034F RID: 847 RVA: 0x0000AFF0 File Offset: 0x000091F0
		public override T Switch<T>(Func<ISolrQuery, T> q, Func<string, T> streamBody, Func<Uri, T> streamUrl)
		{
			return q(this.query);
		}

		// Token: 0x0400015C RID: 348
		private readonly ISolrQuery query;
	}
}
