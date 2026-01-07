using System;

namespace SolrNet.Impl
{
	// Token: 0x020000C9 RID: 201
	public interface ISolrCache
	{
		// Token: 0x170000FE RID: 254
		SolrCacheEntity this[string url]
		{
			get;
		}

		// Token: 0x0600042A RID: 1066
		void Add(SolrCacheEntity e);
	}
}
