using System;

namespace SolrNet
{
	// Token: 0x02000132 RID: 306
	public class SolrNotQuery : AbstractSolrQuery
	{
		// Token: 0x06000662 RID: 1634 RVA: 0x0001C6CD File Offset: 0x0001A8CD
		public SolrNotQuery(ISolrQuery q)
		{
			this.query = q;
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x06000663 RID: 1635 RVA: 0x0001C6E0 File Offset: 0x0001A8E0
		public ISolrQuery Query
		{
			get
			{
				return this.query;
			}
		}

		// Token: 0x0400025A RID: 602
		private readonly ISolrQuery query;
	}
}
