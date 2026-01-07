using System;

namespace SQLDMO
{
	// Token: 0x02000013 RID: 19
	public enum SQLDMO_SCRIPT2_TYPE
	{
		// Token: 0x04000110 RID: 272
		SQLDMOScript2_Default,
		// Token: 0x04000111 RID: 273
		SQLDMOScript2_AnsiPadding,
		// Token: 0x04000112 RID: 274
		SQLDMOScript2_AnsiFile,
		// Token: 0x04000113 RID: 275
		SQLDMOScript2_UnicodeFile = 4,
		// Token: 0x04000114 RID: 276
		SQLDMOScript2_NonStop = 8,
		// Token: 0x04000115 RID: 277
		SQLDMOScript2_NoFG = 16,
		// Token: 0x04000116 RID: 278
		SQLDMOScript2_MarkTriggers = 32,
		// Token: 0x04000117 RID: 279
		SQLDMOScript2_OnlyUserTriggers = 64,
		// Token: 0x04000118 RID: 280
		SQLDMOScript2_EncryptPWD = 128,
		// Token: 0x04000119 RID: 281
		SQLDMOScript2_SeparateXPs = 256,
		// Token: 0x0400011A RID: 282
		SQLDMOScript2_NoWhatIfIndexes = 512,
		// Token: 0x0400011B RID: 283
		SQLDMOScript2_AgentNotify = 1024,
		// Token: 0x0400011C RID: 284
		SQLDMOScript2_AgentAlertJob = 2048,
		// Token: 0x0400011D RID: 285
		SQLDMOScript2_FullTextIndex = 524288,
		// Token: 0x0400011E RID: 286
		SQLDMOScript2_LoginSID = 1048576,
		// Token: 0x0400011F RID: 287
		SQLDMOScript2_FullTextCat = 2097152,
		// Token: 0x04000120 RID: 288
		SQLDMOScript2_ExtendedProperty = 4194304,
		// Token: 0x04000121 RID: 289
		SQLDMOScript2_NoCollation = 8388608,
		// Token: 0x04000122 RID: 290
		SQLDMOScript2_70Only = 16777216,
		// Token: 0x04000123 RID: 291
		SQLDMOScript2_JobDisable = 33554432,
		// Token: 0x04000124 RID: 292
		SQLDMOScript2_ExtendedOnly = 67108864,
		// Token: 0x04000125 RID: 293
		SQLDMOScript2_DontScriptJobServer = 134217728
	}
}
