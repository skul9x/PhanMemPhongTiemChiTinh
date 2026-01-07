using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000089 RID: 137
	[DefaultMember("Columns")]
	[Guid("10020406-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(4288)]
	[ComImport]
	public interface _Table : _IVSQLDMOStdObject
	{
		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x06000408 RID: 1032
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x06000409 RID: 1033
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x0600040A RID: 1034
		// (set) Token: 0x0600040B RID: 1035
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x0600040C RID: 1036
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x0600040D RID: 1037
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x0600040E RID: 1038
		// (set) Token: 0x0600040F RID: 1039
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x06000410 RID: 1040
		[DispId(0)]
		[IndexerName("Columns")]
		Columns Columns { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x06000411 RID: 1041
		[DispId(10)]
		int DataSpaceUsed { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x06000412 RID: 1042
		[DispId(11)]
		int IndexSpaceUsed { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x06000413 RID: 1043
		[DispId(12)]
		SQLDMO_TABLEATT_TYPE Attributes { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x06000414 RID: 1044
		[DispId(13)]
		Keys Keys { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x06000415 RID: 1045
		// (set) Token: 0x06000416 RID: 1046
		[DispId(14)]
		string Owner { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x06000417 RID: 1047
		[DispId(15)]
		int ID { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x06000418 RID: 1048
		[DispId(16)]
		string CreateDate { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x06000419 RID: 1049
		[DispId(17)]
		Key PrimaryKey { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x0600041A RID: 1050
		[DispId(18)]
		Indexes Indexes { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x0600041B RID: 1051
		[DispId(19)]
		Triggers Triggers { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x0600041C RID: 1052
		[DispId(20)]
		Checks Checks { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x0600041D RID: 1053
		[DispId(21)]
		_Index ClusteredIndex { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x0600041E RID: 1054
		[DispId(22)]
		bool SystemObject { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x0600041F RID: 1055
		[DispId(23)]
		int Rows { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000420 RID: 1056
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeginAlter();

		// Token: 0x06000421 RID: 1057
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DoAlter();

		// Token: 0x06000422 RID: 1058
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CancelAlter();

		// Token: 0x06000423 RID: 1059
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReCompileReferences();

		// Token: 0x06000424 RID: 1060
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Grant([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string GranteeNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object GrantGrant, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AsRole);

		// Token: 0x06000425 RID: 1061
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Revoke([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string RevokeeNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object GrantGrant, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RevokeGrantOption, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AsRole);

		// Token: 0x06000426 RID: 1062
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SQLObjectList ListPermissions([In] SQLDMO_PRIVILEGE_TYPE PrivilegeTypes = SQLDMO_PRIVILEGE_TYPE.SQLDMOPriv_AllObjectPrivs);

		// Token: 0x06000427 RID: 1063
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SQLObjectList ListUserPermissions([MarshalAs(UnmanagedType.BStr)] [In] string UserName);

		// Token: 0x06000428 RID: 1064
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string CheckTable();

		// Token: 0x06000429 RID: 1065
		[DispId(111)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void TruncateData();

		// Token: 0x0600042A RID: 1066
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UpdateStatistics();

		// Token: 0x0600042B RID: 1067
		[DispId(113)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();

		// Token: 0x0600042C RID: 1068
		[DispId(115)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumReferencedKeys([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReferencedTableName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IncludeAllCandidates);

		// Token: 0x0600042D RID: 1069
		[DispId(116)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumReferencedTables([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IncludeAllCandidates);

		// Token: 0x0600042E RID: 1070
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumReferencingKeys([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReferencingTableName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IncludeAllCandidates);

		// Token: 0x0600042F RID: 1071
		[DispId(118)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumReferencingTables([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IncludeAllCandidates);

		// Token: 0x06000430 RID: 1072
		[DispId(119)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumDependencies([In] SQLDMO_DEPENDENCY_TYPE DependencyType = SQLDMO_DEPENDENCY_TYPE.SQLDMODep_Parents);

		// Token: 0x06000431 RID: 1073
		[DispId(120)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertColumn([MarshalAs(UnmanagedType.Interface)] [In] _Column NewColumn, [MarshalAs(UnmanagedType.BStr)] [In] string BeforeColumnName);

		// Token: 0x06000432 RID: 1074
		[DispId(121)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RecalcSpaceUsage();

		// Token: 0x06000433 RID: 1075
		[DispId(122)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumLastStatisticsUpdates([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IndexName);

		// Token: 0x06000434 RID: 1076
		[DispId(123)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object NewName, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x06000435 RID: 1077
		[DispId(124)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DoAlterWithNoCheck();

		// Token: 0x06000436 RID: 1078
		[DispId(125)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Refresh();

		// Token: 0x06000437 RID: 1079
		[DispId(127)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int ImportData([MarshalAs(UnmanagedType.Interface)] [In] _BulkCopy Bcp);

		// Token: 0x06000438 RID: 1080
		[DispId(128)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int ExportData([MarshalAs(UnmanagedType.Interface)] [In] _BulkCopy Bcp);

		// Token: 0x06000439 RID: 1081
		[DispId(129)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RebuildIndexes([In] SQLDMO_INDEX_TYPE SortedDataType = SQLDMO_INDEX_TYPE.SQLDMOIndex_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FillFactor);

		// Token: 0x0600043A RID: 1082
		[DispId(130)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CheckIdentityValue();

		// Token: 0x0600043B RID: 1083
		[DispId(131)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string CheckTableDataOnly();

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x0600043C RID: 1084
		[DispId(24)]
		bool InAlter { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x0600043D RID: 1085
		// (set) Token: 0x0600043E RID: 1086
		[DispId(25)]
		string FileGroup { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x0600043F RID: 1087
		// (set) Token: 0x06000440 RID: 1088
		[DispId(26)]
		string TextFileGroup { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06000441 RID: 1089
		[DispId(132)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Deny([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string DenyeeNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object GrantGrant);

		// Token: 0x06000442 RID: 1090
		[DispId(133)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GenerateSQL([MarshalAs(UnmanagedType.Interface)] [In] _Database pDB);

		// Token: 0x06000443 RID: 1091
		[DispId(134)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string CheckTextAllocsFast();

		// Token: 0x06000444 RID: 1092
		[TypeLibFunc(64)]
		[DispId(135)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string CheckTextAllocsFull();

		// Token: 0x06000445 RID: 1093
		[DispId(136)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UpdateStatisticsWith([In] SQLDMO_STAT_AFFECT_TYPE AffectType, [In] SQLDMO_STAT_SCAN_TYPE ScanType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScanNumber, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReCompute);

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x06000446 RID: 1094
		// (set) Token: 0x06000447 RID: 1095
		[DispId(27)]
		bool FullTextIndex { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x06000448 RID: 1096
		// (set) Token: 0x06000449 RID: 1097
		[DispId(28)]
		string UniqueIndexForFullText { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x0600044A RID: 1098
		// (set) Token: 0x0600044B RID: 1099
		[DispId(29)]
		string FullTextCatalogName { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x0600044C RID: 1100
		// (set) Token: 0x0600044D RID: 1101
		[DispId(30)]
		bool FullTextIndexActive { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x0600044E RID: 1102
		[DispId(31)]
		int FullTextKeyColumn { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600044F RID: 1103
		[DispId(137)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		NameList ListAvailableUniqueIndexesForFullText();

		// Token: 0x06000450 RID: 1104
		[DispId(138)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string FullTextIndexScript();

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x06000451 RID: 1105
		[DispId(32)]
		bool HasClusteredIndex { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x06000452 RID: 1106
		[DispId(33)]
		bool HasIndex { [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x06000453 RID: 1107
		[DispId(34)]
		bool FakeSystemTable { [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
