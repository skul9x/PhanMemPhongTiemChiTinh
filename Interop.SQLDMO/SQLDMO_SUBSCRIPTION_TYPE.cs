using System;

namespace SQLDMO
{
	// Token: 0x0200004C RID: 76
	public enum SQLDMO_SUBSCRIPTION_TYPE
	{
		// Token: 0x040002F6 RID: 758
		SQLDMOSubscription_Unknown = 256,
		// Token: 0x040002F7 RID: 759
		SQLDMOSubscription_Min = 0,
		// Token: 0x040002F8 RID: 760
		SQLDMOSubscription_Push = 0,
		// Token: 0x040002F9 RID: 761
		SQLDMOSubscription_Pull,
		// Token: 0x040002FA RID: 762
		SQLDMOSubscription_Anonymous,
		// Token: 0x040002FB RID: 763
		SQLDMOSubscription_All,
		// Token: 0x040002FC RID: 764
		SQLDMOSubscription_Default = 0,
		// Token: 0x040002FD RID: 765
		SQLDMOSubscription_Max = 3
	}
}
