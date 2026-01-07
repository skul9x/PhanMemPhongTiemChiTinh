using System;

namespace SQLDMO
{
	// Token: 0x02000018 RID: 24
	public enum SQLDMO_SRVOPTION_TYPE
	{
		// Token: 0x04000145 RID: 325
		SQLDMOSrvOpt_Unknown,
		// Token: 0x04000146 RID: 326
		SQLDMOSrvOpt_RPC,
		// Token: 0x04000147 RID: 327
		SQLDMOSrvOpt_Publisher,
		// Token: 0x04000148 RID: 328
		SQLDMOSrvOpt_Subscriber = 4,
		// Token: 0x04000149 RID: 329
		SQLDMOSrvOpt_Distributor = 8,
		// Token: 0x0400014A RID: 330
		SQLDMOSrvOpt_DistPublisher = 16,
		// Token: 0x0400014B RID: 331
		SQLDMOSrvOpt_RPC_out = 64,
		// Token: 0x0400014C RID: 332
		SQLDMOSrvOpt_DataAccess = 128,
		// Token: 0x0400014D RID: 333
		SQLDMOSrvOpt_CollationCompatible = 256,
		// Token: 0x0400014E RID: 334
		SQLDMOSrvOpt_UseRemoteCollation = 1024,
		// Token: 0x0400014F RID: 335
		SQLDMOSrvOpt_LazySchemaValid = 2048,
		// Token: 0x04000150 RID: 336
		SQLDMOSrvOpt_NonTransacted = 4096,
		// Token: 0x04000151 RID: 337
		SQLDMOSrvOpt_InProcess = 8192,
		// Token: 0x04000152 RID: 338
		SQLDMOSrvOpt_IndexAsAccessPath = 16384,
		// Token: 0x04000153 RID: 339
		SQLDMOSrvOpt_LevelZeroOnly = 32768,
		// Token: 0x04000154 RID: 340
		SQLDMOSrvOpt_NestedQueries = 65536,
		// Token: 0x04000155 RID: 341
		SQLDMOSrvOpt_DynamicParameters = 131072
	}
}
