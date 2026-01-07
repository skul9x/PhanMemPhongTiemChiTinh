using System;
using System.Collections.Generic;
using System.Linq;

namespace SolrNet
{
	// Token: 0x02000130 RID: 304
	public class SolrMultipleCriteriaQuery : AbstractSolrQuery
	{
		// Token: 0x17000169 RID: 361
		// (get) Token: 0x0600065B RID: 1627 RVA: 0x0001C62C File Offset: 0x0001A82C
		public IEnumerable<ISolrQuery> Queries
		{
			get
			{
				return this.queries;
			}
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x0600065C RID: 1628 RVA: 0x0001C644 File Offset: 0x0001A844
		public string Oper
		{
			get
			{
				return this.oper;
			}
		}

		// Token: 0x0600065D RID: 1629 RVA: 0x0001C65C File Offset: 0x0001A85C
		public SolrMultipleCriteriaQuery(IEnumerable<ISolrQuery> queries) : this(queries, "")
		{
		}

		// Token: 0x0600065E RID: 1630 RVA: 0x0001C66D File Offset: 0x0001A86D
		public SolrMultipleCriteriaQuery(IEnumerable<ISolrQuery> queries, string oper)
		{
			this.queries = queries;
			this.oper = oper;
		}

		// Token: 0x0600065F RID: 1631 RVA: 0x0001C688 File Offset: 0x0001A888
		public static SolrMultipleCriteriaQuery Create(params ISolrQuery[] queries)
		{
			return SolrMultipleCriteriaQuery.Create<ISolrQuery>((IEnumerable<ISolrQuery>)queries);
		}

		// Token: 0x06000660 RID: 1632 RVA: 0x0001C6A8 File Offset: 0x0001A8A8
		public static SolrMultipleCriteriaQuery Create<T>(IEnumerable<T> queries) where T : ISolrQuery
		{
			return new SolrMultipleCriteriaQuery(queries.Cast<ISolrQuery>());
		}

		// Token: 0x04000256 RID: 598
		private readonly IEnumerable<ISolrQuery> queries;

		// Token: 0x04000257 RID: 599
		private readonly string oper;

		// Token: 0x02000131 RID: 305
		public class Operator
		{
			// Token: 0x04000258 RID: 600
			public const string OR = "OR";

			// Token: 0x04000259 RID: 601
			public const string AND = "AND";
		}
	}
}
