using System;

namespace SQLDMO
{
	// Token: 0x0200000E RID: 14
	public enum SQLDMO_DBSTATUS_TYPE
	{
		// Token: 0x040000CD RID: 205
		SQLDMODBStat_Normal,
		// Token: 0x040000CE RID: 206
		SQLDMODBStat_Loading = 32,
		// Token: 0x040000CF RID: 207
		SQLDMODBStat_Recovering = 192,
		// Token: 0x040000D0 RID: 208
		SQLDMODBStat_Suspect = 256,
		// Token: 0x040000D1 RID: 209
		SQLDMODBStat_Offline = 512,
		// Token: 0x040000D2 RID: 210
		SQLDMODBStat_Inaccessible = 992,
		// Token: 0x040000D3 RID: 211
		SQLDMODBStat_EmergencyMode = 32768,
		// Token: 0x040000D4 RID: 212
		SQLDMODBStat_Standby = 1024,
		// Token: 0x040000D5 RID: 213
		SQLDMODBStat_All = 34784
	}
}
