using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001C7 RID: 455
	[Guid("100204C1-E260-11CF-AE68-00AA004A34D5")]
	[ClassInterface(0)]
	[TypeLibType(2)]
	[DefaultMember("Columns")]
	[ComImport]
	public class Table2Class : _Table2, Table2, _Table
	{
		// Token: 0x06002553 RID: 9555
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern Table2Class();

		// Token: 0x170012A0 RID: 4768
		// (get) Token: 0x06002554 RID: 9556
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170012A1 RID: 4769
		// (get) Token: 0x06002555 RID: 9557
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170012A2 RID: 4770
		// (get) Token: 0x06002556 RID: 9558
		// (set) Token: 0x06002557 RID: 9559
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012A3 RID: 4771
		// (get) Token: 0x06002558 RID: 9560
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170012A4 RID: 4772
		// (get) Token: 0x06002559 RID: 9561
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170012A5 RID: 4773
		// (get) Token: 0x0600255A RID: 9562
		// (set) Token: 0x0600255B RID: 9563
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170012A6 RID: 4774
		// (get) Token: 0x0600255C RID: 9564
		[DispId(0)]
		[IndexerName("Columns")]
		public virtual extern Columns Columns { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170012A7 RID: 4775
		// (get) Token: 0x0600255D RID: 9565
		[DispId(10)]
		public virtual extern int DataSpaceUsed { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170012A8 RID: 4776
		// (get) Token: 0x0600255E RID: 9566
		[DispId(11)]
		public virtual extern int IndexSpaceUsed { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170012A9 RID: 4777
		// (get) Token: 0x0600255F RID: 9567
		[DispId(12)]
		public virtual extern SQLDMO_TABLEATT_TYPE Attributes { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170012AA RID: 4778
		// (get) Token: 0x06002560 RID: 9568
		[DispId(13)]
		public virtual extern Keys Keys { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170012AB RID: 4779
		// (get) Token: 0x06002561 RID: 9569
		// (set) Token: 0x06002562 RID: 9570
		[DispId(14)]
		public virtual extern string Owner { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170012AC RID: 4780
		// (get) Token: 0x06002563 RID: 9571
		[DispId(15)]
		public virtual extern int ID { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170012AD RID: 4781
		// (get) Token: 0x06002564 RID: 9572
		[DispId(16)]
		public virtual extern string CreateDate { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170012AE RID: 4782
		// (get) Token: 0x06002565 RID: 9573
		[DispId(17)]
		public virtual extern Key PrimaryKey { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170012AF RID: 4783
		// (get) Token: 0x06002566 RID: 9574
		[DispId(18)]
		public virtual extern Indexes Indexes { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170012B0 RID: 4784
		// (get) Token: 0x06002567 RID: 9575
		[DispId(19)]
		public virtual extern Triggers Triggers { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170012B1 RID: 4785
		// (get) Token: 0x06002568 RID: 9576
		[DispId(20)]
		public virtual extern Checks Checks { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170012B2 RID: 4786
		// (get) Token: 0x06002569 RID: 9577
		[DispId(21)]
		public virtual extern _Index ClusteredIndex { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170012B3 RID: 4787
		// (get) Token: 0x0600256A RID: 9578
		[DispId(22)]
		public virtual extern bool SystemObject { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170012B4 RID: 4788
		// (get) Token: 0x0600256B RID: 9579
		[DispId(23)]
		public virtual extern int Rows { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600256C RID: 9580
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void BeginAlter();

		// Token: 0x0600256D RID: 9581
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DoAlter();

		// Token: 0x0600256E RID: 9582
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CancelAlter();

		// Token: 0x0600256F RID: 9583
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ReCompileReferences();

		// Token: 0x06002570 RID: 9584
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Grant([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string GranteeNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object GrantGrant, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AsRole);

		// Token: 0x06002571 RID: 9585
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Revoke([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string RevokeeNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object GrantGrant, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RevokeGrantOption, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AsRole);

		// Token: 0x06002572 RID: 9586
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList ListPermissions([In] SQLDMO_PRIVILEGE_TYPE PrivilegeTypes = SQLDMO_PRIVILEGE_TYPE.SQLDMOPriv_AllObjectPrivs);

		// Token: 0x06002573 RID: 9587
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList ListUserPermissions([MarshalAs(UnmanagedType.BStr)] [In] string UserName);

		// Token: 0x06002574 RID: 9588
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string CheckTable();

		// Token: 0x06002575 RID: 9589
		[DispId(111)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void TruncateData();

		// Token: 0x06002576 RID: 9590
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void UpdateStatistics();

		// Token: 0x06002577 RID: 9591
		[DispId(113)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x06002578 RID: 9592
		[DispId(115)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumReferencedKeys([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReferencedTableName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IncludeAllCandidates);

		// Token: 0x06002579 RID: 9593
		[DispId(116)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumReferencedTables([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IncludeAllCandidates);

		// Token: 0x0600257A RID: 9594
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumReferencingKeys([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReferencingTableName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IncludeAllCandidates);

		// Token: 0x0600257B RID: 9595
		[DispId(118)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumReferencingTables([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IncludeAllCandidates);

		// Token: 0x0600257C RID: 9596
		[DispId(119)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumDependencies([In] SQLDMO_DEPENDENCY_TYPE DependencyType = SQLDMO_DEPENDENCY_TYPE.SQLDMODep_Parents);

		// Token: 0x0600257D RID: 9597
		[DispId(120)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void InsertColumn([MarshalAs(UnmanagedType.Interface)] [In] _Column NewColumn, [MarshalAs(UnmanagedType.BStr)] [In] string BeforeColumnName);

		// Token: 0x0600257E RID: 9598
		[DispId(121)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RecalcSpaceUsage();

		// Token: 0x0600257F RID: 9599
		[DispId(122)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumLastStatisticsUpdates([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IndexName);

		// Token: 0x06002580 RID: 9600
		[DispId(123)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object NewName, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x06002581 RID: 9601
		[DispId(124)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DoAlterWithNoCheck();

		// Token: 0x06002582 RID: 9602
		[DispId(125)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Refresh();

		// Token: 0x06002583 RID: 9603
		[DispId(127)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern int ImportData([MarshalAs(UnmanagedType.Interface)] [In] _BulkCopy Bcp);

		// Token: 0x06002584 RID: 9604
		[DispId(128)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern int ExportData([MarshalAs(UnmanagedType.Interface)] [In] _BulkCopy Bcp);

		// Token: 0x06002585 RID: 9605
		[DispId(129)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RebuildIndexes([In] SQLDMO_INDEX_TYPE SortedDataType = SQLDMO_INDEX_TYPE.SQLDMOIndex_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FillFactor);

		// Token: 0x06002586 RID: 9606
		[DispId(130)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CheckIdentityValue();

		// Token: 0x06002587 RID: 9607
		[DispId(131)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string CheckTableDataOnly();

		// Token: 0x170012B5 RID: 4789
		// (get) Token: 0x06002588 RID: 9608
		[DispId(24)]
		public virtual extern bool InAlter { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170012B6 RID: 4790
		// (get) Token: 0x06002589 RID: 9609
		// (set) Token: 0x0600258A RID: 9610
		[DispId(25)]
		public virtual extern string FileGroup { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170012B7 RID: 4791
		// (get) Token: 0x0600258B RID: 9611
		// (set) Token: 0x0600258C RID: 9612
		[DispId(26)]
		public virtual extern string TextFileGroup { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x0600258D RID: 9613
		[DispId(132)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Deny([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string DenyeeNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object GrantGrant);

		// Token: 0x0600258E RID: 9614
		[DispId(133)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string GenerateSQL([MarshalAs(UnmanagedType.Interface)] [In] _Database pDB);

		// Token: 0x0600258F RID: 9615
		[TypeLibFunc(64)]
		[DispId(134)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string CheckTextAllocsFast();

		// Token: 0x06002590 RID: 9616
		[TypeLibFunc(64)]
		[DispId(135)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string CheckTextAllocsFull();

		// Token: 0x06002591 RID: 9617
		[DispId(136)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void UpdateStatisticsWith([In] SQLDMO_STAT_AFFECT_TYPE AffectType, [In] SQLDMO_STAT_SCAN_TYPE ScanType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScanNumber, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReCompute);

		// Token: 0x170012B8 RID: 4792
		// (get) Token: 0x06002592 RID: 9618
		// (set) Token: 0x06002593 RID: 9619
		[DispId(27)]
		public virtual extern bool FullTextIndex { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012B9 RID: 4793
		// (get) Token: 0x06002594 RID: 9620
		// (set) Token: 0x06002595 RID: 9621
		[DispId(28)]
		public virtual extern string UniqueIndexForFullText { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170012BA RID: 4794
		// (get) Token: 0x06002596 RID: 9622
		// (set) Token: 0x06002597 RID: 9623
		[DispId(29)]
		public virtual extern string FullTextCatalogName { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170012BB RID: 4795
		// (get) Token: 0x06002598 RID: 9624
		// (set) Token: 0x06002599 RID: 9625
		[DispId(30)]
		public virtual extern bool FullTextIndexActive { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012BC RID: 4796
		// (get) Token: 0x0600259A RID: 9626
		[DispId(31)]
		public virtual extern int FullTextKeyColumn { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600259B RID: 9627
		[DispId(137)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern NameList ListAvailableUniqueIndexesForFullText();

		// Token: 0x0600259C RID: 9628
		[DispId(138)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string FullTextIndexScript();

		// Token: 0x170012BD RID: 4797
		// (get) Token: 0x0600259D RID: 9629
		[DispId(32)]
		public virtual extern bool HasClusteredIndex { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170012BE RID: 4798
		// (get) Token: 0x0600259E RID: 9630
		[DispId(33)]
		public virtual extern bool HasIndex { [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170012BF RID: 4799
		// (get) Token: 0x0600259F RID: 9631
		[DispId(34)]
		public virtual extern bool FakeSystemTable { [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060025A0 RID: 9632
		[DispId(139)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults CheckTableWithResult();

		// Token: 0x060025A1 RID: 9633
		[DispId(140)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults CheckTableDataOnlyWithResult();

		// Token: 0x060025A2 RID: 9634
		[DispId(141)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList ListUserColumnPermissions([MarshalAs(UnmanagedType.BStr)] [In] string UserName);

		// Token: 0x170012C0 RID: 4800
		// (get) Token: 0x060025A3 RID: 9635
		// (set) Token: 0x060025A4 RID: 9636
		[DispId(35)]
		public virtual extern bool TableFullTextChangeTrackingOn { [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012C1 RID: 4801
		// (get) Token: 0x060025A5 RID: 9637
		// (set) Token: 0x060025A6 RID: 9638
		[DispId(36)]
		public virtual extern bool TableFullTextUpdateIndexOn { [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060025A7 RID: 9639
		[DispId(144)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void FullTextUpdateIndex();

		// Token: 0x060025A8 RID: 9640
		[DispId(145)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void FullTextPopulation([In] SQLDMO_FULLTEXT_POPULATE_TYPE Type);

		// Token: 0x170012C2 RID: 4802
		// (get) Token: 0x060025A9 RID: 9641
		[DispId(37)]
		public virtual extern SQLDMO_FULLTEXT_POPULATE_STATUS FullTextPopulateStatus { [DispId(37)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170012C3 RID: 4803
		// (get) Token: 0x060025AA RID: 9642
		[DispId(38)]
		public virtual extern bool QuotedIdentifierStatus { [DispId(38)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170012C4 RID: 4804
		// (get) Token: 0x060025AB RID: 9643
		[DispId(39)]
		public virtual extern bool AnsiNullsStatus { [DispId(39)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170012C5 RID: 4805
		// (get) Token: 0x060025AC RID: 9644
		[DispId(40)]
		public virtual extern bool IsDeleted { [DispId(40)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060025AD RID: 9645
		[DispId(142)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList ListColumnPermissions();

		// Token: 0x170012C6 RID: 4806
		// (get) Token: 0x060025AE RID: 9646
		public virtual extern Application _Table_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170012C7 RID: 4807
		// (get) Token: 0x060025AF RID: 9647
		public virtual extern _IVSQLDMOStdObject _Table_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170012C8 RID: 4808
		// (get) Token: 0x060025B0 RID: 9648
		// (set) Token: 0x060025B1 RID: 9649
		public virtual extern int _Table_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012C9 RID: 4809
		// (get) Token: 0x060025B2 RID: 9650
		public virtual extern SQLDMO_OBJECT_TYPE _Table_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170012CA RID: 4810
		// (get) Token: 0x060025B3 RID: 9651
		public virtual extern Properties _Table_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170012CB RID: 4811
		// (get) Token: 0x060025B4 RID: 9652
		// (set) Token: 0x060025B5 RID: 9653
		public virtual extern string _Table_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170012CC RID: 4812
		// (get) Token: 0x060025B6 RID: 9654
		public virtual extern Columns _Table_Columns { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170012CD RID: 4813
		// (get) Token: 0x060025B7 RID: 9655
		public virtual extern int _Table_DataSpaceUsed { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170012CE RID: 4814
		// (get) Token: 0x060025B8 RID: 9656
		public virtual extern int _Table_IndexSpaceUsed { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170012CF RID: 4815
		// (get) Token: 0x060025B9 RID: 9657
		public virtual extern SQLDMO_TABLEATT_TYPE _Table_Attributes { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170012D0 RID: 4816
		// (get) Token: 0x060025BA RID: 9658
		public virtual extern Keys _Table_Keys { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170012D1 RID: 4817
		// (get) Token: 0x060025BB RID: 9659
		// (set) Token: 0x060025BC RID: 9660
		public virtual extern string _Table_Owner { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170012D2 RID: 4818
		// (get) Token: 0x060025BD RID: 9661
		public virtual extern int _Table_ID { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170012D3 RID: 4819
		// (get) Token: 0x060025BE RID: 9662
		public virtual extern string _Table_CreateDate { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170012D4 RID: 4820
		// (get) Token: 0x060025BF RID: 9663
		public virtual extern Key _Table_PrimaryKey { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170012D5 RID: 4821
		// (get) Token: 0x060025C0 RID: 9664
		public virtual extern Indexes _Table_Indexes { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170012D6 RID: 4822
		// (get) Token: 0x060025C1 RID: 9665
		public virtual extern Triggers _Table_Triggers { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170012D7 RID: 4823
		// (get) Token: 0x060025C2 RID: 9666
		public virtual extern Checks _Table_Checks { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170012D8 RID: 4824
		// (get) Token: 0x060025C3 RID: 9667
		public virtual extern _Index _Table_ClusteredIndex { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170012D9 RID: 4825
		// (get) Token: 0x060025C4 RID: 9668
		public virtual extern bool _Table_SystemObject { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170012DA RID: 4826
		// (get) Token: 0x060025C5 RID: 9669
		public virtual extern int _Table_Rows { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060025C6 RID: 9670
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Table_BeginAlter();

		// Token: 0x060025C7 RID: 9671
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Table_DoAlter();

		// Token: 0x060025C8 RID: 9672
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Table_CancelAlter();

		// Token: 0x060025C9 RID: 9673
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Table_ReCompileReferences();

		// Token: 0x060025CA RID: 9674
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Table_Grant([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string GranteeNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object GrantGrant, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AsRole);

		// Token: 0x060025CB RID: 9675
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Table_Revoke([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string RevokeeNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object GrantGrant, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RevokeGrantOption, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AsRole);

		// Token: 0x060025CC RID: 9676
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList _Table_ListPermissions([In] SQLDMO_PRIVILEGE_TYPE PrivilegeTypes = SQLDMO_PRIVILEGE_TYPE.SQLDMOPriv_AllObjectPrivs);

		// Token: 0x060025CD RID: 9677
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList _Table_ListUserPermissions([MarshalAs(UnmanagedType.BStr)] [In] string UserName);

		// Token: 0x060025CE RID: 9678
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Table_CheckTable();

		// Token: 0x060025CF RID: 9679
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Table_TruncateData();

		// Token: 0x060025D0 RID: 9680
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Table_UpdateStatistics();

		// Token: 0x060025D1 RID: 9681
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Table_Remove();

		// Token: 0x060025D2 RID: 9682
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _Table_EnumReferencedKeys([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReferencedTableName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IncludeAllCandidates);

		// Token: 0x060025D3 RID: 9683
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _Table_EnumReferencedTables([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IncludeAllCandidates);

		// Token: 0x060025D4 RID: 9684
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _Table_EnumReferencingKeys([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReferencingTableName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IncludeAllCandidates);

		// Token: 0x060025D5 RID: 9685
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _Table_EnumReferencingTables([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IncludeAllCandidates);

		// Token: 0x060025D6 RID: 9686
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _Table_EnumDependencies([In] SQLDMO_DEPENDENCY_TYPE DependencyType = SQLDMO_DEPENDENCY_TYPE.SQLDMODep_Parents);

		// Token: 0x060025D7 RID: 9687
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Table_InsertColumn([MarshalAs(UnmanagedType.Interface)] [In] _Column NewColumn, [MarshalAs(UnmanagedType.BStr)] [In] string BeforeColumnName);

		// Token: 0x060025D8 RID: 9688
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Table_RecalcSpaceUsage();

		// Token: 0x060025D9 RID: 9689
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _Table_EnumLastStatisticsUpdates([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IndexName);

		// Token: 0x060025DA RID: 9690
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Table_Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object NewName, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x060025DB RID: 9691
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Table_DoAlterWithNoCheck();

		// Token: 0x060025DC RID: 9692
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Table_Refresh();

		// Token: 0x060025DD RID: 9693
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern int _Table_ImportData([MarshalAs(UnmanagedType.Interface)] [In] _BulkCopy Bcp);

		// Token: 0x060025DE RID: 9694
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern int _Table_ExportData([MarshalAs(UnmanagedType.Interface)] [In] _BulkCopy Bcp);

		// Token: 0x060025DF RID: 9695
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Table_RebuildIndexes([In] SQLDMO_INDEX_TYPE SortedDataType = SQLDMO_INDEX_TYPE.SQLDMOIndex_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FillFactor);

		// Token: 0x060025E0 RID: 9696
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Table_CheckIdentityValue();

		// Token: 0x060025E1 RID: 9697
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Table_CheckTableDataOnly();

		// Token: 0x170012DB RID: 4827
		// (get) Token: 0x060025E2 RID: 9698
		public virtual extern bool _Table_InAlter { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170012DC RID: 4828
		// (get) Token: 0x060025E3 RID: 9699
		// (set) Token: 0x060025E4 RID: 9700
		public virtual extern string _Table_FileGroup { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170012DD RID: 4829
		// (get) Token: 0x060025E5 RID: 9701
		// (set) Token: 0x060025E6 RID: 9702
		public virtual extern string _Table_TextFileGroup { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060025E7 RID: 9703
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Table_Deny([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string DenyeeNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object GrantGrant);

		// Token: 0x060025E8 RID: 9704
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Table_GenerateSQL([MarshalAs(UnmanagedType.Interface)] [In] _Database pDB);

		// Token: 0x060025E9 RID: 9705
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Table_CheckTextAllocsFast();

		// Token: 0x060025EA RID: 9706
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Table_CheckTextAllocsFull();

		// Token: 0x060025EB RID: 9707
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Table_UpdateStatisticsWith([In] SQLDMO_STAT_AFFECT_TYPE AffectType, [In] SQLDMO_STAT_SCAN_TYPE ScanType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScanNumber, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReCompute);

		// Token: 0x170012DE RID: 4830
		// (get) Token: 0x060025EC RID: 9708
		// (set) Token: 0x060025ED RID: 9709
		public virtual extern bool _Table_FullTextIndex { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012DF RID: 4831
		// (get) Token: 0x060025EE RID: 9710
		// (set) Token: 0x060025EF RID: 9711
		public virtual extern string _Table_UniqueIndexForFullText { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170012E0 RID: 4832
		// (get) Token: 0x060025F0 RID: 9712
		// (set) Token: 0x060025F1 RID: 9713
		public virtual extern string _Table_FullTextCatalogName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170012E1 RID: 4833
		// (get) Token: 0x060025F2 RID: 9714
		// (set) Token: 0x060025F3 RID: 9715
		public virtual extern bool _Table_FullTextIndexActive { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012E2 RID: 4834
		// (get) Token: 0x060025F4 RID: 9716
		public virtual extern int _Table_FullTextKeyColumn { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060025F5 RID: 9717
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern NameList _Table_ListAvailableUniqueIndexesForFullText();

		// Token: 0x060025F6 RID: 9718
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Table_FullTextIndexScript();

		// Token: 0x170012E3 RID: 4835
		// (get) Token: 0x060025F7 RID: 9719
		public virtual extern bool _Table_HasClusteredIndex { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170012E4 RID: 4836
		// (get) Token: 0x060025F8 RID: 9720
		public virtual extern bool _Table_HasIndex { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170012E5 RID: 4837
		// (get) Token: 0x060025F9 RID: 9721
		public virtual extern bool _Table_FakeSystemTable { [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
