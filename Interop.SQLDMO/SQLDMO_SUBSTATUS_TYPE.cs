using System;

namespace SQLDMO
{
	// Token: 0x02000043 RID: 67
	public enum SQLDMO_SUBSTATUS_TYPE
	{
		// Token: 0x0400029D RID: 669
		SQLDMOSubStat_Unknown = 1000,
		// Token: 0x0400029E RID: 670
		SQLDMOSubStat_Default = 1000,
		// Token: 0x0400029F RID: 671
		SQLDMOSubStat_Min = 0,
		// Token: 0x040002A0 RID: 672
		SQLDMOSubStat_Inactive = 0,
		// Token: 0x040002A1 RID: 673
		SQLDMOSubStat_Unsynced,
		// Token: 0x040002A2 RID: 674
		SQLDMOSubStat_Active,
		// Token: 0x040002A3 RID: 675
		SQLDMOSubStat_Max = 2
	}
}
