using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000087 RID: 135
	[Guid("10020400-E260-11CF-AE68-00AA004A34D5")]
	[ClassInterface(0)]
	[DefaultMember("Columns")]
	[TypeLibType(2)]
	[ComImport]
	public class TableClass : _Table, Table, _Table2
	{
		// Token: 0x06000361 RID: 865
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern TableClass();

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x06000362 RID: 866
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x06000363 RID: 867
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x06000364 RID: 868
		// (set) Token: 0x06000365 RID: 869
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x06000366 RID: 870
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x06000367 RID: 871
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x06000368 RID: 872
		// (set) Token: 0x06000369 RID: 873
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x0600036A RID: 874
		[DispId(0)]
		[IndexerName("Columns")]
		public virtual extern Columns Columns { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x0600036B RID: 875
		[DispId(10)]
		public virtual extern int DataSpaceUsed { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x0600036C RID: 876
		[DispId(11)]
		public virtual extern int IndexSpaceUsed { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x0600036D RID: 877
		[DispId(12)]
		public virtual extern SQLDMO_TABLEATT_TYPE Attributes { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x0600036E RID: 878
		[DispId(13)]
		public virtual extern Keys Keys { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x0600036F RID: 879
		// (set) Token: 0x06000370 RID: 880
		[DispId(14)]
		public virtual extern string Owner { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x06000371 RID: 881
		[DispId(15)]
		public virtual extern int ID { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x06000372 RID: 882
		[DispId(16)]
		public virtual extern string CreateDate { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x06000373 RID: 883
		[DispId(17)]
		public virtual extern Key PrimaryKey { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x06000374 RID: 884
		[DispId(18)]
		public virtual extern Indexes Indexes { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x06000375 RID: 885
		[DispId(19)]
		public virtual extern Triggers Triggers { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x06000376 RID: 886
		[DispId(20)]
		public virtual extern Checks Checks { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x06000377 RID: 887
		[DispId(21)]
		public virtual extern _Index ClusteredIndex { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x06000378 RID: 888
		[DispId(22)]
		public virtual extern bool SystemObject { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x06000379 RID: 889
		[DispId(23)]
		public virtual extern int Rows { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600037A RID: 890
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void BeginAlter();

		// Token: 0x0600037B RID: 891
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DoAlter();

		// Token: 0x0600037C RID: 892
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CancelAlter();

		// Token: 0x0600037D RID: 893
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ReCompileReferences();

		// Token: 0x0600037E RID: 894
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Grant([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string GranteeNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object GrantGrant, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AsRole);

		// Token: 0x0600037F RID: 895
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Revoke([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string RevokeeNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object GrantGrant, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RevokeGrantOption, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AsRole);

		// Token: 0x06000380 RID: 896
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList ListPermissions([In] SQLDMO_PRIVILEGE_TYPE PrivilegeTypes = SQLDMO_PRIVILEGE_TYPE.SQLDMOPriv_AllObjectPrivs);

		// Token: 0x06000381 RID: 897
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList ListUserPermissions([MarshalAs(UnmanagedType.BStr)] [In] string UserName);

		// Token: 0x06000382 RID: 898
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string CheckTable();

		// Token: 0x06000383 RID: 899
		[DispId(111)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void TruncateData();

		// Token: 0x06000384 RID: 900
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void UpdateStatistics();

		// Token: 0x06000385 RID: 901
		[DispId(113)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x06000386 RID: 902
		[DispId(115)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumReferencedKeys([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReferencedTableName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IncludeAllCandidates);

		// Token: 0x06000387 RID: 903
		[DispId(116)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumReferencedTables([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IncludeAllCandidates);

		// Token: 0x06000388 RID: 904
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumReferencingKeys([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReferencingTableName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IncludeAllCandidates);

		// Token: 0x06000389 RID: 905
		[DispId(118)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumReferencingTables([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IncludeAllCandidates);

		// Token: 0x0600038A RID: 906
		[DispId(119)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumDependencies([In] SQLDMO_DEPENDENCY_TYPE DependencyType = SQLDMO_DEPENDENCY_TYPE.SQLDMODep_Parents);

		// Token: 0x0600038B RID: 907
		[DispId(120)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void InsertColumn([MarshalAs(UnmanagedType.Interface)] [In] _Column NewColumn, [MarshalAs(UnmanagedType.BStr)] [In] string BeforeColumnName);

		// Token: 0x0600038C RID: 908
		[DispId(121)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RecalcSpaceUsage();

		// Token: 0x0600038D RID: 909
		[DispId(122)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumLastStatisticsUpdates([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IndexName);

		// Token: 0x0600038E RID: 910
		[DispId(123)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object NewName, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x0600038F RID: 911
		[DispId(124)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DoAlterWithNoCheck();

		// Token: 0x06000390 RID: 912
		[DispId(125)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Refresh();

		// Token: 0x06000391 RID: 913
		[DispId(127)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern int ImportData([MarshalAs(UnmanagedType.Interface)] [In] _BulkCopy Bcp);

		// Token: 0x06000392 RID: 914
		[DispId(128)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern int ExportData([MarshalAs(UnmanagedType.Interface)] [In] _BulkCopy Bcp);

		// Token: 0x06000393 RID: 915
		[DispId(129)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RebuildIndexes([In] SQLDMO_INDEX_TYPE SortedDataType = SQLDMO_INDEX_TYPE.SQLDMOIndex_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FillFactor);

		// Token: 0x06000394 RID: 916
		[DispId(130)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CheckIdentityValue();

		// Token: 0x06000395 RID: 917
		[DispId(131)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string CheckTableDataOnly();

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x06000396 RID: 918
		[DispId(24)]
		public virtual extern bool InAlter { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x06000397 RID: 919
		// (set) Token: 0x06000398 RID: 920
		[DispId(25)]
		public virtual extern string FileGroup { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x06000399 RID: 921
		// (set) Token: 0x0600039A RID: 922
		[DispId(26)]
		public virtual extern string TextFileGroup { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x0600039B RID: 923
		[DispId(132)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Deny([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string DenyeeNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object GrantGrant);

		// Token: 0x0600039C RID: 924
		[DispId(133)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string GenerateSQL([MarshalAs(UnmanagedType.Interface)] [In] _Database pDB);

		// Token: 0x0600039D RID: 925
		[DispId(134)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string CheckTextAllocsFast();

		// Token: 0x0600039E RID: 926
		[DispId(135)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string CheckTextAllocsFull();

		// Token: 0x0600039F RID: 927
		[DispId(136)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void UpdateStatisticsWith([In] SQLDMO_STAT_AFFECT_TYPE AffectType, [In] SQLDMO_STAT_SCAN_TYPE ScanType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScanNumber, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReCompute);

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x060003A0 RID: 928
		// (set) Token: 0x060003A1 RID: 929
		[DispId(27)]
		public virtual extern bool FullTextIndex { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x060003A2 RID: 930
		// (set) Token: 0x060003A3 RID: 931
		[DispId(28)]
		public virtual extern string UniqueIndexForFullText { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x060003A4 RID: 932
		// (set) Token: 0x060003A5 RID: 933
		[DispId(29)]
		public virtual extern string FullTextCatalogName { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x060003A6 RID: 934
		// (set) Token: 0x060003A7 RID: 935
		[DispId(30)]
		public virtual extern bool FullTextIndexActive { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x060003A8 RID: 936
		[DispId(31)]
		public virtual extern int FullTextKeyColumn { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060003A9 RID: 937
		[DispId(137)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern NameList ListAvailableUniqueIndexesForFullText();

		// Token: 0x060003AA RID: 938
		[DispId(138)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string FullTextIndexScript();

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x060003AB RID: 939
		[DispId(32)]
		public virtual extern bool HasClusteredIndex { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x060003AC RID: 940
		[DispId(33)]
		public virtual extern bool HasIndex { [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x060003AD RID: 941
		[DispId(34)]
		public virtual extern bool FakeSystemTable { [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x060003AE RID: 942
		public virtual extern Application _Table2_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x060003AF RID: 943
		public virtual extern _IVSQLDMOStdObject _Table2_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x060003B0 RID: 944
		// (set) Token: 0x060003B1 RID: 945
		public virtual extern int _Table2_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x060003B2 RID: 946
		public virtual extern SQLDMO_OBJECT_TYPE _Table2_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x060003B3 RID: 947
		public virtual extern Properties _Table2_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x060003B4 RID: 948
		// (set) Token: 0x060003B5 RID: 949
		public virtual extern string _Table2_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x060003B6 RID: 950
		public virtual extern Columns _Table2_Columns { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x060003B7 RID: 951
		public virtual extern int _Table2_DataSpaceUsed { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x060003B8 RID: 952
		public virtual extern int _Table2_IndexSpaceUsed { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x060003B9 RID: 953
		public virtual extern SQLDMO_TABLEATT_TYPE _Table2_Attributes { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x060003BA RID: 954
		public virtual extern Keys _Table2_Keys { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x060003BB RID: 955
		// (set) Token: 0x060003BC RID: 956
		public virtual extern string _Table2_Owner { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x060003BD RID: 957
		public virtual extern int _Table2_ID { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x060003BE RID: 958
		public virtual extern string _Table2_CreateDate { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x060003BF RID: 959
		public virtual extern Key _Table2_PrimaryKey { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x060003C0 RID: 960
		public virtual extern Indexes _Table2_Indexes { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x060003C1 RID: 961
		public virtual extern Triggers _Table2_Triggers { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x060003C2 RID: 962
		public virtual extern Checks _Table2_Checks { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x060003C3 RID: 963
		public virtual extern _Index _Table2_ClusteredIndex { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x060003C4 RID: 964
		public virtual extern bool _Table2_SystemObject { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x060003C5 RID: 965
		public virtual extern int _Table2_Rows { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060003C6 RID: 966
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Table2_BeginAlter();

		// Token: 0x060003C7 RID: 967
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Table2_DoAlter();

		// Token: 0x060003C8 RID: 968
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Table2_CancelAlter();

		// Token: 0x060003C9 RID: 969
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Table2_ReCompileReferences();

		// Token: 0x060003CA RID: 970
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Table2_Grant([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string GranteeNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object GrantGrant, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AsRole);

		// Token: 0x060003CB RID: 971
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Table2_Revoke([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string RevokeeNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object GrantGrant, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RevokeGrantOption, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AsRole);

		// Token: 0x060003CC RID: 972
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList _Table2_ListPermissions([In] SQLDMO_PRIVILEGE_TYPE PrivilegeTypes = SQLDMO_PRIVILEGE_TYPE.SQLDMOPriv_AllObjectPrivs);

		// Token: 0x060003CD RID: 973
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList _Table2_ListUserPermissions([MarshalAs(UnmanagedType.BStr)] [In] string UserName);

		// Token: 0x060003CE RID: 974
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Table2_CheckTable();

		// Token: 0x060003CF RID: 975
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Table2_TruncateData();

		// Token: 0x060003D0 RID: 976
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Table2_UpdateStatistics();

		// Token: 0x060003D1 RID: 977
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Table2_Remove();

		// Token: 0x060003D2 RID: 978
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _Table2_EnumReferencedKeys([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReferencedTableName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IncludeAllCandidates);

		// Token: 0x060003D3 RID: 979
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _Table2_EnumReferencedTables([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IncludeAllCandidates);

		// Token: 0x060003D4 RID: 980
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _Table2_EnumReferencingKeys([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReferencingTableName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IncludeAllCandidates);

		// Token: 0x060003D5 RID: 981
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _Table2_EnumReferencingTables([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IncludeAllCandidates);

		// Token: 0x060003D6 RID: 982
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _Table2_EnumDependencies([In] SQLDMO_DEPENDENCY_TYPE DependencyType = SQLDMO_DEPENDENCY_TYPE.SQLDMODep_Parents);

		// Token: 0x060003D7 RID: 983
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Table2_InsertColumn([MarshalAs(UnmanagedType.Interface)] [In] _Column NewColumn, [MarshalAs(UnmanagedType.BStr)] [In] string BeforeColumnName);

		// Token: 0x060003D8 RID: 984
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Table2_RecalcSpaceUsage();

		// Token: 0x060003D9 RID: 985
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _Table2_EnumLastStatisticsUpdates([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IndexName);

		// Token: 0x060003DA RID: 986
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Table2_Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object NewName, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x060003DB RID: 987
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Table2_DoAlterWithNoCheck();

		// Token: 0x060003DC RID: 988
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Table2_Refresh();

		// Token: 0x060003DD RID: 989
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern int _Table2_ImportData([MarshalAs(UnmanagedType.Interface)] [In] _BulkCopy Bcp);

		// Token: 0x060003DE RID: 990
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern int _Table2_ExportData([MarshalAs(UnmanagedType.Interface)] [In] _BulkCopy Bcp);

		// Token: 0x060003DF RID: 991
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Table2_RebuildIndexes([In] SQLDMO_INDEX_TYPE SortedDataType = SQLDMO_INDEX_TYPE.SQLDMOIndex_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FillFactor);

		// Token: 0x060003E0 RID: 992
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Table2_CheckIdentityValue();

		// Token: 0x060003E1 RID: 993
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Table2_CheckTableDataOnly();

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x060003E2 RID: 994
		public virtual extern bool _Table2_InAlter { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x060003E3 RID: 995
		// (set) Token: 0x060003E4 RID: 996
		public virtual extern string _Table2_FileGroup { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x060003E5 RID: 997
		// (set) Token: 0x060003E6 RID: 998
		public virtual extern string _Table2_TextFileGroup { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060003E7 RID: 999
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Table2_Deny([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string DenyeeNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object GrantGrant);

		// Token: 0x060003E8 RID: 1000
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Table2_GenerateSQL([MarshalAs(UnmanagedType.Interface)] [In] _Database pDB);

		// Token: 0x060003E9 RID: 1001
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Table2_CheckTextAllocsFast();

		// Token: 0x060003EA RID: 1002
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Table2_CheckTextAllocsFull();

		// Token: 0x060003EB RID: 1003
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Table2_UpdateStatisticsWith([In] SQLDMO_STAT_AFFECT_TYPE AffectType, [In] SQLDMO_STAT_SCAN_TYPE ScanType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScanNumber, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReCompute);

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x060003EC RID: 1004
		// (set) Token: 0x060003ED RID: 1005
		public virtual extern bool _Table2_FullTextIndex { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x060003EE RID: 1006
		// (set) Token: 0x060003EF RID: 1007
		public virtual extern string _Table2_UniqueIndexForFullText { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x060003F0 RID: 1008
		// (set) Token: 0x060003F1 RID: 1009
		public virtual extern string _Table2_FullTextCatalogName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x060003F2 RID: 1010
		// (set) Token: 0x060003F3 RID: 1011
		public virtual extern bool _Table2_FullTextIndexActive { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x060003F4 RID: 1012
		public virtual extern int _Table2_FullTextKeyColumn { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060003F5 RID: 1013
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern NameList _Table2_ListAvailableUniqueIndexesForFullText();

		// Token: 0x060003F6 RID: 1014
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Table2_FullTextIndexScript();

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x060003F7 RID: 1015
		public virtual extern bool _Table2_HasClusteredIndex { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x060003F8 RID: 1016
		public virtual extern bool _Table2_HasIndex { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x060003F9 RID: 1017
		public virtual extern bool _Table2_FakeSystemTable { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060003FA RID: 1018
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults CheckTableWithResult();

		// Token: 0x060003FB RID: 1019
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults CheckTableDataOnlyWithResult();

		// Token: 0x060003FC RID: 1020
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList ListUserColumnPermissions([MarshalAs(UnmanagedType.BStr)] [In] string UserName);

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x060003FD RID: 1021
		// (set) Token: 0x060003FE RID: 1022
		public virtual extern bool TableFullTextChangeTrackingOn { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x060003FF RID: 1023
		// (set) Token: 0x06000400 RID: 1024
		public virtual extern bool TableFullTextUpdateIndexOn { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000401 RID: 1025
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void FullTextUpdateIndex();

		// Token: 0x06000402 RID: 1026
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void FullTextPopulation([In] SQLDMO_FULLTEXT_POPULATE_TYPE Type);

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x06000403 RID: 1027
		public virtual extern SQLDMO_FULLTEXT_POPULATE_STATUS FullTextPopulateStatus { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x06000404 RID: 1028
		public virtual extern bool QuotedIdentifierStatus { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x06000405 RID: 1029
		public virtual extern bool AnsiNullsStatus { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x06000406 RID: 1030
		public virtual extern bool IsDeleted { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000407 RID: 1031
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList ListColumnPermissions();
	}
}
