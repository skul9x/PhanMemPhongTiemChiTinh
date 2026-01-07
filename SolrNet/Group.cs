using System;
using System.Collections.Generic;

namespace SolrNet
{
	// Token: 0x0200006F RID: 111
	public class Group<T>
	{
		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000237 RID: 567 RVA: 0x00006910 File Offset: 0x00004B10
		// (set) Token: 0x06000238 RID: 568 RVA: 0x00006927 File Offset: 0x00004B27
		public string GroupValue { get; set; }

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x06000239 RID: 569 RVA: 0x00006930 File Offset: 0x00004B30
		// (set) Token: 0x0600023A RID: 570 RVA: 0x00006947 File Offset: 0x00004B47
		public int NumFound { get; set; }

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x0600023B RID: 571 RVA: 0x00006950 File Offset: 0x00004B50
		// (set) Token: 0x0600023C RID: 572 RVA: 0x00006967 File Offset: 0x00004B67
		public ICollection<T> Documents { get; set; }

		// Token: 0x0600023D RID: 573 RVA: 0x00006970 File Offset: 0x00004B70
		public Group()
		{
			this.Documents = new List<T>();
		}
	}
}
