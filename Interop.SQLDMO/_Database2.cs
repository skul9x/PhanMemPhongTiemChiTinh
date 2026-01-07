using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000F8 RID: 248
	[Guid("10020316-E260-11CF-AE68-00AA004A34D5")]
	[DefaultMember("Tables")]
	[TypeLibType(4288)]
	[ComImport]
	public interface _Database2 : _Database
	{
		// Token: 0x1700074D RID: 1869
		// (get) Token: 0x06000ECE RID: 3790
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700074E RID: 1870
		// (get) Token: 0x06000ECF RID: 3791
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700074F RID: 1871
		// (get) Token: 0x06000ED0 RID: 3792
		// (set) Token: 0x06000ED1 RID: 3793
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000750 RID: 1872
		// (get) Token: 0x06000ED2 RID: 3794
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000751 RID: 1873
		// (get) Token: 0x06000ED3 RID: 3795
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000752 RID: 1874
		// (get) Token: 0x06000ED4 RID: 3796
		// (set) Token: 0x06000ED5 RID: 3797
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000753 RID: 1875
		// (get) Token: 0x06000ED6 RID: 3798
		[DispId(0)]
		[IndexerName("Tables")]
		Tables Tables { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000754 RID: 1876
		// (get) Token: 0x06000ED7 RID: 3799
		[DispId(10)]
		bool SystemObject { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000755 RID: 1877
		// (get) Token: 0x06000ED8 RID: 3800
		[DispId(11)]
		int ID { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000756 RID: 1878
		// (get) Token: 0x06000ED9 RID: 3801
		[DispId(12)]
		SQLDMO_DBUSERPROFILE_TYPE UserProfile { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000757 RID: 1879
		// (get) Token: 0x06000EDA RID: 3802
		// (set) Token: 0x06000EDB RID: 3803
		[DispId(13)]
		bool CreateForAttach { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000758 RID: 1880
		// (get) Token: 0x06000EDC RID: 3804
		[DispId(14)]
		string Owner { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000759 RID: 1881
		// (get) Token: 0x06000EDD RID: 3805
		[DispId(15)]
		int Version { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700075A RID: 1882
		// (get) Token: 0x06000EDE RID: 3806
		[DispId(16)]
		string CreateDate { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700075B RID: 1883
		// (get) Token: 0x06000EDF RID: 3807
		[DispId(17)]
		float DataSpaceUsage { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700075C RID: 1884
		// (get) Token: 0x06000EE0 RID: 3808
		// (set) Token: 0x06000EE1 RID: 3809
		[DispId(18)]
		string UserName { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700075D RID: 1885
		// (get) Token: 0x06000EE2 RID: 3810
		[DispId(19)]
		SQLDMO_DBSTATUS_TYPE Status { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700075E RID: 1886
		// (get) Token: 0x06000EE3 RID: 3811
		[DispId(20)]
		int Size { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700075F RID: 1887
		// (get) Token: 0x06000EE4 RID: 3812
		[DispId(21)]
		int SpaceAvailable { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000760 RID: 1888
		// (get) Token: 0x06000EE5 RID: 3813
		[DispId(22)]
		float IndexSpaceUsage { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000761 RID: 1889
		// (get) Token: 0x06000EE6 RID: 3814
		[DispId(24)]
		float SpaceAvailableInMB { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000762 RID: 1890
		// (get) Token: 0x06000EE7 RID: 3815
		[DispId(25)]
		Views Views { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000763 RID: 1891
		// (get) Token: 0x06000EE8 RID: 3816
		[DispId(26)]
		StoredProcedures StoredProcedures { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000764 RID: 1892
		// (get) Token: 0x06000EE9 RID: 3817
		[DispId(27)]
		Defaults Defaults { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000765 RID: 1893
		// (get) Token: 0x06000EEA RID: 3818
		[DispId(28)]
		Rules Rules { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000766 RID: 1894
		// (get) Token: 0x06000EEB RID: 3819
		[DispId(29)]
		UserDefinedDatatypes UserDefinedDatatypes { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000767 RID: 1895
		// (get) Token: 0x06000EEC RID: 3820
		[DispId(30)]
		Users Users { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000768 RID: 1896
		// (get) Token: 0x06000EED RID: 3821
		[DispId(31)]
		Groups Groups { [DispId(31)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000769 RID: 1897
		// (get) Token: 0x06000EEE RID: 3822
		[DispId(32)]
		SystemDatatypes SystemDatatypes { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700076A RID: 1898
		// (get) Token: 0x06000EEF RID: 3823
		[DispId(35)]
		TransactionLog TransactionLog { [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700076B RID: 1899
		// (get) Token: 0x06000EF0 RID: 3824
		[DispId(36)]
		DBOption DBOption { [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700076C RID: 1900
		// (get) Token: 0x06000EF1 RID: 3825
		[DispId(39)]
		bool DboLogin { [DispId(39)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000EF2 RID: 3826
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Grant([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string GranteeNames);

		// Token: 0x06000EF3 RID: 3827
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Revoke([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string RevokeeNames);

		// Token: 0x06000EF4 RID: 3828
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ExecuteImmediate([MarshalAs(UnmanagedType.BStr)] [In] string Command, [In] SQLDMO_EXEC_TYPE ExecType = SQLDMO_EXEC_TYPE.SQLDMOExec_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x06000EF5 RID: 3829
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		DBObject GetObjectByName([MarshalAs(UnmanagedType.BStr)] [In] string ObjectName, [In] SQLDMO_OBJECT_TYPE ObjectType = SQLDMO_OBJECT_TYPE.SQLDMOObj_AllDatabaseObjects, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Owner);

		// Token: 0x06000EF6 RID: 3830
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Checkpoint();

		// Token: 0x06000EF7 RID: 3831
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string CheckTables([In] SQLDMO_DBCC_REPAIR_TYPE RepairType = SQLDMO_DBCC_REPAIR_TYPE.SQLDMORepair_None);

		// Token: 0x06000EF8 RID: 3832
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string CheckAllocations([In] SQLDMO_DBCC_REPAIR_TYPE RepairType = SQLDMO_DBCC_REPAIR_TYPE.SQLDMORepair_None);

		// Token: 0x06000EF9 RID: 3833
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string CheckCatalog();

		// Token: 0x06000EFA RID: 3834
		[DispId(111)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetMemoryUsage();

		// Token: 0x06000EFB RID: 3835
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults ExecuteWithResults([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x06000EFC RID: 3836
		[DispId(113)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SQLObjectList ListObjectPermissions([In] SQLDMO_PRIVILEGE_TYPE PrivilegeTypes = SQLDMO_PRIVILEGE_TYPE.SQLDMOPriv_AllObjectPrivs);

		// Token: 0x06000EFD RID: 3837
		[DispId(114)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumLocks([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Who);

		// Token: 0x06000EFE RID: 3838
		[DispId(116)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SQLObjectList ListObjects([In] SQLDMO_OBJECT_TYPE ObjectTypes = SQLDMO_OBJECT_TYPE.SQLDMOObj_AllDatabaseObjects, [In] SQLDMO_OBJSORT_TYPE SortBy = SQLDMO_OBJSORT_TYPE.SQLDMOObjSort_Name);

		// Token: 0x06000EFF RID: 3839
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumDependencies([In] SQLDMO_DEPENDENCY_TYPE DependencyType = SQLDMO_DEPENDENCY_TYPE.SQLDMODep_Parents);

		// Token: 0x06000F00 RID: 3840
		[DispId(118)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetOwner([MarshalAs(UnmanagedType.BStr)] [In] string LoginName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TransferAliases, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object OverrideIfAlreadyUser);

		// Token: 0x06000F01 RID: 3841
		[DispId(119)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SQLObjectList ListDatabasePermissions([In] SQLDMO_PRIVILEGE_TYPE PrivilegeTypes = SQLDMO_PRIVILEGE_TYPE.SQLDMOPriv_AllDatabasePrivs);

		// Token: 0x06000F02 RID: 3842
		[DispId(120)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();

		// Token: 0x06000F03 RID: 3843
		[DispId(121)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RecalcSpaceUsage();

		// Token: 0x06000F04 RID: 3844
		[DispId(127)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumCandidateKeys();

		// Token: 0x06000F05 RID: 3845
		[DispId(128)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool IsValidKeyDatatype([MarshalAs(UnmanagedType.BStr)] [In] string KeyColType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReferencingColType);

		// Token: 0x06000F06 RID: 3846
		[DispId(129)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		_IVSQLDMOStdObject GetDatatypeByName([MarshalAs(UnmanagedType.BStr)] [In] string TypeName);

		// Token: 0x06000F07 RID: 3847
		[DispId(131)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string ScriptTransfer([MarshalAs(UnmanagedType.Interface)] [In] _Transfer TransferSpec, [In] SQLDMO_XFRSCRIPTMODE_TYPE ScriptFileMode = SQLDMO_XFRSCRIPTMODE_TYPE.SQLDMOXfrFile_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x06000F08 RID: 3848
		[DispId(133)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Transfer([MarshalAs(UnmanagedType.Interface)] [In] _Transfer TransferSpec);

		// Token: 0x06000F09 RID: 3849
		[DispId(132)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CheckIdentityValues();

		// Token: 0x06000F0A RID: 3850
		[DispId(134)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults ExecuteWithResultsAndMessages([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length, [MarshalAs(UnmanagedType.BStr)] [Optional] out string Messages);

		// Token: 0x06000F0B RID: 3851
		[DispId(135)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x06000F0C RID: 3852
		[DispId(136)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string CheckTablesDataOnly();

		// Token: 0x06000F0D RID: 3853
		[DispId(137)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string CheckAllocationsDataOnly();

		// Token: 0x06000F0E RID: 3854
		[DispId(138)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UpdateIndexStatistics();

		// Token: 0x06000F0F RID: 3855
		[DispId(139)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumLoginMappings();

		// Token: 0x1700076D RID: 1901
		// (get) Token: 0x06000F10 RID: 3856
		[DispId(41)]
		string PrimaryFilePath { [DispId(41)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700076E RID: 1902
		// (get) Token: 0x06000F11 RID: 3857
		[DispId(42)]
		FileGroups FileGroups { [DispId(42)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700076F RID: 1903
		// (get) Token: 0x06000F12 RID: 3858
		[DispId(43)]
		DatabaseRoles DatabaseRoles { [DispId(43)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000770 RID: 1904
		// (get) Token: 0x06000F13 RID: 3859
		[DispId(44)]
		SQLDMO_PRIVILEGE_TYPE Permissions { [DispId(44)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000771 RID: 1905
		// (get) Token: 0x06000F14 RID: 3860
		[DispId(45)]
		bool Isdb_accessadmin { [DispId(45)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000772 RID: 1906
		// (get) Token: 0x06000F15 RID: 3861
		[DispId(46)]
		bool Isdb_datareader { [DispId(46)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000773 RID: 1907
		// (get) Token: 0x06000F16 RID: 3862
		[DispId(47)]
		bool Isdb_ddladmin { [DispId(47)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000774 RID: 1908
		// (get) Token: 0x06000F17 RID: 3863
		[DispId(48)]
		bool Isdb_denydatareader { [DispId(48)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000775 RID: 1909
		// (get) Token: 0x06000F18 RID: 3864
		[DispId(49)]
		bool Isdb_denydatawriter { [DispId(49)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000776 RID: 1910
		// (get) Token: 0x06000F19 RID: 3865
		[DispId(50)]
		bool Isdb_backupoperator { [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000777 RID: 1911
		// (get) Token: 0x06000F1A RID: 3866
		[DispId(51)]
		bool Isdb_owner { [DispId(51)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000778 RID: 1912
		// (get) Token: 0x06000F1B RID: 3867
		[DispId(52)]
		bool Isdb_securityadmin { [DispId(52)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000779 RID: 1913
		// (get) Token: 0x06000F1C RID: 3868
		[DispId(53)]
		bool Isdb_datawriter { [DispId(53)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000F1D RID: 3869
		[DispId(140)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumFiles();

		// Token: 0x06000F1E RID: 3870
		[DispId(141)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumFileGroups();

		// Token: 0x06000F1F RID: 3871
		[DispId(142)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumUsers([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Who);

		// Token: 0x06000F20 RID: 3872
		[DispId(143)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumNTGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Who);

		// Token: 0x06000F21 RID: 3873
		[DispId(144)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Deny([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string DenyeeNames);

		// Token: 0x06000F22 RID: 3874
		[DispId(145)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool IsUser([MarshalAs(UnmanagedType.BStr)] [In] string UserName);

		// Token: 0x06000F23 RID: 3875
		[DispId(146)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GenerateSQL();

		// Token: 0x06000F24 RID: 3876
		[DispId(147)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Shrink([In] int FreeSpaceInPercent, [In] SQLDMO_SHRINK_TYPE Truncate);

		// Token: 0x06000F25 RID: 3877
		[TypeLibFunc(64)]
		[DispId(148)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string CheckTextAllocsFast();

		// Token: 0x06000F26 RID: 3878
		[TypeLibFunc(64)]
		[DispId(149)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string CheckTextAllocsFull();

		// Token: 0x06000F27 RID: 3879
		[DispId(150)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumMatchingSPs([MarshalAs(UnmanagedType.BStr)] [In] string Text, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IncludeSystemSP);

		// Token: 0x06000F28 RID: 3880
		[DispId(151)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EnableFullTextCatalogs();

		// Token: 0x06000F29 RID: 3881
		[DispId(152)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RemoveFullTextCatalogs();

		// Token: 0x06000F2A RID: 3882
		[DispId(153)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string FullTextIndexScript();

		// Token: 0x1700077A RID: 1914
		// (get) Token: 0x06000F2B RID: 3883
		[DispId(54)]
		bool IsFullTextEnabled { [DispId(54)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700077B RID: 1915
		// (get) Token: 0x06000F2C RID: 3884
		[DispId(55)]
		FullTextCatalogs FullTextCatalogs { [DispId(55)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000F2D RID: 3885
		[DispId(154)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DisableFullTextCatalogs();

		// Token: 0x1700077C RID: 1916
		// (get) Token: 0x06000F2E RID: 3886
		// (set) Token: 0x06000F2F RID: 3887
		[DispId(56)]
		SQLDMO_COMP_LEVEL_TYPE CompatibilityLevel { [DispId(56)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(56)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700077D RID: 1917
		// (get) Token: 0x06000F30 RID: 3888
		// (set) Token: 0x06000F31 RID: 3889
		[DispId(57)]
		string UseServerName { [DispId(57)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(57)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06000F32 RID: 3890
		[DispId(155)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults CheckTablesWithResult([In] SQLDMO_DBCC_REPAIR_TYPE RepairType = SQLDMO_DBCC_REPAIR_TYPE.SQLDMORepair_None);

		// Token: 0x06000F33 RID: 3891
		[DispId(156)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults CheckAllocationsWithResult([In] SQLDMO_DBCC_REPAIR_TYPE RepairType = SQLDMO_DBCC_REPAIR_TYPE.SQLDMORepair_None);

		// Token: 0x06000F34 RID: 3892
		[DispId(157)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults CheckCatalogWithResult();

		// Token: 0x06000F35 RID: 3893
		[DispId(158)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults CheckTablesDataOnlyWithResult();

		// Token: 0x06000F36 RID: 3894
		[DispId(159)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults CheckAllocationsDataOnlyWithResult();

		// Token: 0x1700077E RID: 1918
		// (get) Token: 0x06000F37 RID: 3895
		// (set) Token: 0x06000F38 RID: 3896
		[DispId(58)]
		string CurrentCompatibility { [DispId(58)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(58)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700077F RID: 1919
		// (get) Token: 0x06000F39 RID: 3897
		[DispId(59)]
		UserDefinedFunctions UserDefinedFunctions { [DispId(59)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000780 RID: 1920
		// (get) Token: 0x06000F3A RID: 3898
		// (set) Token: 0x06000F3B RID: 3899
		[DispId(60)]
		string Collation { [DispId(60)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(60)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000781 RID: 1921
		// (get) Token: 0x06000F3C RID: 3900
		[DispId(63)]
		float SizeInKB { [DispId(63)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000F3D RID: 3901
		[DispId(160)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults ExecuteWithResultsAndMessages2([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.BStr)] out string Messages, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x06000F3E RID: 3902
		[DispId(161)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CheckRuleSyntax([MarshalAs(UnmanagedType.Interface)] [In] _Rule Rule);

		// Token: 0x06000F3F RID: 3903
		[DispId(162)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CheckDefaultSyntax([MarshalAs(UnmanagedType.Interface)] [In] _Default Default);

		// Token: 0x17000782 RID: 1922
		// (get) Token: 0x06000F40 RID: 3904
		[DispId(64)]
		bool IsDeleted { [DispId(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000F41 RID: 3905
		[DispId(163)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool IsObjectDeleted([In] SQLDMO_OBJECT_TYPE ObjectType, [MarshalAs(UnmanagedType.BStr)] [In] string ObjectName, [MarshalAs(UnmanagedType.BStr)] [In] string ObjectOwner = "0");
	}
}
