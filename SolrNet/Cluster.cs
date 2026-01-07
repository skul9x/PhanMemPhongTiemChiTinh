using System;
using System.Collections.Generic;

namespace SolrNet
{
	// Token: 0x02000004 RID: 4
	[Serializable]
	public class Cluster
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600000C RID: 12 RVA: 0x00002258 File Offset: 0x00000458
		// (set) Token: 0x0600000D RID: 13 RVA: 0x0000226F File Offset: 0x0000046F
		public string Label { get; set; }

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000E RID: 14 RVA: 0x00002278 File Offset: 0x00000478
		// (set) Token: 0x0600000F RID: 15 RVA: 0x0000228F File Offset: 0x0000048F
		public double Score { get; set; }

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000010 RID: 16 RVA: 0x00002298 File Offset: 0x00000498
		// (set) Token: 0x06000011 RID: 17 RVA: 0x000022AF File Offset: 0x000004AF
		public ICollection<string> Documents { get; set; }
	}
}
