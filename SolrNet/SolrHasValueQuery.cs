using System;

namespace SolrNet
{
	// Token: 0x0200012F RID: 303
	public class SolrHasValueQuery : AbstractSolrQuery
	{
		// Token: 0x06000659 RID: 1625 RVA: 0x0001C600 File Offset: 0x0001A800
		public SolrHasValueQuery(string field)
		{
			this.field = field;
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x0600065A RID: 1626 RVA: 0x0001C614 File Offset: 0x0001A814
		public string Field
		{
			get
			{
				return this.field;
			}
		}

		// Token: 0x04000255 RID: 597
		private readonly string field;
	}
}
