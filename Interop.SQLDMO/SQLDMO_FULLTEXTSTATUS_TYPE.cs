using System;

namespace SQLDMO
{
	// Token: 0x0200002D RID: 45
	public enum SQLDMO_FULLTEXTSTATUS_TYPE
	{
		// Token: 0x04000201 RID: 513
		SQLDMOFullText_Idle,
		// Token: 0x04000202 RID: 514
		SQLDMOFullText_CrawlinProgress,
		// Token: 0x04000203 RID: 515
		SQLDMOFullText_Paused,
		// Token: 0x04000204 RID: 516
		SQLDMOFullText_Throttled,
		// Token: 0x04000205 RID: 517
		SQLDMOFullText_Recovering,
		// Token: 0x04000206 RID: 518
		SQLDMOFullText_Shutdown,
		// Token: 0x04000207 RID: 519
		SQLDMOFullText_Incremental,
		// Token: 0x04000208 RID: 520
		SQLDMOFullText_UpdatingIndex,
		// Token: 0x04000209 RID: 521
		SQLDMOFullText_DiskFullPause,
		// Token: 0x0400020A RID: 522
		SQLDMOFullText_Notifications
	}
}
