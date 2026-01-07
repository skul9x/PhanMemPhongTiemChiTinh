using System;

namespace SQLDMO
{
	// Token: 0x02000015 RID: 21
	public enum SQLDMO_DEPENDENCY_TYPE
	{
		// Token: 0x0400012D RID: 301
		SQLDMODep_Parents,
		// Token: 0x0400012E RID: 302
		SQLDMODep_FullHierarchy = 65536,
		// Token: 0x0400012F RID: 303
		SQLDMODep_OrderDescending = 131072,
		// Token: 0x04000130 RID: 304
		SQLDMODep_Children = 262144,
		// Token: 0x04000131 RID: 305
		SQLDMODep_ReturnInputObject = 524288,
		// Token: 0x04000132 RID: 306
		SQLDMODep_FirstLevelOnly = 1048576,
		// Token: 0x04000133 RID: 307
		SQLDMODep_DRIOnly = 2097152,
		// Token: 0x04000134 RID: 308
		SQLDMODep_IncludeSystem = 4194304,
		// Token: 0x04000135 RID: 309
		SQLDMODep_Valid = 8323072
	}
}
