using System;
using System.Threading.Tasks;

namespace System.Web.Caching
{
	// Token: 0x02000889 RID: 2185
	public abstract class OutputCacheProviderAsync : OutputCacheProvider
	{
		// Token: 0x060066CE RID: 26318
		public abstract Task<object> GetAsync(string key);

		// Token: 0x060066CF RID: 26319
		public abstract Task<object> AddAsync(string key, object entry, DateTime utcExpiry);

		// Token: 0x060066D0 RID: 26320
		public abstract Task SetAsync(string key, object entry, DateTime utcExpiry);

		// Token: 0x060066D1 RID: 26321
		public abstract Task RemoveAsync(string key);
	}
}
