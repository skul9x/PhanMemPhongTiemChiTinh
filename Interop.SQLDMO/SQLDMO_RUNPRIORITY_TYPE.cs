using System;

namespace SQLDMO
{
	// Token: 0x02000066 RID: 102
	public enum SQLDMO_RUNPRIORITY_TYPE
	{
		// Token: 0x0400039B RID: 923
		SQLDMORunPri_Unknown = 100,
		// Token: 0x0400039C RID: 924
		SQLDMORunPri_Min = 1,
		// Token: 0x0400039D RID: 925
		SQLDMORunPri_Idle = -15,
		// Token: 0x0400039E RID: 926
		SQLDMORunPri_Lowest = -2,
		// Token: 0x0400039F RID: 927
		SQLDMORunPri_BelowNormal,
		// Token: 0x040003A0 RID: 928
		SQLDMORunPri_Normal,
		// Token: 0x040003A1 RID: 929
		SQLDMORunPri_AboveNormal,
		// Token: 0x040003A2 RID: 930
		SQLDMORunPri_Highest,
		// Token: 0x040003A3 RID: 931
		SQLDMORunPri_TimeCritical = 15
	}
}
