using System;
using SolrNet.Impl;

namespace SolrNet
{
	// Token: 0x02000135 RID: 309
	public class SolrQuery : AbstractSolrQuery, ISelfSerializingQuery, ISolrQuery
	{
		// Token: 0x06000669 RID: 1641 RVA: 0x0001C770 File Offset: 0x0001A970
		public SolrQuery(string query)
		{
			this.query = query;
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x0600066A RID: 1642 RVA: 0x0001C784 File Offset: 0x0001A984
		public string Query
		{
			get
			{
				return this.query;
			}
		}

		// Token: 0x0400025E RID: 606
		private readonly string query;

		// Token: 0x0400025F RID: 607
		public static readonly AbstractSolrQuery All = new SolrQuery("*:*");
	}
}
