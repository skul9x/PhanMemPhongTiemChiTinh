using System;

namespace SQLDMO
{
	// Token: 0x02000069 RID: 105
	public enum SQLDMO_JOBEXECUTION_STATUS
	{
		// Token: 0x040003B1 RID: 945
		SQLDMOJobExecution_Unknown,
		// Token: 0x040003B2 RID: 946
		SQLDMOJobExecution_Executing,
		// Token: 0x040003B3 RID: 947
		SQLDMOJobExecution_WaitingForWorkerThread,
		// Token: 0x040003B4 RID: 948
		SQLDMOJobExecution_BetweenRetries,
		// Token: 0x040003B5 RID: 949
		SQLDMOJobExecution_Idle,
		// Token: 0x040003B6 RID: 950
		SQLDMOJobExecution_Suspended,
		// Token: 0x040003B7 RID: 951
		SQLDMOJobExecution_WaitingForStepToFinish,
		// Token: 0x040003B8 RID: 952
		SQLDMOJobExecution_PerformingCompletionActions
	}
}
