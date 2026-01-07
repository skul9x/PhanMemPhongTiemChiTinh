using System;

namespace Microsoft.Office.Core
{
	// Token: 0x020000F7 RID: 247
	public enum MsoSyncStatusType
	{
		// Token: 0x04000605 RID: 1541
		msoSyncStatusNoSharedWorkspace,
		// Token: 0x04000606 RID: 1542
		msoSyncStatusLatest,
		// Token: 0x04000607 RID: 1543
		msoSyncStatusNewerAvailable,
		// Token: 0x04000608 RID: 1544
		msoSyncStatusLocalChanges,
		// Token: 0x04000609 RID: 1545
		msoSyncStatusConflict,
		// Token: 0x0400060A RID: 1546
		msoSyncStatusSuspended,
		// Token: 0x0400060B RID: 1547
		msoSyncStatusError
	}
}
