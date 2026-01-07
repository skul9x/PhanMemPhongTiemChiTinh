using System;
using System.Collections.Generic;

namespace SolrNet
{
	// Token: 0x02000097 RID: 151
	public class SolrFacetPivotQuery : ISolrFacetQuery
	{
		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x06000348 RID: 840 RVA: 0x0000AF7C File Offset: 0x0000917C
		// (set) Token: 0x06000349 RID: 841 RVA: 0x0000AF93 File Offset: 0x00009193
		public ICollection<PivotFields> Fields { get; set; }

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x0600034A RID: 842 RVA: 0x0000AF9C File Offset: 0x0000919C
		// (set) Token: 0x0600034B RID: 843 RVA: 0x0000AFB3 File Offset: 0x000091B3
		public int? MinCount { get; set; }
	}
}
