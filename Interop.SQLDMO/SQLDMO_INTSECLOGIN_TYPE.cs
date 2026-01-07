using System;

namespace SQLDMO
{
	// Token: 0x0200001A RID: 26
	public enum SQLDMO_INTSECLOGIN_TYPE
	{
		// Token: 0x04000165 RID: 357
		SQLDMOIntSecLogin_Unknown,
		// Token: 0x04000166 RID: 358
		SQLDMOIntSecLogin_Min,
		// Token: 0x04000167 RID: 359
		SQLDMOIntSecLogin_Admin = 1,
		// Token: 0x04000168 RID: 360
		SQLDMOIntSecLogin_User,
		// Token: 0x04000169 RID: 361
		SQLDMOIntSecLogin_Replication,
		// Token: 0x0400016A RID: 362
		SQLDMOIntSecLogin_Max = 3
	}
}
