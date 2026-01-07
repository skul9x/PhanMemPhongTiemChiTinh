using System;

namespace SQLDMO
{
	// Token: 0x0200001F RID: 31
	public enum SQLDMO_DBUSERPROFILE_TYPE
	{
		// Token: 0x040001A8 RID: 424
		SQLDMODbUserProf_None,
		// Token: 0x040001A9 RID: 425
		SQLDMODbUserProf_DboLogin,
		// Token: 0x040001AA RID: 426
		SQLDMODbUserProf_CreateTable,
		// Token: 0x040001AB RID: 427
		SQLDMODbUserProf_CreateView = 4,
		// Token: 0x040001AC RID: 428
		SQLDMODbUserProf_CreateProcedure = 8,
		// Token: 0x040001AD RID: 429
		SQLDMODbUserProf_DumpDatabase = 16,
		// Token: 0x040001AE RID: 430
		SQLDMODbUserProf_CreateDefault = 32,
		// Token: 0x040001AF RID: 431
		SQLDMODbUserProf_DumpTransaction = 64,
		// Token: 0x040001B0 RID: 432
		SQLDMODbUserProf_CreateRule = 128,
		// Token: 0x040001B1 RID: 433
		SQLDMODbUserProf_DumpTable = 256,
		// Token: 0x040001B2 RID: 434
		SQLDMODbUserProf_CreateFunction = 512,
		// Token: 0x040001B3 RID: 435
		SQLDMODbUserProf_AllProfileBits = 1023,
		// Token: 0x040001B4 RID: 436
		SQLDMODbUserProf_InvalidLogin = 1073741824,
		// Token: 0x040001B5 RID: 437
		SQLDMODbUserProf_InaccessibleDb = -2147483648,
		// Token: 0x040001B6 RID: 438
		SQLDMODbUserProf_DbNotAvailable = -1073741824
	}
}
