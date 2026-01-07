using System;
using System.Collections.Generic;

namespace SolrNet.Utils
{
	// Token: 0x0200014B RID: 331
	public static class KV
	{
		// Token: 0x06000783 RID: 1923 RVA: 0x000224C8 File Offset: 0x000206C8
		public static KeyValuePair<K, V> Create<K, V>(K key, V value)
		{
			return new KeyValuePair<K, V>(key, value);
		}
	}
}
