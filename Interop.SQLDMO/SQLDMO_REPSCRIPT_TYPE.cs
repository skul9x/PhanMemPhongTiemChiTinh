using System;

namespace SQLDMO
{
	// Token: 0x02000049 RID: 73
	public enum SQLDMO_REPSCRIPT_TYPE
	{
		// Token: 0x040002C9 RID: 713
		SQLDMORepScript_Default = 256,
		// Token: 0x040002CA RID: 714
		SQLDMORepScript_NoSubscription = 128,
		// Token: 0x040002CB RID: 715
		SQLDMORepScript_InstallDistributor = 256,
		// Token: 0x040002CC RID: 716
		SQLDMORepScript_UninstallDistributor = 512,
		// Token: 0x040002CD RID: 717
		SQLDMORepScript_InstallPublisher = 1024,
		// Token: 0x040002CE RID: 718
		SQLDMORepScript_UninstallPublisher = 2048,
		// Token: 0x040002CF RID: 719
		SQLDMORepScript_ToFileOnly = 4096,
		// Token: 0x040002D0 RID: 720
		SQLDMORepScript_AppendToFile = 8192,
		// Token: 0x040002D1 RID: 721
		SQLDMORepScript_Creation = 16384,
		// Token: 0x040002D2 RID: 722
		SQLDMORepScript_Deletion = 32768,
		// Token: 0x040002D3 RID: 723
		SQLDMORepScript_PublicationCreation = 65536,
		// Token: 0x040002D4 RID: 724
		SQLDMORepScript_PublicationDeletion = 131072,
		// Token: 0x040002D5 RID: 725
		SQLDMORepScript_SubscriptionCreation = 262144,
		// Token: 0x040002D6 RID: 726
		SQLDMORepScript_SubscriptionDeletion = 524288,
		// Token: 0x040002D7 RID: 727
		SQLDMORepScript_PullSubscriptionCreation = 262144,
		// Token: 0x040002D8 RID: 728
		SQLDMORepScript_PullSubscriptionDeletion = 524288,
		// Token: 0x040002D9 RID: 729
		SQLDMORepScript_InstallReplication = 1048576,
		// Token: 0x040002DA RID: 730
		SQLDMORepScript_UninstallReplication = 2097152,
		// Token: 0x040002DB RID: 731
		SQLDMORepScript_ReplicationJobs = 4194304,
		// Token: 0x040002DC RID: 732
		SQLDMORepScript_AnsiFile = 16777216,
		// Token: 0x040002DD RID: 733
		SQLDMORepScript_UnicodeFile = 33554432,
		// Token: 0x040002DE RID: 734
		SQLDMORepScript_EnableReplicationDB = 67108864,
		// Token: 0x040002DF RID: 735
		SQLDMORepScript_DisableReplicationDB = 134217728,
		// Token: 0x040002E0 RID: 736
		SQLDMORepScript_NoCommandTerm = 268435456
	}
}
