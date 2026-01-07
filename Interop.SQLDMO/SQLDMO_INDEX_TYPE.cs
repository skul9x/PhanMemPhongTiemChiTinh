using System;

namespace SQLDMO
{
	// Token: 0x02000008 RID: 8
	public enum SQLDMO_INDEX_TYPE
	{
		// Token: 0x0400008D RID: 141
		SQLDMOIndex_Default,
		// Token: 0x0400008E RID: 142
		SQLDMOIndex_IgnoreDupKey,
		// Token: 0x0400008F RID: 143
		SQLDMOIndex_Unique,
		// Token: 0x04000090 RID: 144
		SQLDMOIndex_Clustered = 16,
		// Token: 0x04000091 RID: 145
		SQLDMOIndex_PadIndex = 256,
		// Token: 0x04000092 RID: 146
		SQLDMOIndex_SortedData = 512,
		// Token: 0x04000093 RID: 147
		SQLDMOIndex_SortedDataReorg = 8192,
		// Token: 0x04000094 RID: 148
		SQLDMOIndex_DropExist = 32768,
		// Token: 0x04000095 RID: 149
		SQLDMOIndex_Valid = 41747,
		// Token: 0x04000096 RID: 150
		SQLDMOIndex_Hypothetical = 32,
		// Token: 0x04000097 RID: 151
		SQLDMOIndex_DRIPrimaryKey = 2048,
		// Token: 0x04000098 RID: 152
		SQLDMOIndex_DRIUniqueKey = 4096,
		// Token: 0x04000099 RID: 153
		SQLDMOIndex_DRIIndex = 6144,
		// Token: 0x0400009A RID: 154
		SQLDMOIndex_NoRecompute = 16777216
	}
}
