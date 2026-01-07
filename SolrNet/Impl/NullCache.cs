using System;

namespace SolrNet.Impl
{
	// Token: 0x020000CE RID: 206
	public class NullCache : ISolrCache
	{
		// Token: 0x17000105 RID: 261
		public SolrCacheEntity this[string url]
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x0000F527 File Offset: 0x0000D727
		public void Add(SolrCacheEntity e)
		{
		}
	}
}
