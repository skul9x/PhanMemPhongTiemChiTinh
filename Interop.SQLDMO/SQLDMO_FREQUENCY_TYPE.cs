using System;

namespace SQLDMO
{
	// Token: 0x02000061 RID: 97
	public enum SQLDMO_FREQUENCY_TYPE
	{
		// Token: 0x04000369 RID: 873
		SQLDMOFreq_Unknown,
		// Token: 0x0400036A RID: 874
		SQLDMOFreq_OneTime,
		// Token: 0x0400036B RID: 875
		SQLDMOFreq_Daily = 4,
		// Token: 0x0400036C RID: 876
		SQLDMOFreq_Weekly = 8,
		// Token: 0x0400036D RID: 877
		SQLDMOFreq_Monthly = 16,
		// Token: 0x0400036E RID: 878
		SQLDMOFreq_MonthlyRelative = 32,
		// Token: 0x0400036F RID: 879
		SQLDMOFreq_Autostart = 64,
		// Token: 0x04000370 RID: 880
		SQLDMOFreq_OnIdle = 128,
		// Token: 0x04000371 RID: 881
		SQLDMOFreq_Valid = 255
	}
}
