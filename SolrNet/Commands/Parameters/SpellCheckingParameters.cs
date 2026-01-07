using System;

namespace SolrNet.Commands.Parameters
{
	// Token: 0x0200006A RID: 106
	public class SpellCheckingParameters
	{
		// Token: 0x17000097 RID: 151
		// (get) Token: 0x0600020E RID: 526 RVA: 0x00006584 File Offset: 0x00004784
		// (set) Token: 0x0600020F RID: 527 RVA: 0x0000659B File Offset: 0x0000479B
		public string Query { get; set; }

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000210 RID: 528 RVA: 0x000065A4 File Offset: 0x000047A4
		// (set) Token: 0x06000211 RID: 529 RVA: 0x000065BB File Offset: 0x000047BB
		public bool? Build { get; set; }

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000212 RID: 530 RVA: 0x000065C4 File Offset: 0x000047C4
		// (set) Token: 0x06000213 RID: 531 RVA: 0x000065DB File Offset: 0x000047DB
		public bool? Reload { get; set; }

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000214 RID: 532 RVA: 0x000065E4 File Offset: 0x000047E4
		// (set) Token: 0x06000215 RID: 533 RVA: 0x000065FB File Offset: 0x000047FB
		public int? Count { get; set; }

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000216 RID: 534 RVA: 0x00006604 File Offset: 0x00004804
		// (set) Token: 0x06000217 RID: 535 RVA: 0x0000661B File Offset: 0x0000481B
		public bool? OnlyMorePopular { get; set; }

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x06000218 RID: 536 RVA: 0x00006624 File Offset: 0x00004824
		// (set) Token: 0x06000219 RID: 537 RVA: 0x0000663B File Offset: 0x0000483B
		public bool? Collate { get; set; }

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x0600021A RID: 538 RVA: 0x00006644 File Offset: 0x00004844
		// (set) Token: 0x0600021B RID: 539 RVA: 0x0000665B File Offset: 0x0000485B
		public string Dictionary { get; set; }
	}
}
