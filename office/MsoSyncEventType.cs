using System;

namespace Microsoft.Office.Core
{
	// Token: 0x020000F5 RID: 245
	public enum MsoSyncEventType
	{
		// Token: 0x040005EA RID: 1514
		msoSyncEventDownloadInitiated,
		// Token: 0x040005EB RID: 1515
		msoSyncEventDownloadSucceeded,
		// Token: 0x040005EC RID: 1516
		msoSyncEventDownloadFailed,
		// Token: 0x040005ED RID: 1517
		msoSyncEventUploadInitiated,
		// Token: 0x040005EE RID: 1518
		msoSyncEventUploadSucceeded,
		// Token: 0x040005EF RID: 1519
		msoSyncEventUploadFailed,
		// Token: 0x040005F0 RID: 1520
		msoSyncEventDownloadNoChange,
		// Token: 0x040005F1 RID: 1521
		msoSyncEventOffline
	}
}
