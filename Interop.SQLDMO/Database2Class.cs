using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001C5 RID: 453
	[TypeLibType(2)]
	[DefaultMember("Tables")]
	[Guid("100203C1-E260-11CF-AE68-00AA004A34D5")]
	[ClassInterface(0)]
	[ComImport]
	public class Database2Class : _Database2, Database2, _Database
	{
		// Token: 0x0600247A RID: 9338
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern Database2Class();

		// Token: 0x17001239 RID: 4665
		// (get) Token: 0x0600247B RID: 9339
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700123A RID: 4666
		// (get) Token: 0x0600247C RID: 9340
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700123B RID: 4667
		// (get) Token: 0x0600247D RID: 9341
		// (set) Token: 0x0600247E RID: 9342
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700123C RID: 4668
		// (get) Token: 0x0600247F RID: 9343
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700123D RID: 4669
		// (get) Token: 0x06002480 RID: 9344
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700123E RID: 4670
		// (get) Token: 0x06002481 RID: 9345
		// (set) Token: 0x06002482 RID: 9346
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700123F RID: 4671
		// (get) Token: 0x06002483 RID: 9347
		[DispId(0)]
		[IndexerName("Tables")]
		public virtual extern Tables Tables { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001240 RID: 4672
		// (get) Token: 0x06002484 RID: 9348
		[DispId(10)]
		public virtual extern bool SystemObject { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001241 RID: 4673
		// (get) Token: 0x06002485 RID: 9349
		[DispId(11)]
		public virtual extern int ID { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001242 RID: 4674
		// (get) Token: 0x06002486 RID: 9350
		[DispId(12)]
		public virtual extern SQLDMO_DBUSERPROFILE_TYPE UserProfile { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001243 RID: 4675
		// (get) Token: 0x06002487 RID: 9351
		// (set) Token: 0x06002488 RID: 9352
		[DispId(13)]
		public virtual extern bool CreateForAttach { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001244 RID: 4676
		// (get) Token: 0x06002489 RID: 9353
		[DispId(14)]
		public virtual extern string Owner { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001245 RID: 4677
		// (get) Token: 0x0600248A RID: 9354
		[DispId(15)]
		public virtual extern int Version { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001246 RID: 4678
		// (get) Token: 0x0600248B RID: 9355
		[DispId(16)]
		public virtual extern string CreateDate { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001247 RID: 4679
		// (get) Token: 0x0600248C RID: 9356
		[DispId(17)]
		public virtual extern float DataSpaceUsage { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001248 RID: 4680
		// (get) Token: 0x0600248D RID: 9357
		// (set) Token: 0x0600248E RID: 9358
		[DispId(18)]
		public virtual extern string UserName { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001249 RID: 4681
		// (get) Token: 0x0600248F RID: 9359
		[DispId(19)]
		public virtual extern SQLDMO_DBSTATUS_TYPE Status { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700124A RID: 4682
		// (get) Token: 0x06002490 RID: 9360
		[DispId(20)]
		public virtual extern int Size { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700124B RID: 4683
		// (get) Token: 0x06002491 RID: 9361
		[DispId(21)]
		public virtual extern int SpaceAvailable { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700124C RID: 4684
		// (get) Token: 0x06002492 RID: 9362
		[DispId(22)]
		public virtual extern float IndexSpaceUsage { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700124D RID: 4685
		// (get) Token: 0x06002493 RID: 9363
		[DispId(24)]
		public virtual extern float SpaceAvailableInMB { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700124E RID: 4686
		// (get) Token: 0x06002494 RID: 9364
		[DispId(25)]
		public virtual extern Views Views { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700124F RID: 4687
		// (get) Token: 0x06002495 RID: 9365
		[DispId(26)]
		public virtual extern StoredProcedures StoredProcedures { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001250 RID: 4688
		// (get) Token: 0x06002496 RID: 9366
		[DispId(27)]
		public virtual extern Defaults Defaults { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001251 RID: 4689
		// (get) Token: 0x06002497 RID: 9367
		[DispId(28)]
		public virtual extern Rules Rules { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001252 RID: 4690
		// (get) Token: 0x06002498 RID: 9368
		[DispId(29)]
		public virtual extern UserDefinedDatatypes UserDefinedDatatypes { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001253 RID: 4691
		// (get) Token: 0x06002499 RID: 9369
		[DispId(30)]
		public virtual extern Users Users { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001254 RID: 4692
		// (get) Token: 0x0600249A RID: 9370
		[DispId(31)]
		public virtual extern Groups Groups { [TypeLibFunc(64)] [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001255 RID: 4693
		// (get) Token: 0x0600249B RID: 9371
		[DispId(32)]
		public virtual extern SystemDatatypes SystemDatatypes { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001256 RID: 4694
		// (get) Token: 0x0600249C RID: 9372
		[DispId(35)]
		public virtual extern TransactionLog TransactionLog { [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001257 RID: 4695
		// (get) Token: 0x0600249D RID: 9373
		[DispId(36)]
		public virtual extern DBOption DBOption { [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001258 RID: 4696
		// (get) Token: 0x0600249E RID: 9374
		[DispId(39)]
		public virtual extern bool DboLogin { [DispId(39)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600249F RID: 9375
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Grant([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string GranteeNames);

		// Token: 0x060024A0 RID: 9376
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Revoke([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string RevokeeNames);

		// Token: 0x060024A1 RID: 9377
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ExecuteImmediate([MarshalAs(UnmanagedType.BStr)] [In] string Command, [In] SQLDMO_EXEC_TYPE ExecType = SQLDMO_EXEC_TYPE.SQLDMOExec_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x060024A2 RID: 9378
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern DBObject GetObjectByName([MarshalAs(UnmanagedType.BStr)] [In] string ObjectName, [In] SQLDMO_OBJECT_TYPE ObjectType = SQLDMO_OBJECT_TYPE.SQLDMOObj_AllDatabaseObjects, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Owner);

		// Token: 0x060024A3 RID: 9379
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Checkpoint();

		// Token: 0x060024A4 RID: 9380
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string CheckTables([In] SQLDMO_DBCC_REPAIR_TYPE RepairType = SQLDMO_DBCC_REPAIR_TYPE.SQLDMORepair_None);

		// Token: 0x060024A5 RID: 9381
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string CheckAllocations([In] SQLDMO_DBCC_REPAIR_TYPE RepairType = SQLDMO_DBCC_REPAIR_TYPE.SQLDMORepair_None);

		// Token: 0x060024A6 RID: 9382
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string CheckCatalog();

		// Token: 0x060024A7 RID: 9383
		[DispId(111)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string GetMemoryUsage();

		// Token: 0x060024A8 RID: 9384
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults ExecuteWithResults([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x060024A9 RID: 9385
		[DispId(113)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList ListObjectPermissions([In] SQLDMO_PRIVILEGE_TYPE PrivilegeTypes = SQLDMO_PRIVILEGE_TYPE.SQLDMOPriv_AllObjectPrivs);

		// Token: 0x060024AA RID: 9386
		[DispId(114)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumLocks([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Who);

		// Token: 0x060024AB RID: 9387
		[DispId(116)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList ListObjects([In] SQLDMO_OBJECT_TYPE ObjectTypes = SQLDMO_OBJECT_TYPE.SQLDMOObj_AllDatabaseObjects, [In] SQLDMO_OBJSORT_TYPE SortBy = SQLDMO_OBJSORT_TYPE.SQLDMOObjSort_Name);

		// Token: 0x060024AC RID: 9388
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumDependencies([In] SQLDMO_DEPENDENCY_TYPE DependencyType = SQLDMO_DEPENDENCY_TYPE.SQLDMODep_Parents);

		// Token: 0x060024AD RID: 9389
		[DispId(118)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SetOwner([MarshalAs(UnmanagedType.BStr)] [In] string LoginName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TransferAliases, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object OverrideIfAlreadyUser);

		// Token: 0x060024AE RID: 9390
		[DispId(119)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList ListDatabasePermissions([In] SQLDMO_PRIVILEGE_TYPE PrivilegeTypes = SQLDMO_PRIVILEGE_TYPE.SQLDMOPriv_AllDatabasePrivs);

		// Token: 0x060024AF RID: 9391
		[DispId(120)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x060024B0 RID: 9392
		[DispId(121)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RecalcSpaceUsage();

		// Token: 0x060024B1 RID: 9393
		[DispId(127)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumCandidateKeys();

		// Token: 0x060024B2 RID: 9394
		[DispId(128)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool IsValidKeyDatatype([MarshalAs(UnmanagedType.BStr)] [In] string KeyColType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReferencingColType);

		// Token: 0x060024B3 RID: 9395
		[DispId(129)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern _IVSQLDMOStdObject GetDatatypeByName([MarshalAs(UnmanagedType.BStr)] [In] string TypeName);

		// Token: 0x060024B4 RID: 9396
		[DispId(131)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string ScriptTransfer([MarshalAs(UnmanagedType.Interface)] [In] _Transfer TransferSpec, [In] SQLDMO_XFRSCRIPTMODE_TYPE ScriptFileMode = SQLDMO_XFRSCRIPTMODE_TYPE.SQLDMOXfrFile_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x060024B5 RID: 9397
		[DispId(133)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Transfer([MarshalAs(UnmanagedType.Interface)] [In] _Transfer TransferSpec);

		// Token: 0x060024B6 RID: 9398
		[DispId(132)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CheckIdentityValues();

		// Token: 0x060024B7 RID: 9399
		[DispId(134)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults ExecuteWithResultsAndMessages([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length, [MarshalAs(UnmanagedType.BStr)] [Optional] out string Messages);

		// Token: 0x060024B8 RID: 9400
		[DispId(135)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x060024B9 RID: 9401
		[DispId(136)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string CheckTablesDataOnly();

		// Token: 0x060024BA RID: 9402
		[DispId(137)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string CheckAllocationsDataOnly();

		// Token: 0x060024BB RID: 9403
		[DispId(138)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void UpdateIndexStatistics();

		// Token: 0x060024BC RID: 9404
		[DispId(139)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumLoginMappings();

		// Token: 0x17001259 RID: 4697
		// (get) Token: 0x060024BD RID: 9405
		[DispId(41)]
		public virtual extern string PrimaryFilePath { [DispId(41)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700125A RID: 4698
		// (get) Token: 0x060024BE RID: 9406
		[DispId(42)]
		public virtual extern FileGroups FileGroups { [DispId(42)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700125B RID: 4699
		// (get) Token: 0x060024BF RID: 9407
		[DispId(43)]
		public virtual extern DatabaseRoles DatabaseRoles { [DispId(43)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700125C RID: 4700
		// (get) Token: 0x060024C0 RID: 9408
		[DispId(44)]
		public virtual extern SQLDMO_PRIVILEGE_TYPE Permissions { [DispId(44)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700125D RID: 4701
		// (get) Token: 0x060024C1 RID: 9409
		[DispId(45)]
		public virtual extern bool Isdb_accessadmin { [DispId(45)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700125E RID: 4702
		// (get) Token: 0x060024C2 RID: 9410
		[DispId(46)]
		public virtual extern bool Isdb_datareader { [DispId(46)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700125F RID: 4703
		// (get) Token: 0x060024C3 RID: 9411
		[DispId(47)]
		public virtual extern bool Isdb_ddladmin { [DispId(47)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001260 RID: 4704
		// (get) Token: 0x060024C4 RID: 9412
		[DispId(48)]
		public virtual extern bool Isdb_denydatareader { [DispId(48)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001261 RID: 4705
		// (get) Token: 0x060024C5 RID: 9413
		[DispId(49)]
		public virtual extern bool Isdb_denydatawriter { [DispId(49)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001262 RID: 4706
		// (get) Token: 0x060024C6 RID: 9414
		[DispId(50)]
		public virtual extern bool Isdb_backupoperator { [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001263 RID: 4707
		// (get) Token: 0x060024C7 RID: 9415
		[DispId(51)]
		public virtual extern bool Isdb_owner { [DispId(51)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001264 RID: 4708
		// (get) Token: 0x060024C8 RID: 9416
		[DispId(52)]
		public virtual extern bool Isdb_securityadmin { [DispId(52)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001265 RID: 4709
		// (get) Token: 0x060024C9 RID: 9417
		[DispId(53)]
		public virtual extern bool Isdb_datawriter { [DispId(53)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060024CA RID: 9418
		[DispId(140)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumFiles();

		// Token: 0x060024CB RID: 9419
		[DispId(141)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumFileGroups();

		// Token: 0x060024CC RID: 9420
		[DispId(142)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumUsers([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Who);

		// Token: 0x060024CD RID: 9421
		[DispId(143)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumNTGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Who);

		// Token: 0x060024CE RID: 9422
		[DispId(144)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Deny([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string DenyeeNames);

		// Token: 0x060024CF RID: 9423
		[DispId(145)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool IsUser([MarshalAs(UnmanagedType.BStr)] [In] string UserName);

		// Token: 0x060024D0 RID: 9424
		[DispId(146)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string GenerateSQL();

		// Token: 0x060024D1 RID: 9425
		[DispId(147)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Shrink([In] int FreeSpaceInPercent, [In] SQLDMO_SHRINK_TYPE Truncate);

		// Token: 0x060024D2 RID: 9426
		[TypeLibFunc(64)]
		[DispId(148)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string CheckTextAllocsFast();

		// Token: 0x060024D3 RID: 9427
		[DispId(149)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string CheckTextAllocsFull();

		// Token: 0x060024D4 RID: 9428
		[DispId(150)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumMatchingSPs([MarshalAs(UnmanagedType.BStr)] [In] string Text, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IncludeSystemSP);

		// Token: 0x060024D5 RID: 9429
		[DispId(151)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void EnableFullTextCatalogs();

		// Token: 0x060024D6 RID: 9430
		[DispId(152)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RemoveFullTextCatalogs();

		// Token: 0x060024D7 RID: 9431
		[DispId(153)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string FullTextIndexScript();

		// Token: 0x17001266 RID: 4710
		// (get) Token: 0x060024D8 RID: 9432
		[DispId(54)]
		public virtual extern bool IsFullTextEnabled { [DispId(54)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001267 RID: 4711
		// (get) Token: 0x060024D9 RID: 9433
		[DispId(55)]
		public virtual extern FullTextCatalogs FullTextCatalogs { [DispId(55)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060024DA RID: 9434
		[DispId(154)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DisableFullTextCatalogs();

		// Token: 0x17001268 RID: 4712
		// (get) Token: 0x060024DB RID: 9435
		// (set) Token: 0x060024DC RID: 9436
		[DispId(56)]
		public virtual extern SQLDMO_COMP_LEVEL_TYPE CompatibilityLevel { [DispId(56)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(56)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001269 RID: 4713
		// (get) Token: 0x060024DD RID: 9437
		// (set) Token: 0x060024DE RID: 9438
		[DispId(57)]
		public virtual extern string UseServerName { [DispId(57)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(57)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060024DF RID: 9439
		[DispId(155)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults CheckTablesWithResult([In] SQLDMO_DBCC_REPAIR_TYPE RepairType = SQLDMO_DBCC_REPAIR_TYPE.SQLDMORepair_None);

		// Token: 0x060024E0 RID: 9440
		[DispId(156)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults CheckAllocationsWithResult([In] SQLDMO_DBCC_REPAIR_TYPE RepairType = SQLDMO_DBCC_REPAIR_TYPE.SQLDMORepair_None);

		// Token: 0x060024E1 RID: 9441
		[DispId(157)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults CheckCatalogWithResult();

		// Token: 0x060024E2 RID: 9442
		[DispId(158)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults CheckTablesDataOnlyWithResult();

		// Token: 0x060024E3 RID: 9443
		[DispId(159)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults CheckAllocationsDataOnlyWithResult();

		// Token: 0x1700126A RID: 4714
		// (get) Token: 0x060024E4 RID: 9444
		// (set) Token: 0x060024E5 RID: 9445
		[DispId(58)]
		public virtual extern string CurrentCompatibility { [DispId(58)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(58)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700126B RID: 4715
		// (get) Token: 0x060024E6 RID: 9446
		[DispId(59)]
		public virtual extern UserDefinedFunctions UserDefinedFunctions { [DispId(59)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700126C RID: 4716
		// (get) Token: 0x060024E7 RID: 9447
		// (set) Token: 0x060024E8 RID: 9448
		[DispId(60)]
		public virtual extern string Collation { [DispId(60)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(60)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700126D RID: 4717
		// (get) Token: 0x060024E9 RID: 9449
		[DispId(63)]
		public virtual extern float SizeInKB { [DispId(63)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060024EA RID: 9450
		[DispId(160)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults ExecuteWithResultsAndMessages2([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.BStr)] out string Messages, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x060024EB RID: 9451
		[DispId(161)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CheckRuleSyntax([MarshalAs(UnmanagedType.Interface)] [In] _Rule Rule);

		// Token: 0x060024EC RID: 9452
		[DispId(162)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CheckDefaultSyntax([MarshalAs(UnmanagedType.Interface)] [In] _Default Default);

		// Token: 0x1700126E RID: 4718
		// (get) Token: 0x060024ED RID: 9453
		[DispId(64)]
		public virtual extern bool IsDeleted { [DispId(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060024EE RID: 9454
		[DispId(163)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool IsObjectDeleted([In] SQLDMO_OBJECT_TYPE ObjectType, [MarshalAs(UnmanagedType.BStr)] [In] string ObjectName, [MarshalAs(UnmanagedType.BStr)] [In] string ObjectOwner = "0");

		// Token: 0x1700126F RID: 4719
		// (get) Token: 0x060024EF RID: 9455
		public virtual extern Application _Database_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001270 RID: 4720
		// (get) Token: 0x060024F0 RID: 9456
		public virtual extern _IVSQLDMOStdObject _Database_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001271 RID: 4721
		// (get) Token: 0x060024F1 RID: 9457
		// (set) Token: 0x060024F2 RID: 9458
		public virtual extern int _Database_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001272 RID: 4722
		// (get) Token: 0x060024F3 RID: 9459
		public virtual extern SQLDMO_OBJECT_TYPE _Database_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001273 RID: 4723
		// (get) Token: 0x060024F4 RID: 9460
		public virtual extern Properties _Database_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001274 RID: 4724
		// (get) Token: 0x060024F5 RID: 9461
		// (set) Token: 0x060024F6 RID: 9462
		public virtual extern string _Database_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001275 RID: 4725
		// (get) Token: 0x060024F7 RID: 9463
		public virtual extern Tables _Database_Tables { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001276 RID: 4726
		// (get) Token: 0x060024F8 RID: 9464
		public virtual extern bool _Database_SystemObject { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001277 RID: 4727
		// (get) Token: 0x060024F9 RID: 9465
		public virtual extern int _Database_ID { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001278 RID: 4728
		// (get) Token: 0x060024FA RID: 9466
		public virtual extern SQLDMO_DBUSERPROFILE_TYPE _Database_UserProfile { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001279 RID: 4729
		// (get) Token: 0x060024FB RID: 9467
		// (set) Token: 0x060024FC RID: 9468
		public virtual extern bool _Database_CreateForAttach { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700127A RID: 4730
		// (get) Token: 0x060024FD RID: 9469
		public virtual extern string _Database_Owner { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700127B RID: 4731
		// (get) Token: 0x060024FE RID: 9470
		public virtual extern int _Database_Version { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700127C RID: 4732
		// (get) Token: 0x060024FF RID: 9471
		public virtual extern string _Database_CreateDate { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700127D RID: 4733
		// (get) Token: 0x06002500 RID: 9472
		public virtual extern float _Database_DataSpaceUsage { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700127E RID: 4734
		// (get) Token: 0x06002501 RID: 9473
		// (set) Token: 0x06002502 RID: 9474
		public virtual extern string _Database_UserName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700127F RID: 4735
		// (get) Token: 0x06002503 RID: 9475
		public virtual extern SQLDMO_DBSTATUS_TYPE _Database_Status { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001280 RID: 4736
		// (get) Token: 0x06002504 RID: 9476
		public virtual extern int _Database_Size { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001281 RID: 4737
		// (get) Token: 0x06002505 RID: 9477
		public virtual extern int _Database_SpaceAvailable { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001282 RID: 4738
		// (get) Token: 0x06002506 RID: 9478
		public virtual extern float _Database_IndexSpaceUsage { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001283 RID: 4739
		// (get) Token: 0x06002507 RID: 9479
		public virtual extern float _Database_SpaceAvailableInMB { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001284 RID: 4740
		// (get) Token: 0x06002508 RID: 9480
		public virtual extern Views _Database_Views { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001285 RID: 4741
		// (get) Token: 0x06002509 RID: 9481
		public virtual extern StoredProcedures _Database_StoredProcedures { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001286 RID: 4742
		// (get) Token: 0x0600250A RID: 9482
		public virtual extern Defaults _Database_Defaults { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001287 RID: 4743
		// (get) Token: 0x0600250B RID: 9483
		public virtual extern Rules _Database_Rules { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001288 RID: 4744
		// (get) Token: 0x0600250C RID: 9484
		public virtual extern UserDefinedDatatypes _Database_UserDefinedDatatypes { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001289 RID: 4745
		// (get) Token: 0x0600250D RID: 9485
		public virtual extern Users _Database_Users { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700128A RID: 4746
		// (get) Token: 0x0600250E RID: 9486
		public virtual extern Groups _Database_Groups { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700128B RID: 4747
		// (get) Token: 0x0600250F RID: 9487
		public virtual extern SystemDatatypes _Database_SystemDatatypes { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700128C RID: 4748
		// (get) Token: 0x06002510 RID: 9488
		public virtual extern TransactionLog _Database_TransactionLog { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700128D RID: 4749
		// (get) Token: 0x06002511 RID: 9489
		public virtual extern DBOption _Database_DBOption { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700128E RID: 4750
		// (get) Token: 0x06002512 RID: 9490
		public virtual extern bool _Database_DboLogin { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06002513 RID: 9491
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Database_Grant([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string GranteeNames);

		// Token: 0x06002514 RID: 9492
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Database_Revoke([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string RevokeeNames);

		// Token: 0x06002515 RID: 9493
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Database_ExecuteImmediate([MarshalAs(UnmanagedType.BStr)] [In] string Command, [In] SQLDMO_EXEC_TYPE ExecType = SQLDMO_EXEC_TYPE.SQLDMOExec_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x06002516 RID: 9494
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern DBObject _Database_GetObjectByName([MarshalAs(UnmanagedType.BStr)] [In] string ObjectName, [In] SQLDMO_OBJECT_TYPE ObjectType = SQLDMO_OBJECT_TYPE.SQLDMOObj_AllDatabaseObjects, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Owner);

		// Token: 0x06002517 RID: 9495
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Database_Checkpoint();

		// Token: 0x06002518 RID: 9496
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Database_CheckTables([In] SQLDMO_DBCC_REPAIR_TYPE RepairType = SQLDMO_DBCC_REPAIR_TYPE.SQLDMORepair_None);

		// Token: 0x06002519 RID: 9497
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Database_CheckAllocations([In] SQLDMO_DBCC_REPAIR_TYPE RepairType = SQLDMO_DBCC_REPAIR_TYPE.SQLDMORepair_None);

		// Token: 0x0600251A RID: 9498
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Database_CheckCatalog();

		// Token: 0x0600251B RID: 9499
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Database_GetMemoryUsage();

		// Token: 0x0600251C RID: 9500
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _Database_ExecuteWithResults([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x0600251D RID: 9501
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList _Database_ListObjectPermissions([In] SQLDMO_PRIVILEGE_TYPE PrivilegeTypes = SQLDMO_PRIVILEGE_TYPE.SQLDMOPriv_AllObjectPrivs);

		// Token: 0x0600251E RID: 9502
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _Database_EnumLocks([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Who);

		// Token: 0x0600251F RID: 9503
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList _Database_ListObjects([In] SQLDMO_OBJECT_TYPE ObjectTypes = SQLDMO_OBJECT_TYPE.SQLDMOObj_AllDatabaseObjects, [In] SQLDMO_OBJSORT_TYPE SortBy = SQLDMO_OBJSORT_TYPE.SQLDMOObjSort_Name);

		// Token: 0x06002520 RID: 9504
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _Database_EnumDependencies([In] SQLDMO_DEPENDENCY_TYPE DependencyType = SQLDMO_DEPENDENCY_TYPE.SQLDMODep_Parents);

		// Token: 0x06002521 RID: 9505
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Database_SetOwner([MarshalAs(UnmanagedType.BStr)] [In] string LoginName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TransferAliases, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object OverrideIfAlreadyUser);

		// Token: 0x06002522 RID: 9506
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList _Database_ListDatabasePermissions([In] SQLDMO_PRIVILEGE_TYPE PrivilegeTypes = SQLDMO_PRIVILEGE_TYPE.SQLDMOPriv_AllDatabasePrivs);

		// Token: 0x06002523 RID: 9507
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Database_Remove();

		// Token: 0x06002524 RID: 9508
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Database_RecalcSpaceUsage();

		// Token: 0x06002525 RID: 9509
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _Database_EnumCandidateKeys();

		// Token: 0x06002526 RID: 9510
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool _Database_IsValidKeyDatatype([MarshalAs(UnmanagedType.BStr)] [In] string KeyColType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReferencingColType);

		// Token: 0x06002527 RID: 9511
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern _IVSQLDMOStdObject _Database_GetDatatypeByName([MarshalAs(UnmanagedType.BStr)] [In] string TypeName);

		// Token: 0x06002528 RID: 9512
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Database_ScriptTransfer([MarshalAs(UnmanagedType.Interface)] [In] _Transfer TransferSpec, [In] SQLDMO_XFRSCRIPTMODE_TYPE ScriptFileMode = SQLDMO_XFRSCRIPTMODE_TYPE.SQLDMOXfrFile_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x06002529 RID: 9513
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Database_Transfer([MarshalAs(UnmanagedType.Interface)] [In] _Transfer TransferSpec);

		// Token: 0x0600252A RID: 9514
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Database_CheckIdentityValues();

		// Token: 0x0600252B RID: 9515
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _Database_ExecuteWithResultsAndMessages([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length, [MarshalAs(UnmanagedType.BStr)] [Optional] out string Messages);

		// Token: 0x0600252C RID: 9516
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Database_Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x0600252D RID: 9517
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Database_CheckTablesDataOnly();

		// Token: 0x0600252E RID: 9518
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Database_CheckAllocationsDataOnly();

		// Token: 0x0600252F RID: 9519
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Database_UpdateIndexStatistics();

		// Token: 0x06002530 RID: 9520
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _Database_EnumLoginMappings();

		// Token: 0x1700128F RID: 4751
		// (get) Token: 0x06002531 RID: 9521
		public virtual extern string _Database_PrimaryFilePath { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001290 RID: 4752
		// (get) Token: 0x06002532 RID: 9522
		public virtual extern FileGroups _Database_FileGroups { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001291 RID: 4753
		// (get) Token: 0x06002533 RID: 9523
		public virtual extern DatabaseRoles _Database_DatabaseRoles { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001292 RID: 4754
		// (get) Token: 0x06002534 RID: 9524
		public virtual extern SQLDMO_PRIVILEGE_TYPE _Database_Permissions { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001293 RID: 4755
		// (get) Token: 0x06002535 RID: 9525
		public virtual extern bool _Database_Isdb_accessadmin { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001294 RID: 4756
		// (get) Token: 0x06002536 RID: 9526
		public virtual extern bool _Database_Isdb_datareader { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001295 RID: 4757
		// (get) Token: 0x06002537 RID: 9527
		public virtual extern bool _Database_Isdb_ddladmin { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001296 RID: 4758
		// (get) Token: 0x06002538 RID: 9528
		public virtual extern bool _Database_Isdb_denydatareader { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001297 RID: 4759
		// (get) Token: 0x06002539 RID: 9529
		public virtual extern bool _Database_Isdb_denydatawriter { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001298 RID: 4760
		// (get) Token: 0x0600253A RID: 9530
		public virtual extern bool _Database_Isdb_backupoperator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001299 RID: 4761
		// (get) Token: 0x0600253B RID: 9531
		public virtual extern bool _Database_Isdb_owner { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700129A RID: 4762
		// (get) Token: 0x0600253C RID: 9532
		public virtual extern bool _Database_Isdb_securityadmin { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700129B RID: 4763
		// (get) Token: 0x0600253D RID: 9533
		public virtual extern bool _Database_Isdb_datawriter { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600253E RID: 9534
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _Database_EnumFiles();

		// Token: 0x0600253F RID: 9535
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _Database_EnumFileGroups();

		// Token: 0x06002540 RID: 9536
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _Database_EnumUsers([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Who);

		// Token: 0x06002541 RID: 9537
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _Database_EnumNTGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Who);

		// Token: 0x06002542 RID: 9538
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Database_Deny([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string DenyeeNames);

		// Token: 0x06002543 RID: 9539
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool _Database_IsUser([MarshalAs(UnmanagedType.BStr)] [In] string UserName);

		// Token: 0x06002544 RID: 9540
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Database_GenerateSQL();

		// Token: 0x06002545 RID: 9541
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Database_Shrink([In] int FreeSpaceInPercent, [In] SQLDMO_SHRINK_TYPE Truncate);

		// Token: 0x06002546 RID: 9542
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Database_CheckTextAllocsFast();

		// Token: 0x06002547 RID: 9543
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Database_CheckTextAllocsFull();

		// Token: 0x06002548 RID: 9544
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _Database_EnumMatchingSPs([MarshalAs(UnmanagedType.BStr)] [In] string Text, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IncludeSystemSP);

		// Token: 0x06002549 RID: 9545
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Database_EnableFullTextCatalogs();

		// Token: 0x0600254A RID: 9546
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Database_RemoveFullTextCatalogs();

		// Token: 0x0600254B RID: 9547
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Database_FullTextIndexScript();

		// Token: 0x1700129C RID: 4764
		// (get) Token: 0x0600254C RID: 9548
		public virtual extern bool _Database_IsFullTextEnabled { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700129D RID: 4765
		// (get) Token: 0x0600254D RID: 9549
		public virtual extern FullTextCatalogs _Database_FullTextCatalogs { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600254E RID: 9550
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Database_DisableFullTextCatalogs();

		// Token: 0x1700129E RID: 4766
		// (get) Token: 0x0600254F RID: 9551
		// (set) Token: 0x06002550 RID: 9552
		public virtual extern SQLDMO_COMP_LEVEL_TYPE _Database_CompatibilityLevel { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700129F RID: 4767
		// (get) Token: 0x06002551 RID: 9553
		// (set) Token: 0x06002552 RID: 9554
		public virtual extern string _Database_UseServerName { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
