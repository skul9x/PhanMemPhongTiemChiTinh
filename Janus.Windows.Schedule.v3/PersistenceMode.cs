using System;

namespace Janus.Windows.Schedule
{
	// Token: 0x0200009D RID: 157
	[Flags]
	internal enum PersistenceMode
	{
		// Token: 0x04000688 RID: 1672
		Fields = 1,
		// Token: 0x04000689 RID: 1673
		FormatConditions = 2,
		// Token: 0x0400068A RID: 1674
		StoredFilters = 4,
		// Token: 0x0400068B RID: 1675
		FilterCondition = 8,
		// Token: 0x0400068C RID: 1676
		InternalImageList = 16,
		// Token: 0x0400068D RID: 1677
		AppearanceProperties = 32,
		// Token: 0x0400068E RID: 1678
		OtherProperties = 64,
		// Token: 0x0400068F RID: 1679
		Dates = 128,
		// Token: 0x04000690 RID: 1680
		Owners = 256,
		// Token: 0x04000691 RID: 1681
		All = 511
	}
}
