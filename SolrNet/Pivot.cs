using System;
using System.Collections.Generic;

namespace SolrNet
{
	// Token: 0x02000091 RID: 145
	public class Pivot
	{
		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06000323 RID: 803 RVA: 0x00009A74 File Offset: 0x00007C74
		// (set) Token: 0x06000324 RID: 804 RVA: 0x00009A8B File Offset: 0x00007C8B
		public string Field { get; set; }

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06000325 RID: 805 RVA: 0x00009A94 File Offset: 0x00007C94
		// (set) Token: 0x06000326 RID: 806 RVA: 0x00009AAB File Offset: 0x00007CAB
		public string Value { get; set; }

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000327 RID: 807 RVA: 0x00009AB4 File Offset: 0x00007CB4
		// (set) Token: 0x06000328 RID: 808 RVA: 0x00009ACB File Offset: 0x00007CCB
		public int Count { get; set; }

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000329 RID: 809 RVA: 0x00009AD4 File Offset: 0x00007CD4
		// (set) Token: 0x0600032A RID: 810 RVA: 0x00009AEB File Offset: 0x00007CEB
		public List<Pivot> ChildPivots { get; set; }

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x0600032B RID: 811 RVA: 0x00009AF4 File Offset: 0x00007CF4
		// (set) Token: 0x0600032C RID: 812 RVA: 0x00009B0B File Offset: 0x00007D0B
		public bool HasChildPivots { get; set; }

		// Token: 0x0600032D RID: 813 RVA: 0x00009B14 File Offset: 0x00007D14
		public Pivot()
		{
			this.HasChildPivots = false;
		}
	}
}
