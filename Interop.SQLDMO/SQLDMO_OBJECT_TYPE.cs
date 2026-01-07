using System;

namespace SQLDMO
{
	// Token: 0x02000002 RID: 2
	public enum SQLDMO_OBJECT_TYPE
	{
		// Token: 0x04000002 RID: 2
		SQLDMOObj_Unknown = 16384,
		// Token: 0x04000003 RID: 3
		SQLDMOObj_Application = 0,
		// Token: 0x04000004 RID: 4
		SQLDMOObj_UserDefinedDatatype,
		// Token: 0x04000005 RID: 5
		SQLDMOObj_SystemTable,
		// Token: 0x04000006 RID: 6
		SQLDMOObj_View = 4,
		// Token: 0x04000007 RID: 7
		SQLDMOObj_UserTable = 8,
		// Token: 0x04000008 RID: 8
		SQLDMOObj_StoredProcedure = 16,
		// Token: 0x04000009 RID: 9
		SQLDMOObj_Default = 64,
		// Token: 0x0400000A RID: 10
		SQLDMOObj_Rule = 128,
		// Token: 0x0400000B RID: 11
		SQLDMOObj_Trigger = 256,
		// Token: 0x0400000C RID: 12
		SQLDMOObj_UserDefinedFunction = 4096,
		// Token: 0x0400000D RID: 13
		SQLDMOObj_AllDatabaseUserObjects = 4605,
		// Token: 0x0400000E RID: 14
		SQLDMOObj_AllDatabaseObjects = 4607,
		// Token: 0x0400000F RID: 15
		SQLDMOObj_AllButSystemObjects = 5119,
		// Token: 0x04000010 RID: 16
		SQLDMOObj_SystemDatatype = 4096,
		// Token: 0x04000011 RID: 17
		SQLDMOObj_User = 8192,
		// Token: 0x04000012 RID: 18
		SQLDMOObj_Group = 12288,
		// Token: 0x04000013 RID: 19
		SQLDMOObj_Index = 16384,
		// Token: 0x04000014 RID: 20
		SQLDMOObj_Key = 20480,
		// Token: 0x04000015 RID: 21
		SQLDMOObj_Column = 24576,
		// Token: 0x04000016 RID: 22
		SQLDMOObj_DBObject = 28672,
		// Token: 0x04000017 RID: 23
		SQLDMOObj_DBOption = 32768,
		// Token: 0x04000018 RID: 24
		SQLDMOObj_ProcedureParameter = 36864,
		// Token: 0x04000019 RID: 25
		SQLDMOObj_Permission = 40960,
		// Token: 0x0400001A RID: 26
		SQLDMOObj_IntegratedSecurity = 45056,
		// Token: 0x0400001B RID: 27
		SQLDMOObj_Check = 49152,
		// Token: 0x0400001C RID: 28
		SQLDMOObj_DRIDefault = 53248,
		// Token: 0x0400001D RID: 29
		SQLDMOObj_SQLServer = 131072,
		// Token: 0x0400001E RID: 30
		SQLDMOObj_Database = 135168,
		// Token: 0x0400001F RID: 31
		SQLDMOObj_BackupDevice = 139264,
		// Token: 0x04000020 RID: 32
		SQLDMOObj_Login = 143360,
		// Token: 0x04000021 RID: 33
		SQLDMOObj_Language = 147456,
		// Token: 0x04000022 RID: 34
		SQLDMOObj_RemoteServer = 151552,
		// Token: 0x04000023 RID: 35
		SQLDMOObj_RemoteLogin = 155648,
		// Token: 0x04000024 RID: 36
		SQLDMOObj_Configuration = 159744,
		// Token: 0x04000025 RID: 37
		SQLDMOObj_ConfigValue = 163840,
		// Token: 0x04000026 RID: 38
		SQLDMOObj_QueryResults = 167936,
		// Token: 0x04000027 RID: 39
		SQLDMOObj_TransactionLog = 172032,
		// Token: 0x04000028 RID: 40
		SQLDMOObj_Registry = 176128,
		// Token: 0x04000029 RID: 41
		SQLDMOObj_Transfer = 180224,
		// Token: 0x0400002A RID: 42
		SQLDMOObj_Backup = 184320,
		// Token: 0x0400002B RID: 43
		SQLDMOObj_AutoProperty = 188416,
		// Token: 0x0400002C RID: 44
		SQLDMOObj_ServerGroup = 192512,
		// Token: 0x0400002D RID: 45
		SQLDMOObj_RegisteredServer = 200704,
		// Token: 0x0400002E RID: 46
		SQLDMOObj_BulkCopy = 204800,
		// Token: 0x0400002F RID: 47
		SQLDMOObj_FileGroup = 208896,
		// Token: 0x04000030 RID: 48
		SQLDMOObj_DBFile = 212992,
		// Token: 0x04000031 RID: 49
		SQLDMOObj_LogFile = 217088,
		// Token: 0x04000032 RID: 50
		SQLDMOObj_ServerRole = 221184,
		// Token: 0x04000033 RID: 51
		SQLDMOObj_DatabaseRole = 225280,
		// Token: 0x04000034 RID: 52
		SQLDMOObj_Restore = 229376,
		// Token: 0x04000035 RID: 53
		SQLDMOObj_LinkedServer = 233472,
		// Token: 0x04000036 RID: 54
		SQLDMOObj_LinkedServerLogin = 262144,
		// Token: 0x04000037 RID: 55
		SQLDMOObj_FullTextCatalog = 266240,
		// Token: 0x04000038 RID: 56
		SQLDMOObj_FullTextService = 270336,
		// Token: 0x04000039 RID: 57
		SQLDMOObj_TransPublication = 1052672,
		// Token: 0x0400003A RID: 58
		SQLDMOObj_TransArticle = 1056768,
		// Token: 0x0400003B RID: 59
		SQLDMOObj_TransSubscription = 1060864,
		// Token: 0x0400003C RID: 60
		SQLDMOObj_TransPullSubscription = 1064960,
		// Token: 0x0400003D RID: 61
		SQLDMOObj_MergePublication = 1069056,
		// Token: 0x0400003E RID: 62
		SQLDMOObj_MergeArticle = 1073152,
		// Token: 0x0400003F RID: 63
		SQLDMOObj_MergeSubscription = 1077248,
		// Token: 0x04000040 RID: 64
		SQLDMOObj_MergePullSubscription = 1081344,
		// Token: 0x04000041 RID: 65
		SQLDMOObj_Replication = 1085440,
		// Token: 0x04000042 RID: 66
		SQLDMOObj_Publisher = 1089536,
		// Token: 0x04000043 RID: 67
		SQLDMOObj_Subscriber = 1093632,
		// Token: 0x04000044 RID: 68
		SQLDMOObj_Distributor = 1097728,
		// Token: 0x04000045 RID: 69
		SQLDMOObj_ReplicationSecurity = 1101824,
		// Token: 0x04000046 RID: 70
		SQLDMOObj_DistributionPublisher = 1105920,
		// Token: 0x04000047 RID: 71
		SQLDMOObj_RegisteredSubscriber = 1110016,
		// Token: 0x04000048 RID: 72
		SQLDMOObj_ReplicationDatabase = 1114112,
		// Token: 0x04000049 RID: 73
		SQLDMOObj_DistributionDatabase = 1118208,
		// Token: 0x0400004A RID: 74
		SQLDMOObj_ReplicationTable = 1122304,
		// Token: 0x0400004B RID: 75
		SQLDMOObj_ReplicationStoredProcedure = 1126400,
		// Token: 0x0400004C RID: 76
		SQLDMOObj_DistributionPublication = 1130496,
		// Token: 0x0400004D RID: 77
		SQLDMOObj_DistributionArticle = 1134592,
		// Token: 0x0400004E RID: 78
		SQLDMOObj_DistributionSubscription = 1138688,
		// Token: 0x0400004F RID: 79
		SQLDMOObj_MergeSubsetFilter = 1142784,
		// Token: 0x04000050 RID: 80
		SQLDMOObj_MergeDynamicSnapshotJob = 1146880,
		// Token: 0x04000051 RID: 81
		SQLDMOObj_AlertSystem = 2101248,
		// Token: 0x04000052 RID: 82
		SQLDMOObj_JobServer = 2105344,
		// Token: 0x04000053 RID: 83
		SQLDMOObj_Alert = 2109440,
		// Token: 0x04000054 RID: 84
		SQLDMOObj_Operator = 2113536,
		// Token: 0x04000055 RID: 85
		SQLDMOObj_Job = 2117632,
		// Token: 0x04000056 RID: 86
		SQLDMOObj_JobStep = 2121728,
		// Token: 0x04000057 RID: 87
		SQLDMOObj_TargetServer = 2125824,
		// Token: 0x04000058 RID: 88
		SQLDMOObj_TargetServerGroup = 2129920,
		// Token: 0x04000059 RID: 89
		SQLDMOObj_Category = 2134016,
		// Token: 0x0400005A RID: 90
		SQLDMOObj_Schedule = 2162688,
		// Token: 0x0400005B RID: 91
		SQLDMOObj_JobFilter = 2166784,
		// Token: 0x0400005C RID: 92
		SQLDMOObj_JobHistoryFilter = 2170880,
		// Token: 0x0400005D RID: 93
		SQLDMOObj_JobSchedule = 2174976,
		// Token: 0x0400005E RID: 94
		SQLDMOObj_Last = 268435456
	}
}
