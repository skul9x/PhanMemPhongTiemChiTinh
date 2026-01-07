using System;

namespace SolrNet.Impl
{
	// Token: 0x02000077 RID: 119
	public interface ISolrMoreLikeThisHandlerQueryResultsParser<T>
	{
		// Token: 0x06000295 RID: 661
		SolrMoreLikeThisHandlerResults<T> Parse(string r);
	}
}
