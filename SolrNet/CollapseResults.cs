using System;
using System.Collections.Generic;

namespace SolrNet
{
	// Token: 0x0200006C RID: 108
	[Obsolete("Use result grouping instead")]
	public class CollapseResults
	{
		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000227 RID: 551 RVA: 0x000067E8 File Offset: 0x000049E8
		// (set) Token: 0x06000228 RID: 552 RVA: 0x000067FF File Offset: 0x000049FF
		public string Field { get; set; }

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000229 RID: 553 RVA: 0x00006808 File Offset: 0x00004A08
		// (set) Token: 0x0600022A RID: 554 RVA: 0x0000681F File Offset: 0x00004A1F
		public ICollection<CollapsedDocument> CollapsedDocuments { get; set; }

		// Token: 0x0600022B RID: 555 RVA: 0x00006828 File Offset: 0x00004A28
		public CollapseResults()
		{
			this.CollapsedDocuments = new List<CollapsedDocument>();
		}
	}
}
