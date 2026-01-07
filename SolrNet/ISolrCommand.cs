using System;

namespace SolrNet
{
	// Token: 0x0200000D RID: 13
	public interface ISolrCommand
	{
		// Token: 0x06000032 RID: 50
		string Execute(ISolrConnection connection);
	}
}
