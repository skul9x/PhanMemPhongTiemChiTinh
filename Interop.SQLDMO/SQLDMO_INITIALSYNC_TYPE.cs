using System;

namespace SQLDMO
{
	// Token: 0x0200003C RID: 60
	public enum SQLDMO_INITIALSYNC_TYPE
	{
		// Token: 0x04000258 RID: 600
		SQLDMOInitSync_Unknown = 10,
		// Token: 0x04000259 RID: 601
		SQLDMOInitSync_Min = 0,
		// Token: 0x0400025A RID: 602
		SQLDMOInitSync_Default = 0,
		// Token: 0x0400025B RID: 603
		SQLDMOInitSync_BCPNative = 0,
		// Token: 0x0400025C RID: 604
		SQLDMOInitSync_BCPChar,
		// Token: 0x0400025D RID: 605
		SQLDMOInitSync_Concurrent = 3,
		// Token: 0x0400025E RID: 606
		SQLDMOInitSync_ConcurrentChar,
		// Token: 0x0400025F RID: 607
		SQLDMOInitSync_Max = 4
	}
}
