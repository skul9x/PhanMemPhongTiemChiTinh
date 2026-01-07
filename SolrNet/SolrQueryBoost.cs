using System;

namespace SolrNet
{
	// Token: 0x02000136 RID: 310
	public class SolrQueryBoost : AbstractSolrQuery
	{
		// Token: 0x0600066C RID: 1644 RVA: 0x0001C7AD File Offset: 0x0001A9AD
		public SolrQueryBoost(ISolrQuery query, double factor)
		{
			this.query = query;
			this.factor = factor;
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x0600066D RID: 1645 RVA: 0x0001C7C8 File Offset: 0x0001A9C8
		public double Factor
		{
			get
			{
				return this.factor;
			}
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x0600066E RID: 1646 RVA: 0x0001C7E0 File Offset: 0x0001A9E0
		public ISolrQuery Query
		{
			get
			{
				return this.query;
			}
		}

		// Token: 0x04000260 RID: 608
		private readonly ISolrQuery query;

		// Token: 0x04000261 RID: 609
		private readonly double factor;
	}
}
