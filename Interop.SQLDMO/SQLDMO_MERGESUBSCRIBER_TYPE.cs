using System;

namespace SQLDMO
{
	// Token: 0x02000048 RID: 72
	public enum SQLDMO_MERGESUBSCRIBER_TYPE
	{
		// Token: 0x040002C0 RID: 704
		SQLDMOMergeSubscriber_Unknown = 256,
		// Token: 0x040002C1 RID: 705
		SQLDMOMergeSubscriber_Min = 1,
		// Token: 0x040002C2 RID: 706
		SQLDMOMergeSubscriber_Global = 1,
		// Token: 0x040002C3 RID: 707
		SQLDMOMergeSubscriber_Local,
		// Token: 0x040002C4 RID: 708
		SQLDMOMergeSubscriber_Anonymous,
		// Token: 0x040002C5 RID: 709
		SQLDMOMergeSubscriber_Republishing,
		// Token: 0x040002C6 RID: 710
		SQLDMOMergeSubscriber_Default = 2,
		// Token: 0x040002C7 RID: 711
		SQLDMOMergeSubscriber_Max = 4
	}
}
