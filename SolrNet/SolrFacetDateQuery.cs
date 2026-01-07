using System;
using System.Collections.Generic;

namespace SolrNet
{
	// Token: 0x02000129 RID: 297
	public class SolrFacetDateQuery : ISolrFacetQuery
	{
		// Token: 0x06000606 RID: 1542 RVA: 0x000162DE File Offset: 0x000144DE
		public SolrFacetDateQuery(string field, DateTime start, DateTime end, string gap)
		{
			this.field = field;
			this.start = start;
			this.end = end;
			this.gap = gap;
			this.Other = new List<FacetDateOther>();
			this.Include = new List<FacetDateInclude>();
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x06000607 RID: 1543 RVA: 0x00016320 File Offset: 0x00014520
		// (set) Token: 0x06000608 RID: 1544 RVA: 0x00016337 File Offset: 0x00014537
		public bool? HardEnd { get; set; }

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x06000609 RID: 1545 RVA: 0x00016340 File Offset: 0x00014540
		// (set) Token: 0x0600060A RID: 1546 RVA: 0x00016357 File Offset: 0x00014557
		public ICollection<FacetDateOther> Other { get; set; }

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x0600060B RID: 1547 RVA: 0x00016360 File Offset: 0x00014560
		// (set) Token: 0x0600060C RID: 1548 RVA: 0x00016377 File Offset: 0x00014577
		public ICollection<FacetDateInclude> Include { get; set; }

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x0600060D RID: 1549 RVA: 0x00016380 File Offset: 0x00014580
		public string Field
		{
			get
			{
				return this.field;
			}
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x0600060E RID: 1550 RVA: 0x00016398 File Offset: 0x00014598
		public DateTime Start
		{
			get
			{
				return this.start;
			}
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x0600060F RID: 1551 RVA: 0x000163B0 File Offset: 0x000145B0
		public DateTime End
		{
			get
			{
				return this.end;
			}
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x06000610 RID: 1552 RVA: 0x000163C8 File Offset: 0x000145C8
		public string Gap
		{
			get
			{
				return this.gap;
			}
		}

		// Token: 0x0400022B RID: 555
		private readonly string field;

		// Token: 0x0400022C RID: 556
		private readonly DateTime start;

		// Token: 0x0400022D RID: 557
		private readonly DateTime end;

		// Token: 0x0400022E RID: 558
		private readonly string gap;
	}
}
