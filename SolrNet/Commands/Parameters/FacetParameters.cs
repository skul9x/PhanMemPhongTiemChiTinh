using System;
using System.Collections.Generic;

namespace SolrNet.Commands.Parameters
{
	// Token: 0x02000068 RID: 104
	public class FacetParameters
	{
		// Token: 0x17000083 RID: 131
		// (get) Token: 0x060001DF RID: 479 RVA: 0x00006208 File Offset: 0x00004408
		// (set) Token: 0x060001E0 RID: 480 RVA: 0x0000621F File Offset: 0x0000441F
		public ICollection<ISolrFacetQuery> Queries { get; set; }

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060001E1 RID: 481 RVA: 0x00006228 File Offset: 0x00004428
		// (set) Token: 0x060001E2 RID: 482 RVA: 0x0000623F File Offset: 0x0000443F
		public string Prefix { get; set; }

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060001E3 RID: 483 RVA: 0x00006248 File Offset: 0x00004448
		// (set) Token: 0x060001E4 RID: 484 RVA: 0x0000625F File Offset: 0x0000445F
		public bool? Sort { get; set; }

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060001E5 RID: 485 RVA: 0x00006268 File Offset: 0x00004468
		// (set) Token: 0x060001E6 RID: 486 RVA: 0x0000627F File Offset: 0x0000447F
		public int? Limit { get; set; }

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060001E7 RID: 487 RVA: 0x00006288 File Offset: 0x00004488
		// (set) Token: 0x060001E8 RID: 488 RVA: 0x0000629F File Offset: 0x0000449F
		public int? Offset { get; set; }

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060001E9 RID: 489 RVA: 0x000062A8 File Offset: 0x000044A8
		// (set) Token: 0x060001EA RID: 490 RVA: 0x000062BF File Offset: 0x000044BF
		public int? MinCount { get; set; }

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x060001EB RID: 491 RVA: 0x000062C8 File Offset: 0x000044C8
		// (set) Token: 0x060001EC RID: 492 RVA: 0x000062DF File Offset: 0x000044DF
		public bool? Missing { get; set; }

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x060001ED RID: 493 RVA: 0x000062E8 File Offset: 0x000044E8
		// (set) Token: 0x060001EE RID: 494 RVA: 0x000062FF File Offset: 0x000044FF
		public int? EnumCacheMinDf { get; set; }

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x060001EF RID: 495 RVA: 0x00006308 File Offset: 0x00004508
		// (set) Token: 0x060001F0 RID: 496 RVA: 0x0000631F File Offset: 0x0000451F
		public int? Threads { get; set; }

		// Token: 0x060001F1 RID: 497 RVA: 0x00006328 File Offset: 0x00004528
		public FacetParameters()
		{
			this.Queries = new List<ISolrFacetQuery>();
		}
	}
}
