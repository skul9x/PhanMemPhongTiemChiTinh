using System;

namespace SQLDMO
{
	// Token: 0x02000047 RID: 71
	public enum SQLDMO_TRANSUBSCRIBER_TYPE
	{
		// Token: 0x040002B7 RID: 695
		SQLDMOTranSubscriber_Unknown = 256,
		// Token: 0x040002B8 RID: 696
		SQLDMOTranSubscriber_Min = 0,
		// Token: 0x040002B9 RID: 697
		SQLDMOTranSubscriber_ReadOnly = 0,
		// Token: 0x040002BA RID: 698
		SQLDMOTranSubscriber_Synchronous,
		// Token: 0x040002BB RID: 699
		SQLDMOTranSubscriber_Queued,
		// Token: 0x040002BC RID: 700
		SQLDMOTranSubscriber_Failover,
		// Token: 0x040002BD RID: 701
		SQLDMOTranSubscriber_Default = 0,
		// Token: 0x040002BE RID: 702
		SQLDMOTranSubscriber_Max = 3
	}
}
