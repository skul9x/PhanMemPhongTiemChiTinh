using System;

namespace Janus.Data
{
	// Token: 0x02000053 RID: 83
	public interface IJanusSortField
	{
		// Token: 0x170001DB RID: 475
		// (get) Token: 0x0600068B RID: 1675
		// (set) Token: 0x0600068C RID: 1676
		IJanusField Field { get; set; }

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x0600068D RID: 1677
		IJanusTable Table { get; }

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x0600068E RID: 1678
		// (set) Token: 0x0600068F RID: 1679
		SortOrder SortOrder { get; set; }
	}
}
