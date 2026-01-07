using System;
using System.Collections.Generic;
using SolrNet.Impl;

namespace SolrNet
{
	// Token: 0x0200013A RID: 314
	public class SolrQueryResults<T> : AbstractSolrQueryResults<T>
	{
		// Token: 0x1700017F RID: 383
		// (get) Token: 0x06000683 RID: 1667 RVA: 0x0001C9F8 File Offset: 0x0001ABF8
		// (set) Token: 0x06000684 RID: 1668 RVA: 0x0001CA0F File Offset: 0x0001AC0F
		public IDictionary<string, HighlightedSnippets> Highlights { get; set; }

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x06000685 RID: 1669 RVA: 0x0001CA18 File Offset: 0x0001AC18
		// (set) Token: 0x06000686 RID: 1670 RVA: 0x0001CA2F File Offset: 0x0001AC2F
		public SpellCheckResults SpellChecking { get; set; }

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x06000687 RID: 1671 RVA: 0x0001CA38 File Offset: 0x0001AC38
		// (set) Token: 0x06000688 RID: 1672 RVA: 0x0001CA4F File Offset: 0x0001AC4F
		public IDictionary<string, IList<T>> SimilarResults { get; set; }

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x06000689 RID: 1673 RVA: 0x0001CA58 File Offset: 0x0001AC58
		// (set) Token: 0x0600068A RID: 1674 RVA: 0x0001CA6F File Offset: 0x0001AC6F
		public IDictionary<string, StatsResult> Stats { get; set; }

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x0600068B RID: 1675 RVA: 0x0001CA78 File Offset: 0x0001AC78
		// (set) Token: 0x0600068C RID: 1676 RVA: 0x0001CA8F File Offset: 0x0001AC8F
		[Obsolete("Use result grouping instead")]
		public CollapseResults Collapsing { get; set; }

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x0600068E RID: 1678 RVA: 0x0001CAA4 File Offset: 0x0001ACA4
		// (set) Token: 0x0600068D RID: 1677 RVA: 0x0001CA98 File Offset: 0x0001AC98
		public CollapseExpandResults<T> CollapseExpand { get; set; }

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x0600068F RID: 1679 RVA: 0x0001CABC File Offset: 0x0001ACBC
		// (set) Token: 0x06000690 RID: 1680 RVA: 0x0001CAD3 File Offset: 0x0001ACD3
		public ClusterResults Clusters { get; set; }

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x06000691 RID: 1681 RVA: 0x0001CADC File Offset: 0x0001ACDC
		// (set) Token: 0x06000692 RID: 1682 RVA: 0x0001CAF3 File Offset: 0x0001ACF3
		public TermsResults Terms { get; set; }

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x06000693 RID: 1683 RVA: 0x0001CAFC File Offset: 0x0001ACFC
		// (set) Token: 0x06000694 RID: 1684 RVA: 0x0001CB13 File Offset: 0x0001AD13
		public ICollection<TermVectorDocumentResult> TermVectorResults { get; set; }

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x06000696 RID: 1686 RVA: 0x0001CB28 File Offset: 0x0001AD28
		// (set) Token: 0x06000695 RID: 1685 RVA: 0x0001CB1C File Offset: 0x0001AD1C
		public IDictionary<string, GroupedResults<T>> Grouping { get; set; }

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x06000698 RID: 1688 RVA: 0x0001CB48 File Offset: 0x0001AD48
		// (set) Token: 0x06000697 RID: 1687 RVA: 0x0001CB3F File Offset: 0x0001AD3F
		public DebugResults Debug { get; set; }

		// Token: 0x06000699 RID: 1689 RVA: 0x0001CB60 File Offset: 0x0001AD60
		public SolrQueryResults()
		{
			this.SpellChecking = new SpellCheckResults();
			this.SimilarResults = new Dictionary<string, IList<T>>();
			this.Stats = new Dictionary<string, StatsResult>();
			this.Collapsing = new CollapseResults();
			this.Grouping = new Dictionary<string, GroupedResults<T>>();
			this.Terms = new TermsResults();
		}

		// Token: 0x0600069A RID: 1690 RVA: 0x0001CBC0 File Offset: 0x0001ADC0
		public override R Switch<R>(Func<SolrQueryResults<T>, R> query, Func<SolrMoreLikeThisHandlerResults<T>, R> moreLikeThis)
		{
			return query(this);
		}
	}
}
