using System;
using System.Web;
using System.Web.Caching;

namespace SolrNet.Impl
{
	// Token: 0x020000E7 RID: 231
	public class HttpRuntimeCache : ISolrCache
	{
		// Token: 0x17000108 RID: 264
		// (get) Token: 0x06000499 RID: 1177 RVA: 0x000117E4 File Offset: 0x0000F9E4
		// (set) Token: 0x0600049A RID: 1178 RVA: 0x000117FB File Offset: 0x0000F9FB
		public int SlidingMinutes { get; set; }

		// Token: 0x0600049B RID: 1179 RVA: 0x00011804 File Offset: 0x0000FA04
		public HttpRuntimeCache()
		{
			this.SlidingMinutes = 10;
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x0001183C File Offset: 0x0000FA3C
		public string CacheKey(string url)
		{
			return "solr" + this.id + url;
		}

		// Token: 0x17000109 RID: 265
		public SolrCacheEntity this[string url]
		{
			get
			{
				return HttpRuntime.Cache[this.CacheKey(url)] as SolrCacheEntity;
			}
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x00011888 File Offset: 0x0000FA88
		public void Add(SolrCacheEntity e)
		{
			HttpRuntime.Cache.Insert(this.CacheKey(e.Url), e, null, Cache.NoAbsoluteExpiration, new TimeSpan(0, this.SlidingMinutes, 0));
		}

		// Token: 0x040001B1 RID: 433
		private readonly string id = Guid.NewGuid().ToString();
	}
}
