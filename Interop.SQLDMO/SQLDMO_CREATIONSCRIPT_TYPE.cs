using System;

namespace SQLDMO
{
	// Token: 0x0200004A RID: 74
	public enum SQLDMO_CREATIONSCRIPT_TYPE
	{
		// Token: 0x040002E2 RID: 738
		SQLDMOCreationScript_DisableScripting,
		// Token: 0x040002E3 RID: 739
		SQLDMOCreationScript_PrimaryObject,
		// Token: 0x040002E4 RID: 740
		SQLDMOCreationScript_CustomProcs,
		// Token: 0x040002E5 RID: 741
		SQLDMOCreationScript_ClusteredIndexes = 16,
		// Token: 0x040002E6 RID: 742
		SQLDMOCreationScript_UDDTsToBaseTypes = 32,
		// Token: 0x040002E7 RID: 743
		SQLDMOCreationScript_NonClusteredIndexes = 64,
		// Token: 0x040002E8 RID: 744
		SQLDMOCreationScript_DRI_PrimaryKey = 128,
		// Token: 0x040002E9 RID: 745
		SQLDMOCreationScript_UserTriggers = 256,
		// Token: 0x040002EA RID: 746
		SQLDMOCreationScript_DRI_ForeignKeys = 512,
		// Token: 0x040002EB RID: 747
		SQLDMOCreationScript_DRI_Checks = 1024,
		// Token: 0x040002EC RID: 748
		SQLDMOCreationScript_DRI_Defaults = 2048,
		// Token: 0x040002ED RID: 749
		SQLDMOCreationScript_Collation = 4096,
		// Token: 0x040002EE RID: 750
		SQLDMOCreationScript_ExtendedProperties = 8192,
		// Token: 0x040002EF RID: 751
		SQLDMOCreationScript_DRI_UniqueKeys = 16384,
		// Token: 0x040002F0 RID: 752
		SQLDMOCreationScript_PKUKAsConstraints = 32768
	}
}
