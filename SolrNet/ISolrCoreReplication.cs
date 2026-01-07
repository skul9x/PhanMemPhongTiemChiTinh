using System;
using System.Collections.Generic;
using SolrNet.Impl;

namespace SolrNet
{
	// Token: 0x0200004E RID: 78
	public interface ISolrCoreReplication
	{
		// Token: 0x06000156 RID: 342
		ReplicationStatusResponse EnableReplication();

		// Token: 0x06000157 RID: 343
		ReplicationStatusResponse DisableReplication();

		// Token: 0x06000158 RID: 344
		ReplicationIndexVersionResponse IndexVersion();

		// Token: 0x06000159 RID: 345
		ReplicationDetailsResponse Details();

		// Token: 0x0600015A RID: 346
		ReplicationStatusResponse EnablePoll();

		// Token: 0x0600015B RID: 347
		ReplicationStatusResponse DisablePoll();

		// Token: 0x0600015C RID: 348
		ReplicationStatusResponse FetchIndex();

		// Token: 0x0600015D RID: 349
		ReplicationStatusResponse FetchIndex(IEnumerable<KeyValuePair<string, string>> parameters);

		// Token: 0x0600015E RID: 350
		ReplicationStatusResponse AbortFetch();
	}
}
