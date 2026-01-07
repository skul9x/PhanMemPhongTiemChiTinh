using System;

namespace SQLDMO
{
	// Token: 0x02000005 RID: 5
	public enum SQLDMO_PRIVILEGE_TYPE
	{
		// Token: 0x0400006D RID: 109
		SQLDMOPriv_Unknown,
		// Token: 0x0400006E RID: 110
		SQLDMOPriv_Select,
		// Token: 0x0400006F RID: 111
		SQLDMOPriv_Insert,
		// Token: 0x04000070 RID: 112
		SQLDMOPriv_Update = 4,
		// Token: 0x04000071 RID: 113
		SQLDMOPriv_Delete = 8,
		// Token: 0x04000072 RID: 114
		SQLDMOPriv_Execute = 16,
		// Token: 0x04000073 RID: 115
		SQLDMOPriv_References = 32,
		// Token: 0x04000074 RID: 116
		SQLDMOPriv_AllObjectPrivs = 63,
		// Token: 0x04000075 RID: 117
		SQLDMOPriv_CreateTable = 128,
		// Token: 0x04000076 RID: 118
		SQLDMOPriv_CreateDatabase = 256,
		// Token: 0x04000077 RID: 119
		SQLDMOPriv_CreateView = 512,
		// Token: 0x04000078 RID: 120
		SQLDMOPriv_CreateProcedure = 1024,
		// Token: 0x04000079 RID: 121
		SQLDMOPriv_DumpDatabase = 2048,
		// Token: 0x0400007A RID: 122
		SQLDMOPriv_CreateDefault = 4096,
		// Token: 0x0400007B RID: 123
		SQLDMOPriv_DumpTransaction = 8192,
		// Token: 0x0400007C RID: 124
		SQLDMOPriv_CreateRule = 16384,
		// Token: 0x0400007D RID: 125
		SQLDMOPriv_DumpTable = 32768,
		// Token: 0x0400007E RID: 126
		SQLDMOPriv_CreateFunction = 65536,
		// Token: 0x0400007F RID: 127
		SQLDMOPriv_AllDatabasePrivs = 130944
	}
}
