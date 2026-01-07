using System;

namespace SQLDMO
{
	// Token: 0x02000042 RID: 66
	public enum SQLDMO_ARTSTATUS_TYPE
	{
		// Token: 0x04000293 RID: 659
		SQLDMOArtStat_Min,
		// Token: 0x04000294 RID: 660
		SQLDMOArtStat_Inactive = 0,
		// Token: 0x04000295 RID: 661
		SQLDMOArtStat_Unsynced,
		// Token: 0x04000296 RID: 662
		SQLDMOArtStat_Active,
		// Token: 0x04000297 RID: 663
		SQLDMOArtStat_Conflicts,
		// Token: 0x04000298 RID: 664
		SQLDMOArtStat_Errors,
		// Token: 0x04000299 RID: 665
		SQLDMOArtStat_NewInactive,
		// Token: 0x0400029A RID: 666
		SQLDMOArtStat_NewActive,
		// Token: 0x0400029B RID: 667
		SQLDMOArtStat_Max = 6
	}
}
