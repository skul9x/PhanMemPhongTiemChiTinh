using System;
using System.Collections.Generic;
using SolrNet.Commands.Parameters;
using SolrNet.Impl;
using SolrNet.Schema;

namespace SolrNet
{
	// Token: 0x02000101 RID: 257
	public interface ISolrBasicReadOnlyOperations<T>
	{
		// Token: 0x0600054D RID: 1357
		SolrQueryResults<T> Query(ISolrQuery query, QueryOptions options);

		// Token: 0x0600054E RID: 1358
		SolrQueryResults<T> QueryString(string query);

		// Token: 0x0600054F RID: 1359
		SolrMoreLikeThisHandlerResults<T> MoreLikeThis(SolrMLTQuery query, MoreLikeThisHandlerQueryOptions options);

		// Token: 0x06000550 RID: 1360
		ResponseHeader Ping();

		// Token: 0x06000551 RID: 1361
		SolrSchema GetSchema(string schemaFileName);

		// Token: 0x06000552 RID: 1362
		SolrDIHStatus GetDIHStatus(KeyValuePair<string, string> options);
	}
}
