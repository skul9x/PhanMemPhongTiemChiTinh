using System;

namespace SQLDMO
{
	// Token: 0x02000046 RID: 70
	public enum SQLDMO_RESOLVECONFLICT_TYPE
	{
		// Token: 0x040002B2 RID: 690
		SQLDMOResolveConflict_Unknown = 256,
		// Token: 0x040002B3 RID: 691
		SQLDMOResolveConflict_Resubmit = 1,
		// Token: 0x040002B4 RID: 692
		SQLDMOResolveConflict_Discard,
		// Token: 0x040002B5 RID: 693
		SQLDMOResolveConflict_Default = 1
	}
}
