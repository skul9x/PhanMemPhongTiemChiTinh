using System;
using System.Collections.Generic;
using SolrNet.Utils;

namespace SolrNet.Impl
{
	// Token: 0x02000071 RID: 113
	public abstract class AbstractSolrQueryResults<T> : List<T>
	{
		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000245 RID: 581 RVA: 0x00006A00 File Offset: 0x00004C00
		// (set) Token: 0x06000246 RID: 582 RVA: 0x00006A17 File Offset: 0x00004C17
		public StartOrCursor.Cursor NextCursorMark { get; set; }

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000247 RID: 583 RVA: 0x00006A20 File Offset: 0x00004C20
		// (set) Token: 0x06000248 RID: 584 RVA: 0x00006A37 File Offset: 0x00004C37
		public int NumFound { get; set; }

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000249 RID: 585 RVA: 0x00006A40 File Offset: 0x00004C40
		// (set) Token: 0x0600024A RID: 586 RVA: 0x00006A57 File Offset: 0x00004C57
		public double? MaxScore { get; set; }

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x0600024B RID: 587 RVA: 0x00006A60 File Offset: 0x00004C60
		// (set) Token: 0x0600024C RID: 588 RVA: 0x00006A77 File Offset: 0x00004C77
		public ResponseHeader Header { get; set; }

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x0600024D RID: 589 RVA: 0x00006A80 File Offset: 0x00004C80
		// (set) Token: 0x0600024E RID: 590 RVA: 0x00006A97 File Offset: 0x00004C97
		public IDictionary<string, int> FacetQueries { get; set; }

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x0600024F RID: 591 RVA: 0x00006AA0 File Offset: 0x00004CA0
		// (set) Token: 0x06000250 RID: 592 RVA: 0x00006AB7 File Offset: 0x00004CB7
		public IDictionary<string, ICollection<KeyValuePair<string, int>>> FacetFields { get; set; }

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000251 RID: 593 RVA: 0x00006AC0 File Offset: 0x00004CC0
		// (set) Token: 0x06000252 RID: 594 RVA: 0x00006AD7 File Offset: 0x00004CD7
		public IDictionary<string, DateFacetingResult> FacetDates { get; set; }

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000253 RID: 595 RVA: 0x00006AE0 File Offset: 0x00004CE0
		// (set) Token: 0x06000254 RID: 596 RVA: 0x00006AF7 File Offset: 0x00004CF7
		public IDictionary<string, IList<Pivot>> FacetPivots { get; set; }

		// Token: 0x06000255 RID: 597 RVA: 0x00006B00 File Offset: 0x00004D00
		protected AbstractSolrQueryResults()
		{
			this.FacetQueries = new Dictionary<string, int>();
			this.FacetFields = new Dictionary<string, ICollection<KeyValuePair<string, int>>>();
			this.FacetDates = new Dictionary<string, DateFacetingResult>();
			this.FacetPivots = new Dictionary<string, IList<Pivot>>();
		}

		// Token: 0x06000256 RID: 598
		public abstract R Switch<R>(Func<SolrQueryResults<T>, R> query, Func<SolrMoreLikeThisHandlerResults<T>, R> moreLikeThis);

		// Token: 0x06000257 RID: 599 RVA: 0x00006B3B File Offset: 0x00004D3B
		public void Switch(Action<SolrQueryResults<T>> query, Action<SolrMoreLikeThisHandlerResults<T>> moreLikeThis)
		{
			this.Switch<Unit>(query.ToFunc<SolrQueryResults<T>>(), moreLikeThis.ToFunc<SolrMoreLikeThisHandlerResults<T>>());
		}
	}
}
