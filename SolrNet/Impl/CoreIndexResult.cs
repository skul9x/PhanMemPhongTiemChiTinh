using System;

namespace SolrNet.Impl
{
	// Token: 0x02000072 RID: 114
	public class CoreIndexResult
	{
		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000258 RID: 600 RVA: 0x00006B54 File Offset: 0x00004D54
		// (set) Token: 0x06000259 RID: 601 RVA: 0x00006B6B File Offset: 0x00004D6B
		public long SearchableDocumentCount { get; set; }

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x0600025A RID: 602 RVA: 0x00006B74 File Offset: 0x00004D74
		// (set) Token: 0x0600025B RID: 603 RVA: 0x00006B8B File Offset: 0x00004D8B
		public long TotalDocumentCount { get; set; }

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x0600025C RID: 604 RVA: 0x00006B94 File Offset: 0x00004D94
		// (set) Token: 0x0600025D RID: 605 RVA: 0x00006BAB File Offset: 0x00004DAB
		public long Version { get; set; }

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x0600025E RID: 606 RVA: 0x00006BB4 File Offset: 0x00004DB4
		// (set) Token: 0x0600025F RID: 607 RVA: 0x00006BCB File Offset: 0x00004DCB
		public int SegmentCount { get; set; }

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x06000260 RID: 608 RVA: 0x00006BD4 File Offset: 0x00004DD4
		// (set) Token: 0x06000261 RID: 609 RVA: 0x00006BEB File Offset: 0x00004DEB
		public bool IsCurrent { get; set; }

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000262 RID: 610 RVA: 0x00006BF4 File Offset: 0x00004DF4
		// (set) Token: 0x06000263 RID: 611 RVA: 0x00006C0B File Offset: 0x00004E0B
		public bool IsOptimized { get; set; }

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000264 RID: 612 RVA: 0x00006C14 File Offset: 0x00004E14
		// (set) Token: 0x06000265 RID: 613 RVA: 0x00006C2B File Offset: 0x00004E2B
		public bool HasDeletions { get; set; }

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06000266 RID: 614 RVA: 0x00006C34 File Offset: 0x00004E34
		// (set) Token: 0x06000267 RID: 615 RVA: 0x00006C4B File Offset: 0x00004E4B
		public string Directory { get; set; }

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x06000268 RID: 616 RVA: 0x00006C54 File Offset: 0x00004E54
		// (set) Token: 0x06000269 RID: 617 RVA: 0x00006C6B File Offset: 0x00004E6B
		public DateTime LastModified { get; set; }

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x0600026A RID: 618 RVA: 0x00006C74 File Offset: 0x00004E74
		// (set) Token: 0x0600026B RID: 619 RVA: 0x00006C8B File Offset: 0x00004E8B
		public string Size { get; set; }

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x0600026C RID: 620 RVA: 0x00006C94 File Offset: 0x00004E94
		// (set) Token: 0x0600026D RID: 621 RVA: 0x00006CAB File Offset: 0x00004EAB
		public long SizeInBytes { get; set; }
	}
}
