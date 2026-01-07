using System;

namespace SQLDMO
{
	// Token: 0x0200004E RID: 78
	public enum SQLDMO_TASKSTATUS_TYPE
	{
		// Token: 0x0400030D RID: 781
		SQLDMOTask_Pending,
		// Token: 0x0400030E RID: 782
		SQLDMOTask_Starting,
		// Token: 0x0400030F RID: 783
		SQLDMOTask_Succeeded,
		// Token: 0x04000310 RID: 784
		SQLDMOTask_Running,
		// Token: 0x04000311 RID: 785
		SQLDMOTask_Idle,
		// Token: 0x04000312 RID: 786
		SQLDMOTask_Retry,
		// Token: 0x04000313 RID: 787
		SQLDMOTask_Failed
	}
}
