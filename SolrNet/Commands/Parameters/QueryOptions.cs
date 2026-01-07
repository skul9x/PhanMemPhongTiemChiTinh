using System;
using System.Collections.Generic;

namespace SolrNet.Commands.Parameters
{
	// Token: 0x02000069 RID: 105
	public class QueryOptions : CommonQueryOptions
	{
		// Token: 0x060001F2 RID: 498 RVA: 0x00006340 File Offset: 0x00004540
		private static List<T> Add<T>(IEnumerable<T> l, IEnumerable<T> l2)
		{
			List<T> list = new List<T>(l);
			list.AddRange(l2);
			return list;
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x00006364 File Offset: 0x00004564
		public QueryOptions AddFields(params string[] fields)
		{
			base.Fields = QueryOptions.Add<string>(base.Fields, fields);
			return this;
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x0000638C File Offset: 0x0000458C
		public QueryOptions AddOrder(params SortOrder[] order)
		{
			this.OrderBy = QueryOptions.Add<SortOrder>(this.OrderBy, order);
			return this;
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x000063B4 File Offset: 0x000045B4
		public QueryOptions AddFilterQueries(params ISolrQuery[] queries)
		{
			base.FilterQueries = QueryOptions.Add<ISolrQuery>(base.FilterQueries, queries);
			return this;
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x000063DC File Offset: 0x000045DC
		public QueryOptions AddFacets(params ISolrFacetQuery[] queries)
		{
			base.Facet.Queries = QueryOptions.Add<ISolrFacetQuery>(base.Facet.Queries, queries);
			return this;
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x060001F7 RID: 503 RVA: 0x0000640C File Offset: 0x0000460C
		// (set) Token: 0x060001F8 RID: 504 RVA: 0x00006423 File Offset: 0x00004623
		public ICollection<SortOrder> OrderBy { get; set; }

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x060001F9 RID: 505 RVA: 0x0000642C File Offset: 0x0000462C
		// (set) Token: 0x060001FA RID: 506 RVA: 0x00006443 File Offset: 0x00004643
		public HighlightingParameters Highlight { get; set; }

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x060001FB RID: 507 RVA: 0x0000644C File Offset: 0x0000464C
		// (set) Token: 0x060001FC RID: 508 RVA: 0x00006463 File Offset: 0x00004663
		public SpellCheckingParameters SpellCheck { get; set; }

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x060001FD RID: 509 RVA: 0x0000646C File Offset: 0x0000466C
		// (set) Token: 0x060001FE RID: 510 RVA: 0x00006483 File Offset: 0x00004683
		public TermsParameters Terms { get; set; }

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x060001FF RID: 511 RVA: 0x0000648C File Offset: 0x0000468C
		// (set) Token: 0x06000200 RID: 512 RVA: 0x000064A3 File Offset: 0x000046A3
		public MoreLikeThisParameters MoreLikeThis { get; set; }

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000201 RID: 513 RVA: 0x000064AC File Offset: 0x000046AC
		// (set) Token: 0x06000202 RID: 514 RVA: 0x000064C3 File Offset: 0x000046C3
		public StatsParameters Stats { get; set; }

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000203 RID: 515 RVA: 0x000064CC File Offset: 0x000046CC
		// (set) Token: 0x06000204 RID: 516 RVA: 0x000064E3 File Offset: 0x000046E3
		public CollapseParameters Collapse { get; set; }

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000205 RID: 517 RVA: 0x000064EC File Offset: 0x000046EC
		// (set) Token: 0x06000206 RID: 518 RVA: 0x00006503 File Offset: 0x00004703
		public CollapseExpandParameters CollapseExpand { get; set; }

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000207 RID: 519 RVA: 0x0000650C File Offset: 0x0000470C
		// (set) Token: 0x06000208 RID: 520 RVA: 0x00006523 File Offset: 0x00004723
		public TermVectorParameters TermVector { get; set; }

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000209 RID: 521 RVA: 0x0000652C File Offset: 0x0000472C
		// (set) Token: 0x0600020A RID: 522 RVA: 0x00006543 File Offset: 0x00004743
		public GroupingParameters Grouping { get; set; }

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x0600020B RID: 523 RVA: 0x0000654C File Offset: 0x0000474C
		// (set) Token: 0x0600020C RID: 524 RVA: 0x00006563 File Offset: 0x00004763
		public ClusteringParameters Clustering { get; set; }

		// Token: 0x0600020D RID: 525 RVA: 0x0000656C File Offset: 0x0000476C
		public QueryOptions()
		{
			this.OrderBy = new List<SortOrder>();
		}
	}
}
