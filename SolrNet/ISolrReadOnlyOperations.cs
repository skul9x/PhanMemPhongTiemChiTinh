using System;
using System.Collections.Generic;
using SolrNet.Commands.Parameters;

namespace SolrNet
{
	// Token: 0x02000104 RID: 260
	public interface ISolrReadOnlyOperations<T> : ISolrBasicReadOnlyOperations<T>
	{
		// Token: 0x0600055F RID: 1375
		SolrQueryResults<T> Query(string q);

		// Token: 0x06000560 RID: 1376
		SolrQueryResults<T> Query(string q, ICollection<SortOrder> orders);

		// Token: 0x06000561 RID: 1377
		SolrQueryResults<T> Query(string q, QueryOptions options);

		// Token: 0x06000562 RID: 1378
		SolrQueryResults<T> Query(ISolrQuery q);

		// Token: 0x06000563 RID: 1379
		SolrQueryResults<T> Query(ISolrQuery query, ICollection<SortOrder> orders);

		// Token: 0x06000564 RID: 1380
		ICollection<KeyValuePair<string, int>> FacetFieldQuery(SolrFacetFieldQuery facets);
	}
}
