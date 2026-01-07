using System;

namespace SolrNet.Impl
{
	// Token: 0x02000073 RID: 115
	public class CoreResult
	{
		// Token: 0x170000BF RID: 191
		// (get) Token: 0x0600026F RID: 623 RVA: 0x00006CBC File Offset: 0x00004EBC
		// (set) Token: 0x06000270 RID: 624 RVA: 0x00006CD3 File Offset: 0x00004ED3
		public string Name { get; set; }

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000271 RID: 625 RVA: 0x00006CDC File Offset: 0x00004EDC
		// (set) Token: 0x06000272 RID: 626 RVA: 0x00006CF3 File Offset: 0x00004EF3
		public bool IsDefaultCore { get; set; }

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000273 RID: 627 RVA: 0x00006CFC File Offset: 0x00004EFC
		// (set) Token: 0x06000274 RID: 628 RVA: 0x00006D13 File Offset: 0x00004F13
		public string InstanceDir { get; set; }

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000275 RID: 629 RVA: 0x00006D1C File Offset: 0x00004F1C
		// (set) Token: 0x06000276 RID: 630 RVA: 0x00006D33 File Offset: 0x00004F33
		public string DataDir { get; set; }

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x06000277 RID: 631 RVA: 0x00006D3C File Offset: 0x00004F3C
		// (set) Token: 0x06000278 RID: 632 RVA: 0x00006D53 File Offset: 0x00004F53
		public DateTime StartTime { get; set; }

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000279 RID: 633 RVA: 0x00006D5C File Offset: 0x00004F5C
		// (set) Token: 0x0600027A RID: 634 RVA: 0x00006D73 File Offset: 0x00004F73
		public long Uptime { get; set; }

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x0600027B RID: 635 RVA: 0x00006D7C File Offset: 0x00004F7C
		// (set) Token: 0x0600027C RID: 636 RVA: 0x00006D93 File Offset: 0x00004F93
		public CoreIndexResult Index { get; set; }

		// Token: 0x0600027D RID: 637 RVA: 0x00006D9C File Offset: 0x00004F9C
		public CoreResult()
		{
		}

		// Token: 0x0600027E RID: 638 RVA: 0x00006DA7 File Offset: 0x00004FA7
		public CoreResult(string coreName)
		{
			this.Name = coreName;
		}
	}
}
