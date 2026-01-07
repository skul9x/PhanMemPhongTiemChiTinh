using System;

namespace SQLDMO
{
	// Token: 0x02000012 RID: 18
	public enum SQLDMO_SCRIPT_TYPE
	{
		// Token: 0x040000E8 RID: 232
		SQLDMOScript_None,
		// Token: 0x040000E9 RID: 233
		SQLDMOScript_Default = 4,
		// Token: 0x040000EA RID: 234
		SQLDMOScript_Drops = 1,
		// Token: 0x040000EB RID: 235
		SQLDMOScript_ObjectPermissions,
		// Token: 0x040000EC RID: 236
		SQLDMOScript_PrimaryObject = 4,
		// Token: 0x040000ED RID: 237
		SQLDMOScript_ClusteredIndexes = 8,
		// Token: 0x040000EE RID: 238
		SQLDMOScript_Triggers = 16,
		// Token: 0x040000EF RID: 239
		SQLDMOScript_DatabasePermissions = 32,
		// Token: 0x040000F0 RID: 240
		SQLDMOScript_Permissions = 34,
		// Token: 0x040000F1 RID: 241
		SQLDMOScript_ToFileOnly = 64,
		// Token: 0x040000F2 RID: 242
		SQLDMOScript_Bindings = 128,
		// Token: 0x040000F3 RID: 243
		SQLDMOScript_AppendToFile = 256,
		// Token: 0x040000F4 RID: 244
		SQLDMOScript_NoDRI = 512,
		// Token: 0x040000F5 RID: 245
		SQLDMOScript_UDDTsToBaseType = 1024,
		// Token: 0x040000F6 RID: 246
		SQLDMOScript_IncludeIfNotExists = 4096,
		// Token: 0x040000F7 RID: 247
		SQLDMOScript_NonClusteredIndexes = 8192,
		// Token: 0x040000F8 RID: 248
		SQLDMOScript_Indexes = 73736,
		// Token: 0x040000F9 RID: 249
		SQLDMOScript_Aliases = 16384,
		// Token: 0x040000FA RID: 250
		SQLDMOScript_NoCommandTerm = 32768,
		// Token: 0x040000FB RID: 251
		SQLDMOScript_DRIIndexes = 65536,
		// Token: 0x040000FC RID: 252
		SQLDMOScript_IncludeHeaders = 131072,
		// Token: 0x040000FD RID: 253
		SQLDMOScript_OwnerQualify = 262144,
		// Token: 0x040000FE RID: 254
		SQLDMOScript_TimestampToBinary = 524288,
		// Token: 0x040000FF RID: 255
		SQLDMOScript_SortedData = 1048576,
		// Token: 0x04000100 RID: 256
		SQLDMOScript_SortedDataReorg = 2097152,
		// Token: 0x04000101 RID: 257
		SQLDMOScript_TransferDefault = 422143,
		// Token: 0x04000102 RID: 258
		SQLDMOScript_DRI_NonClustered = 4194304,
		// Token: 0x04000103 RID: 259
		SQLDMOScript_DRI_Clustered = 8388608,
		// Token: 0x04000104 RID: 260
		SQLDMOScript_DRI_Checks = 16777216,
		// Token: 0x04000105 RID: 261
		SQLDMOScript_DRI_Defaults = 33554432,
		// Token: 0x04000106 RID: 262
		SQLDMOScript_DRI_UniqueKeys = 67108864,
		// Token: 0x04000107 RID: 263
		SQLDMOScript_DRI_ForeignKeys = 134217728,
		// Token: 0x04000108 RID: 264
		SQLDMOScript_DRI_PrimaryKey = 268435456,
		// Token: 0x04000109 RID: 265
		SQLDMOScript_DRI_AllKeys = 469762048,
		// Token: 0x0400010A RID: 266
		SQLDMOScript_DRI_AllConstraints = 520093696,
		// Token: 0x0400010B RID: 267
		SQLDMOScript_DRI_All = 532676608,
		// Token: 0x0400010C RID: 268
		SQLDMOScript_DRIWithNoCheck = 536870912,
		// Token: 0x0400010D RID: 269
		SQLDMOScript_NoIdentity = 1073741824,
		// Token: 0x0400010E RID: 270
		SQLDMOScript_UseQuotedIdentifiers = -2147483648
	}
}
