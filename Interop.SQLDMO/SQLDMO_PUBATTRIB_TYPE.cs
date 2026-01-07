using System;

namespace SQLDMO
{
	// Token: 0x0200004D RID: 77
	public enum SQLDMO_PUBATTRIB_TYPE
	{
		// Token: 0x040002FF RID: 767
		SQLDMOPubAttrib_Unknown = 256,
		// Token: 0x04000300 RID: 768
		SQLDMOPubAttrib_Min = 0,
		// Token: 0x04000301 RID: 769
		SQLDMOPubAttrib_AllowPush,
		// Token: 0x04000302 RID: 770
		SQLDMOPubAttrib_AllowPull,
		// Token: 0x04000303 RID: 771
		SQLDMOPubAttrib_AllowAnonymous = 4,
		// Token: 0x04000304 RID: 772
		SQLDMOPubAttrib_InternetEnabled = 8,
		// Token: 0x04000305 RID: 773
		SQLDMOPubAttrib_ImmediateSync = 16,
		// Token: 0x04000306 RID: 774
		SQLDMOPubAttrib_IndependentAgent = 32,
		// Token: 0x04000307 RID: 775
		SQLDMOPubAttrib_SnapshotInDefaultFolder = 64,
		// Token: 0x04000308 RID: 776
		SQLDMOPubAttrib_CompressSnapshot = 128,
		// Token: 0x04000309 RID: 777
		SQLDMOPubAttrib_AllowSubscriptionCopy = 256,
		// Token: 0x0400030A RID: 778
		SQLDMOPubAttrib_Default = 1,
		// Token: 0x0400030B RID: 779
		SQLDMOPubAttrib_Valid = 511
	}
}
