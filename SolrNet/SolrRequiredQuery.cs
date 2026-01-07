using System;

namespace SolrNet
{
	// Token: 0x02000134 RID: 308
	public class SolrRequiredQuery : AbstractSolrQuery
	{
		// Token: 0x06000667 RID: 1639 RVA: 0x0001C744 File Offset: 0x0001A944
		public SolrRequiredQuery(ISolrQuery q)
		{
			this.query = q;
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x06000668 RID: 1640 RVA: 0x0001C758 File Offset: 0x0001A958
		public ISolrQuery Query
		{
			get
			{
				return this.query;
			}
		}

		// Token: 0x0400025D RID: 605
		private readonly ISolrQuery query;
	}
}
