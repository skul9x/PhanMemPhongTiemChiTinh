using System;

namespace SQLDMO
{
	// Token: 0x02000050 RID: 80
	public enum SQLDMO_REPLAGENT_TYPE
	{
		// Token: 0x04000319 RID: 793
		SQLDMOReplAgent_Default,
		// Token: 0x0400031A RID: 794
		SQLDMOReplAgent_Publishers = -1,
		// Token: 0x0400031B RID: 795
		SQLDMOReplAgent_All,
		// Token: 0x0400031C RID: 796
		SQLDMOReplAgent_Snapshot,
		// Token: 0x0400031D RID: 797
		SQLDMOReplAgent_LogReader,
		// Token: 0x0400031E RID: 798
		SQLDMOReplAgent_Distribution,
		// Token: 0x0400031F RID: 799
		SQLDMOReplAgent_Merge,
		// Token: 0x04000320 RID: 800
		SQLDMOReplAgent_Miscellaneous,
		// Token: 0x04000321 RID: 801
		SQLDMOReplAgent_QueueReader = 9
	}
}
