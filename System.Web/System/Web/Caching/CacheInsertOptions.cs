using System;

namespace System.Web.Caching
{
	// Token: 0x02000874 RID: 2164
	public class CacheInsertOptions
	{
		// Token: 0x17001C8C RID: 7308
		// (get) Token: 0x060065ED RID: 26093 RVA: 0x001673A2 File Offset: 0x001655A2
		// (set) Token: 0x060065EE RID: 26094 RVA: 0x001673AA File Offset: 0x001655AA
		public CacheDependency Dependencies { get; set; }

		// Token: 0x17001C8D RID: 7309
		// (get) Token: 0x060065EF RID: 26095 RVA: 0x001673B3 File Offset: 0x001655B3
		// (set) Token: 0x060065F0 RID: 26096 RVA: 0x001673BB File Offset: 0x001655BB
		public DateTime AbsoluteExpiration { get; set; } = Cache.NoAbsoluteExpiration;

		// Token: 0x17001C8E RID: 7310
		// (get) Token: 0x060065F1 RID: 26097 RVA: 0x001673C4 File Offset: 0x001655C4
		// (set) Token: 0x060065F2 RID: 26098 RVA: 0x001673CC File Offset: 0x001655CC
		public TimeSpan SlidingExpiration { get; set; } = Cache.NoSlidingExpiration;

		// Token: 0x17001C8F RID: 7311
		// (get) Token: 0x060065F3 RID: 26099 RVA: 0x001673D5 File Offset: 0x001655D5
		// (set) Token: 0x060065F4 RID: 26100 RVA: 0x001673DD File Offset: 0x001655DD
		public CacheItemPriority Priority { get; set; } = CacheItemPriority.Normal;

		// Token: 0x17001C90 RID: 7312
		// (get) Token: 0x060065F5 RID: 26101 RVA: 0x001673E6 File Offset: 0x001655E6
		// (set) Token: 0x060065F6 RID: 26102 RVA: 0x001673EE File Offset: 0x001655EE
		public CacheItemRemovedCallback OnRemovedCallback { get; set; }
	}
}
