using System;

namespace SolrNet
{
	// Token: 0x0200012A RID: 298
	public class SolrFacetFieldQuery : ISolrFacetQuery
	{
		// Token: 0x06000611 RID: 1553 RVA: 0x000163E0 File Offset: 0x000145E0
		public SolrFacetFieldQuery(string field)
		{
			this.field = field;
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x06000612 RID: 1554 RVA: 0x000163F4 File Offset: 0x000145F4
		public string Field
		{
			get
			{
				return this.field;
			}
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x06000613 RID: 1555 RVA: 0x0001640C File Offset: 0x0001460C
		// (set) Token: 0x06000614 RID: 1556 RVA: 0x00016423 File Offset: 0x00014623
		public string Prefix { get; set; }

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x06000615 RID: 1557 RVA: 0x0001642C File Offset: 0x0001462C
		// (set) Token: 0x06000616 RID: 1558 RVA: 0x00016443 File Offset: 0x00014643
		public bool? Sort { get; set; }

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x06000617 RID: 1559 RVA: 0x0001644C File Offset: 0x0001464C
		// (set) Token: 0x06000618 RID: 1560 RVA: 0x00016463 File Offset: 0x00014663
		public int? Limit { get; set; }

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x06000619 RID: 1561 RVA: 0x0001646C File Offset: 0x0001466C
		// (set) Token: 0x0600061A RID: 1562 RVA: 0x00016483 File Offset: 0x00014683
		public int? Offset { get; set; }

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x0600061B RID: 1563 RVA: 0x0001648C File Offset: 0x0001468C
		// (set) Token: 0x0600061C RID: 1564 RVA: 0x000164A3 File Offset: 0x000146A3
		public int? MinCount { get; set; }

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x0600061D RID: 1565 RVA: 0x000164AC File Offset: 0x000146AC
		// (set) Token: 0x0600061E RID: 1566 RVA: 0x000164C3 File Offset: 0x000146C3
		public bool? Missing { get; set; }

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x0600061F RID: 1567 RVA: 0x000164CC File Offset: 0x000146CC
		// (set) Token: 0x06000620 RID: 1568 RVA: 0x000164E3 File Offset: 0x000146E3
		public int? EnumCacheMinDf { get; set; }

		// Token: 0x04000232 RID: 562
		private readonly string field;
	}
}
