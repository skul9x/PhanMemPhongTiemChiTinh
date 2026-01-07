using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000085 RID: 133
	[DefaultMember("Tables")]
	[Guid("10020306-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(4288)]
	[ComImport]
	public interface _Database : _IVSQLDMOStdObject
	{
		// Token: 0x1700016C RID: 364
		// (get) Token: 0x060002F1 RID: 753
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x060002F2 RID: 754
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x060002F3 RID: 755
		// (set) Token: 0x060002F4 RID: 756
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x060002F5 RID: 757
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x060002F6 RID: 758
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x060002F7 RID: 759
		// (set) Token: 0x060002F8 RID: 760
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x060002F9 RID: 761
		[DispId(0)]
		[IndexerName("Tables")]
		Tables Tables { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x060002FA RID: 762
		[DispId(10)]
		bool SystemObject { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x060002FB RID: 763
		[DispId(11)]
		int ID { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x060002FC RID: 764
		[DispId(12)]
		SQLDMO_DBUSERPROFILE_TYPE UserProfile { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x060002FD RID: 765
		// (set) Token: 0x060002FE RID: 766
		[DispId(13)]
		bool CreateForAttach { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x060002FF RID: 767
		[DispId(14)]
		string Owner { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x06000300 RID: 768
		[DispId(15)]
		int Version { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x06000301 RID: 769
		[DispId(16)]
		string CreateDate { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x06000302 RID: 770
		[DispId(17)]
		float DataSpaceUsage { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x06000303 RID: 771
		// (set) Token: 0x06000304 RID: 772
		[DispId(18)]
		string UserName { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x06000305 RID: 773
		[DispId(19)]
		SQLDMO_DBSTATUS_TYPE Status { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x06000306 RID: 774
		[DispId(20)]
		int Size { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x06000307 RID: 775
		[DispId(21)]
		int SpaceAvailable { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x06000308 RID: 776
		[DispId(22)]
		float IndexSpaceUsage { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x06000309 RID: 777
		[DispId(24)]
		float SpaceAvailableInMB { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x0600030A RID: 778
		[DispId(25)]
		Views Views { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x0600030B RID: 779
		[DispId(26)]
		StoredProcedures StoredProcedures { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x0600030C RID: 780
		[DispId(27)]
		Defaults Defaults { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x0600030D RID: 781
		[DispId(28)]
		Rules Rules { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x0600030E RID: 782
		[DispId(29)]
		UserDefinedDatatypes UserDefinedDatatypes { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x0600030F RID: 783
		[DispId(30)]
		Users Users { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x06000310 RID: 784
		[DispId(31)]
		Groups Groups { [DispId(31)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x06000311 RID: 785
		[DispId(32)]
		SystemDatatypes SystemDatatypes { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x06000312 RID: 786
		[DispId(35)]
		TransactionLog TransactionLog { [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x06000313 RID: 787
		[DispId(36)]
		DBOption DBOption { [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x06000314 RID: 788
		[DispId(39)]
		bool DboLogin { [DispId(39)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000315 RID: 789
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Grant([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string GranteeNames);

		// Token: 0x06000316 RID: 790
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Revoke([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string RevokeeNames);

		// Token: 0x06000317 RID: 791
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ExecuteImmediate([MarshalAs(UnmanagedType.BStr)] [In] string Command, [In] SQLDMO_EXEC_TYPE ExecType = SQLDMO_EXEC_TYPE.SQLDMOExec_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x06000318 RID: 792
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		DBObject GetObjectByName([MarshalAs(UnmanagedType.BStr)] [In] string ObjectName, [In] SQLDMO_OBJECT_TYPE ObjectType = SQLDMO_OBJECT_TYPE.SQLDMOObj_AllDatabaseObjects, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Owner);

		// Token: 0x06000319 RID: 793
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Checkpoint();

		// Token: 0x0600031A RID: 794
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string CheckTables([In] SQLDMO_DBCC_REPAIR_TYPE RepairType = SQLDMO_DBCC_REPAIR_TYPE.SQLDMORepair_None);

		// Token: 0x0600031B RID: 795
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string CheckAllocations([In] SQLDMO_DBCC_REPAIR_TYPE RepairType = SQLDMO_DBCC_REPAIR_TYPE.SQLDMORepair_None);

		// Token: 0x0600031C RID: 796
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string CheckCatalog();

		// Token: 0x0600031D RID: 797
		[DispId(111)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetMemoryUsage();

		// Token: 0x0600031E RID: 798
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults ExecuteWithResults([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x0600031F RID: 799
		[DispId(113)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SQLObjectList ListObjectPermissions([In] SQLDMO_PRIVILEGE_TYPE PrivilegeTypes = SQLDMO_PRIVILEGE_TYPE.SQLDMOPriv_AllObjectPrivs);

		// Token: 0x06000320 RID: 800
		[DispId(114)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumLocks([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Who);

		// Token: 0x06000321 RID: 801
		[DispId(116)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SQLObjectList ListObjects([In] SQLDMO_OBJECT_TYPE ObjectTypes = SQLDMO_OBJECT_TYPE.SQLDMOObj_AllDatabaseObjects, [In] SQLDMO_OBJSORT_TYPE SortBy = SQLDMO_OBJSORT_TYPE.SQLDMOObjSort_Name);

		// Token: 0x06000322 RID: 802
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumDependencies([In] SQLDMO_DEPENDENCY_TYPE DependencyType = SQLDMO_DEPENDENCY_TYPE.SQLDMODep_Parents);

		// Token: 0x06000323 RID: 803
		[DispId(118)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetOwner([MarshalAs(UnmanagedType.BStr)] [In] string LoginName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TransferAliases, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object OverrideIfAlreadyUser);

		// Token: 0x06000324 RID: 804
		[DispId(119)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SQLObjectList ListDatabasePermissions([In] SQLDMO_PRIVILEGE_TYPE PrivilegeTypes = SQLDMO_PRIVILEGE_TYPE.SQLDMOPriv_AllDatabasePrivs);

		// Token: 0x06000325 RID: 805
		[DispId(120)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();

		// Token: 0x06000326 RID: 806
		[DispId(121)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RecalcSpaceUsage();

		// Token: 0x06000327 RID: 807
		[DispId(127)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumCandidateKeys();

		// Token: 0x06000328 RID: 808
		[DispId(128)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool IsValidKeyDatatype([MarshalAs(UnmanagedType.BStr)] [In] string KeyColType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReferencingColType);

		// Token: 0x06000329 RID: 809
		[DispId(129)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		_IVSQLDMOStdObject GetDatatypeByName([MarshalAs(UnmanagedType.BStr)] [In] string TypeName);

		// Token: 0x0600032A RID: 810
		[DispId(131)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string ScriptTransfer([MarshalAs(UnmanagedType.Interface)] [In] _Transfer TransferSpec, [In] SQLDMO_XFRSCRIPTMODE_TYPE ScriptFileMode = SQLDMO_XFRSCRIPTMODE_TYPE.SQLDMOXfrFile_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x0600032B RID: 811
		[DispId(133)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Transfer([MarshalAs(UnmanagedType.Interface)] [In] _Transfer TransferSpec);

		// Token: 0x0600032C RID: 812
		[DispId(132)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CheckIdentityValues();

		// Token: 0x0600032D RID: 813
		[DispId(134)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults ExecuteWithResultsAndMessages([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length, [MarshalAs(UnmanagedType.BStr)] [Optional] out string Messages);

		// Token: 0x0600032E RID: 814
		[DispId(135)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x0600032F RID: 815
		[DispId(136)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string CheckTablesDataOnly();

		// Token: 0x06000330 RID: 816
		[DispId(137)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string CheckAllocationsDataOnly();

		// Token: 0x06000331 RID: 817
		[DispId(138)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UpdateIndexStatistics();

		// Token: 0x06000332 RID: 818
		[DispId(139)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumLoginMappings();

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x06000333 RID: 819
		[DispId(41)]
		string PrimaryFilePath { [DispId(41)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x06000334 RID: 820
		[DispId(42)]
		FileGroups FileGroups { [DispId(42)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x06000335 RID: 821
		[DispId(43)]
		DatabaseRoles DatabaseRoles { [DispId(43)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x06000336 RID: 822
		[DispId(44)]
		SQLDMO_PRIVILEGE_TYPE Permissions { [DispId(44)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x06000337 RID: 823
		[DispId(45)]
		bool Isdb_accessadmin { [DispId(45)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x06000338 RID: 824
		[DispId(46)]
		bool Isdb_datareader { [DispId(46)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x06000339 RID: 825
		[DispId(47)]
		bool Isdb_ddladmin { [DispId(47)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x0600033A RID: 826
		[DispId(48)]
		bool Isdb_denydatareader { [DispId(48)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x0600033B RID: 827
		[DispId(49)]
		bool Isdb_denydatawriter { [DispId(49)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x0600033C RID: 828
		[DispId(50)]
		bool Isdb_backupoperator { [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x0600033D RID: 829
		[DispId(51)]
		bool Isdb_owner { [DispId(51)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x0600033E RID: 830
		[DispId(52)]
		bool Isdb_securityadmin { [DispId(52)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x0600033F RID: 831
		[DispId(53)]
		bool Isdb_datawriter { [DispId(53)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000340 RID: 832
		[DispId(140)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumFiles();

		// Token: 0x06000341 RID: 833
		[DispId(141)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumFileGroups();

		// Token: 0x06000342 RID: 834
		[DispId(142)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumUsers([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Who);

		// Token: 0x06000343 RID: 835
		[DispId(143)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumNTGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Who);

		// Token: 0x06000344 RID: 836
		[DispId(144)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Deny([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string DenyeeNames);

		// Token: 0x06000345 RID: 837
		[DispId(145)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool IsUser([MarshalAs(UnmanagedType.BStr)] [In] string UserName);

		// Token: 0x06000346 RID: 838
		[DispId(146)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GenerateSQL();

		// Token: 0x06000347 RID: 839
		[DispId(147)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Shrink([In] int FreeSpaceInPercent, [In] SQLDMO_SHRINK_TYPE Truncate);

		// Token: 0x06000348 RID: 840
		[TypeLibFunc(64)]
		[DispId(148)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string CheckTextAllocsFast();

		// Token: 0x06000349 RID: 841
		[DispId(149)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string CheckTextAllocsFull();

		// Token: 0x0600034A RID: 842
		[DispId(150)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumMatchingSPs([MarshalAs(UnmanagedType.BStr)] [In] string Text, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IncludeSystemSP);

		// Token: 0x0600034B RID: 843
		[DispId(151)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EnableFullTextCatalogs();

		// Token: 0x0600034C RID: 844
		[DispId(152)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RemoveFullTextCatalogs();

		// Token: 0x0600034D RID: 845
		[DispId(153)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string FullTextIndexScript();

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x0600034E RID: 846
		[DispId(54)]
		bool IsFullTextEnabled { [DispId(54)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x0600034F RID: 847
		[DispId(55)]
		FullTextCatalogs FullTextCatalogs { [DispId(55)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000350 RID: 848
		[DispId(154)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DisableFullTextCatalogs();

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x06000351 RID: 849
		// (set) Token: 0x06000352 RID: 850
		[DispId(56)]
		SQLDMO_COMP_LEVEL_TYPE CompatibilityLevel { [DispId(56)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(56)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x06000353 RID: 851
		// (set) Token: 0x06000354 RID: 852
		[DispId(57)]
		string UseServerName { [TypeLibFunc(64)] [DispId(57)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(57)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
