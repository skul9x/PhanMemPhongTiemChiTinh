using System;

namespace SQLDMO
{
	// Token: 0x02000060 RID: 96
	public enum SQLDMO_EVENT_TYPE
	{
		// Token: 0x04000361 RID: 865
		SQLDMOEvent_Unknown,
		// Token: 0x04000362 RID: 866
		SQLDMOEvent_Info,
		// Token: 0x04000363 RID: 867
		SQLDMOEvent_Warning,
		// Token: 0x04000364 RID: 868
		SQLDMOEvent_Error = 4,
		// Token: 0x04000365 RID: 869
		SQLDMOEvent_AuditSuccess = 8,
		// Token: 0x04000366 RID: 870
		SQLDMOEvent_AuditFailure = 16,
		// Token: 0x04000367 RID: 871
		SQLDMOEvent_All = 31
	}
}
