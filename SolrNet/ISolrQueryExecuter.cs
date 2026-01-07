using System;
using SolrNet.Commands.Parameters;
using SolrNet.Impl;

namespace SolrNet
{
	// Token: 0x02000103 RID: 259
	public interface ISolrQueryExecuter<T>
	{
		// Token: 0x0600055C RID: 1372
		SolrQueryResults<T> Execute(ISolrQuery q, QueryOptions options);

		// Token: 0x0600055D RID: 1373
		SolrQueryResults<T> ExecuteString(string query);

		// Token: 0x0600055E RID: 1374
		SolrMoreLikeThisHandlerResults<T> Execute(SolrMLTQuery query, MoreLikeThisHandlerQueryOptions options);
	}
}
