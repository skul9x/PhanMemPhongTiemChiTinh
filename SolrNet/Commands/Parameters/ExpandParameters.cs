using System;

namespace SolrNet.Commands.Parameters
{
	// Token: 0x0200000C RID: 12
	public class ExpandParameters
	{
		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600002D RID: 45 RVA: 0x000025C8 File Offset: 0x000007C8
		public SortOrder Sort
		{
			get
			{
				return this.sort;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600002E RID: 46 RVA: 0x000025E0 File Offset: 0x000007E0
		public int? Rows
		{
			get
			{
				return this.rows;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600002F RID: 47 RVA: 0x000025F8 File Offset: 0x000007F8
		public ISolrQuery Query
		{
			get
			{
				return this.query;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000030 RID: 48 RVA: 0x00002610 File Offset: 0x00000810
		public ISolrQuery FilterQuery
		{
			get
			{
				return this.filterQuery;
			}
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002628 File Offset: 0x00000828
		public ExpandParameters(SortOrder sort, int? rows, ISolrQuery query, ISolrQuery filterQuery)
		{
			this.sort = sort;
			this.rows = rows;
			this.query = query;
			this.filterQuery = filterQuery;
		}

		// Token: 0x0400000F RID: 15
		private readonly SortOrder sort;

		// Token: 0x04000010 RID: 16
		private readonly int? rows;

		// Token: 0x04000011 RID: 17
		private readonly ISolrQuery query;

		// Token: 0x04000012 RID: 18
		private readonly ISolrQuery filterQuery;
	}
}
