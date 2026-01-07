using System;
using System.Collections.Generic;
using SolrNet.Commands.Parameters;

namespace SolrNet
{
	// Token: 0x02000102 RID: 258
	public interface ISolrBasicOperations<T> : ISolrBasicReadOnlyOperations<T>
	{
		// Token: 0x06000553 RID: 1363
		ResponseHeader Commit(CommitOptions options);

		// Token: 0x06000554 RID: 1364
		ResponseHeader Optimize(CommitOptions options);

		// Token: 0x06000555 RID: 1365
		ResponseHeader Rollback();

		// Token: 0x06000556 RID: 1366
		ResponseHeader AddWithBoost(IEnumerable<KeyValuePair<T, double?>> docs, AddParameters parameters);

		// Token: 0x06000557 RID: 1367
		ExtractResponse Extract(ExtractParameters parameters);

		// Token: 0x06000558 RID: 1368
		ResponseHeader Delete(IEnumerable<string> ids, ISolrQuery q, DeleteParameters parameters);

		// Token: 0x06000559 RID: 1369
		string Send(ISolrCommand cmd);

		// Token: 0x0600055A RID: 1370
		ResponseHeader SendAndParseHeader(ISolrCommand cmd);

		// Token: 0x0600055B RID: 1371
		ExtractResponse SendAndParseExtract(ISolrCommand cmd);
	}
}
