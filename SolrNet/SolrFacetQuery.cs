using System;

namespace SolrNet
{
	// Token: 0x0200012B RID: 299
	public class SolrFacetQuery : ISolrFacetQuery
	{
		// Token: 0x06000621 RID: 1569 RVA: 0x000164EC File Offset: 0x000146EC
		public SolrFacetQuery(ISolrQuery q)
		{
			this.query = q;
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x06000622 RID: 1570 RVA: 0x00016500 File Offset: 0x00014700
		public ISolrQuery Query
		{
			get
			{
				return this.query;
			}
		}

		// Token: 0x0400023A RID: 570
		private readonly ISolrQuery query;
	}
}
