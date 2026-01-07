using System;
using System.Collections.Generic;

namespace SolrNet.Impl
{
	// Token: 0x02000087 RID: 135
	public class TermsResult
	{
		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x06000308 RID: 776 RVA: 0x00009218 File Offset: 0x00007418
		// (set) Token: 0x06000309 RID: 777 RVA: 0x0000922F File Offset: 0x0000742F
		public string Field { get; set; }

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x0600030A RID: 778 RVA: 0x00009238 File Offset: 0x00007438
		// (set) Token: 0x0600030B RID: 779 RVA: 0x0000924F File Offset: 0x0000744F
		public ICollection<KeyValuePair<string, int>> Terms { get; set; }
	}
}
