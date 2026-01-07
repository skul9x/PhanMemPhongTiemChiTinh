using System;

namespace SolrNet
{
	// Token: 0x02000062 RID: 98
	[Obsolete("Use result grouping instead")]
	public class CollapsedDocument
	{
		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060001C7 RID: 455 RVA: 0x00005AC8 File Offset: 0x00003CC8
		// (set) Token: 0x060001C8 RID: 456 RVA: 0x00005ADF File Offset: 0x00003CDF
		public string Id { get; set; }

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060001C9 RID: 457 RVA: 0x00005AE8 File Offset: 0x00003CE8
		// (set) Token: 0x060001CA RID: 458 RVA: 0x00005AFF File Offset: 0x00003CFF
		public string FieldValue { get; set; }

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x060001CB RID: 459 RVA: 0x00005B08 File Offset: 0x00003D08
		// (set) Token: 0x060001CC RID: 460 RVA: 0x00005B1F File Offset: 0x00003D1F
		public int CollapseCount { get; set; }
	}
}
