using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000083 RID: 131
	[ClassInterface(0)]
	[Guid("10020300-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(2)]
	[DefaultMember("Tables")]
	[ComImport]
	public class DatabaseClass : _Database, Database, _Database2
	{
		// Token: 0x06000218 RID: 536
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern DatabaseClass();

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x06000219 RID: 537
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x0600021A RID: 538
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x0600021B RID: 539
		// (set) Token: 0x0600021C RID: 540
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x0600021D RID: 541
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x0600021E RID: 542
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x0600021F RID: 543
		// (set) Token: 0x06000220 RID: 544
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x06000221 RID: 545
		[DispId(0)]
		[IndexerName("Tables")]
		public virtual extern Tables Tables { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x06000222 RID: 546
		[DispId(10)]
		public virtual extern bool SystemObject { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x06000223 RID: 547
		[DispId(11)]
		public virtual extern int ID { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x06000224 RID: 548
		[DispId(12)]
		public virtual extern SQLDMO_DBUSERPROFILE_TYPE UserProfile { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x06000225 RID: 549
		// (set) Token: 0x06000226 RID: 550
		[DispId(13)]
		public virtual extern bool CreateForAttach { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x06000227 RID: 551
		[DispId(14)]
		public virtual extern string Owner { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x06000228 RID: 552
		[DispId(15)]
		public virtual extern int Version { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x06000229 RID: 553
		[DispId(16)]
		public virtual extern string CreateDate { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x0600022A RID: 554
		[DispId(17)]
		public virtual extern float DataSpaceUsage { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x0600022B RID: 555
		// (set) Token: 0x0600022C RID: 556
		[DispId(18)]
		public virtual extern string UserName { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x0600022D RID: 557
		[DispId(19)]
		public virtual extern SQLDMO_DBSTATUS_TYPE Status { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x0600022E RID: 558
		[DispId(20)]
		public virtual extern int Size { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x0600022F RID: 559
		[DispId(21)]
		public virtual extern int SpaceAvailable { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x06000230 RID: 560
		[DispId(22)]
		public virtual extern float IndexSpaceUsage { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x06000231 RID: 561
		[DispId(24)]
		public virtual extern float SpaceAvailableInMB { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x06000232 RID: 562
		[DispId(25)]
		public virtual extern Views Views { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x06000233 RID: 563
		[DispId(26)]
		public virtual extern StoredProcedures StoredProcedures { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x06000234 RID: 564
		[DispId(27)]
		public virtual extern Defaults Defaults { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x06000235 RID: 565
		[DispId(28)]
		public virtual extern Rules Rules { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x06000236 RID: 566
		[DispId(29)]
		public virtual extern UserDefinedDatatypes UserDefinedDatatypes { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06000237 RID: 567
		[DispId(30)]
		public virtual extern Users Users { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000238 RID: 568
		[DispId(31)]
		public virtual extern Groups Groups { [DispId(31)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000239 RID: 569
		[DispId(32)]
		public virtual extern SystemDatatypes SystemDatatypes { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x0600023A RID: 570
		[DispId(35)]
		public virtual extern TransactionLog TransactionLog { [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x0600023B RID: 571
		[DispId(36)]
		public virtual extern DBOption DBOption { [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x0600023C RID: 572
		[DispId(39)]
		public virtual extern bool DboLogin { [DispId(39)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600023D RID: 573
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Grant([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string GranteeNames);

		// Token: 0x0600023E RID: 574
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Revoke([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string RevokeeNames);

		// Token: 0x0600023F RID: 575
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ExecuteImmediate([MarshalAs(UnmanagedType.BStr)] [In] string Command, [In] SQLDMO_EXEC_TYPE ExecType = SQLDMO_EXEC_TYPE.SQLDMOExec_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x06000240 RID: 576
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern DBObject GetObjectByName([MarshalAs(UnmanagedType.BStr)] [In] string ObjectName, [In] SQLDMO_OBJECT_TYPE ObjectType = SQLDMO_OBJECT_TYPE.SQLDMOObj_AllDatabaseObjects, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Owner);

		// Token: 0x06000241 RID: 577
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Checkpoint();

		// Token: 0x06000242 RID: 578
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string CheckTables([In] SQLDMO_DBCC_REPAIR_TYPE RepairType = SQLDMO_DBCC_REPAIR_TYPE.SQLDMORepair_None);

		// Token: 0x06000243 RID: 579
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string CheckAllocations([In] SQLDMO_DBCC_REPAIR_TYPE RepairType = SQLDMO_DBCC_REPAIR_TYPE.SQLDMORepair_None);

		// Token: 0x06000244 RID: 580
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string CheckCatalog();

		// Token: 0x06000245 RID: 581
		[DispId(111)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string GetMemoryUsage();

		// Token: 0x06000246 RID: 582
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults ExecuteWithResults([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x06000247 RID: 583
		[DispId(113)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList ListObjectPermissions([In] SQLDMO_PRIVILEGE_TYPE PrivilegeTypes = SQLDMO_PRIVILEGE_TYPE.SQLDMOPriv_AllObjectPrivs);

		// Token: 0x06000248 RID: 584
		[DispId(114)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumLocks([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Who);

		// Token: 0x06000249 RID: 585
		[DispId(116)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList ListObjects([In] SQLDMO_OBJECT_TYPE ObjectTypes = SQLDMO_OBJECT_TYPE.SQLDMOObj_AllDatabaseObjects, [In] SQLDMO_OBJSORT_TYPE SortBy = SQLDMO_OBJSORT_TYPE.SQLDMOObjSort_Name);

		// Token: 0x0600024A RID: 586
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumDependencies([In] SQLDMO_DEPENDENCY_TYPE DependencyType = SQLDMO_DEPENDENCY_TYPE.SQLDMODep_Parents);

		// Token: 0x0600024B RID: 587
		[DispId(118)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SetOwner([MarshalAs(UnmanagedType.BStr)] [In] string LoginName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TransferAliases, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object OverrideIfAlreadyUser);

		// Token: 0x0600024C RID: 588
		[DispId(119)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList ListDatabasePermissions([In] SQLDMO_PRIVILEGE_TYPE PrivilegeTypes = SQLDMO_PRIVILEGE_TYPE.SQLDMOPriv_AllDatabasePrivs);

		// Token: 0x0600024D RID: 589
		[DispId(120)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x0600024E RID: 590
		[DispId(121)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RecalcSpaceUsage();

		// Token: 0x0600024F RID: 591
		[DispId(127)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumCandidateKeys();

		// Token: 0x06000250 RID: 592
		[DispId(128)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool IsValidKeyDatatype([MarshalAs(UnmanagedType.BStr)] [In] string KeyColType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReferencingColType);

		// Token: 0x06000251 RID: 593
		[DispId(129)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern _IVSQLDMOStdObject GetDatatypeByName([MarshalAs(UnmanagedType.BStr)] [In] string TypeName);

		// Token: 0x06000252 RID: 594
		[DispId(131)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string ScriptTransfer([MarshalAs(UnmanagedType.Interface)] [In] _Transfer TransferSpec, [In] SQLDMO_XFRSCRIPTMODE_TYPE ScriptFileMode = SQLDMO_XFRSCRIPTMODE_TYPE.SQLDMOXfrFile_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x06000253 RID: 595
		[DispId(133)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Transfer([MarshalAs(UnmanagedType.Interface)] [In] _Transfer TransferSpec);

		// Token: 0x06000254 RID: 596
		[DispId(132)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CheckIdentityValues();

		// Token: 0x06000255 RID: 597
		[DispId(134)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults ExecuteWithResultsAndMessages([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length, [MarshalAs(UnmanagedType.BStr)] [Optional] out string Messages);

		// Token: 0x06000256 RID: 598
		[DispId(135)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x06000257 RID: 599
		[DispId(136)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string CheckTablesDataOnly();

		// Token: 0x06000258 RID: 600
		[DispId(137)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string CheckAllocationsDataOnly();

		// Token: 0x06000259 RID: 601
		[DispId(138)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void UpdateIndexStatistics();

		// Token: 0x0600025A RID: 602
		[DispId(139)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumLoginMappings();

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x0600025B RID: 603
		[DispId(41)]
		public virtual extern string PrimaryFilePath { [DispId(41)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x0600025C RID: 604
		[DispId(42)]
		public virtual extern FileGroups FileGroups { [DispId(42)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x0600025D RID: 605
		[DispId(43)]
		public virtual extern DatabaseRoles DatabaseRoles { [DispId(43)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x0600025E RID: 606
		[DispId(44)]
		public virtual extern SQLDMO_PRIVILEGE_TYPE Permissions { [DispId(44)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x0600025F RID: 607
		[DispId(45)]
		public virtual extern bool Isdb_accessadmin { [DispId(45)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000260 RID: 608
		[DispId(46)]
		public virtual extern bool Isdb_datareader { [DispId(46)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000261 RID: 609
		[DispId(47)]
		public virtual extern bool Isdb_ddladmin { [DispId(47)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000262 RID: 610
		[DispId(48)]
		public virtual extern bool Isdb_denydatareader { [DispId(48)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06000263 RID: 611
		[DispId(49)]
		public virtual extern bool Isdb_denydatawriter { [DispId(49)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06000264 RID: 612
		[DispId(50)]
		public virtual extern bool Isdb_backupoperator { [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06000265 RID: 613
		[DispId(51)]
		public virtual extern bool Isdb_owner { [DispId(51)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x06000266 RID: 614
		[DispId(52)]
		public virtual extern bool Isdb_securityadmin { [DispId(52)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x06000267 RID: 615
		[DispId(53)]
		public virtual extern bool Isdb_datawriter { [DispId(53)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000268 RID: 616
		[DispId(140)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumFiles();

		// Token: 0x06000269 RID: 617
		[DispId(141)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumFileGroups();

		// Token: 0x0600026A RID: 618
		[DispId(142)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumUsers([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Who);

		// Token: 0x0600026B RID: 619
		[DispId(143)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumNTGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Who);

		// Token: 0x0600026C RID: 620
		[DispId(144)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Deny([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string DenyeeNames);

		// Token: 0x0600026D RID: 621
		[DispId(145)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool IsUser([MarshalAs(UnmanagedType.BStr)] [In] string UserName);

		// Token: 0x0600026E RID: 622
		[DispId(146)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string GenerateSQL();

		// Token: 0x0600026F RID: 623
		[DispId(147)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Shrink([In] int FreeSpaceInPercent, [In] SQLDMO_SHRINK_TYPE Truncate);

		// Token: 0x06000270 RID: 624
		[TypeLibFunc(64)]
		[DispId(148)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string CheckTextAllocsFast();

		// Token: 0x06000271 RID: 625
		[TypeLibFunc(64)]
		[DispId(149)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string CheckTextAllocsFull();

		// Token: 0x06000272 RID: 626
		[DispId(150)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumMatchingSPs([MarshalAs(UnmanagedType.BStr)] [In] string Text, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IncludeSystemSP);

		// Token: 0x06000273 RID: 627
		[DispId(151)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void EnableFullTextCatalogs();

		// Token: 0x06000274 RID: 628
		[DispId(152)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RemoveFullTextCatalogs();

		// Token: 0x06000275 RID: 629
		[DispId(153)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string FullTextIndexScript();

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x06000276 RID: 630
		[DispId(54)]
		public virtual extern bool IsFullTextEnabled { [DispId(54)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x06000277 RID: 631
		[DispId(55)]
		public virtual extern FullTextCatalogs FullTextCatalogs { [DispId(55)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000278 RID: 632
		[DispId(154)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DisableFullTextCatalogs();

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x06000279 RID: 633
		// (set) Token: 0x0600027A RID: 634
		[DispId(56)]
		public virtual extern SQLDMO_COMP_LEVEL_TYPE CompatibilityLevel { [DispId(56)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(56)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x0600027B RID: 635
		// (set) Token: 0x0600027C RID: 636
		[DispId(57)]
		public virtual extern string UseServerName { [TypeLibFunc(64)] [DispId(57)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(57)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x0600027D RID: 637
		public virtual extern Application _Database2_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x0600027E RID: 638
		public virtual extern _IVSQLDMOStdObject _Database2_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x0600027F RID: 639
		// (set) Token: 0x06000280 RID: 640
		public virtual extern int _Database2_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x06000281 RID: 641
		public virtual extern SQLDMO_OBJECT_TYPE _Database2_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x06000282 RID: 642
		public virtual extern Properties _Database2_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x06000283 RID: 643
		// (set) Token: 0x06000284 RID: 644
		public virtual extern string _Database2_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x06000285 RID: 645
		public virtual extern Tables _Database2_Tables { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x06000286 RID: 646
		public virtual extern bool _Database2_SystemObject { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x06000287 RID: 647
		public virtual extern int _Database2_ID { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x06000288 RID: 648
		public virtual extern SQLDMO_DBUSERPROFILE_TYPE _Database2_UserProfile { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x06000289 RID: 649
		// (set) Token: 0x0600028A RID: 650
		public virtual extern bool _Database2_CreateForAttach { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x0600028B RID: 651
		public virtual extern string _Database2_Owner { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x0600028C RID: 652
		public virtual extern int _Database2_Version { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x0600028D RID: 653
		public virtual extern string _Database2_CreateDate { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x0600028E RID: 654
		public virtual extern float _Database2_DataSpaceUsage { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x0600028F RID: 655
		// (set) Token: 0x06000290 RID: 656
		public virtual extern string _Database2_UserName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x06000291 RID: 657
		public virtual extern SQLDMO_DBSTATUS_TYPE _Database2_Status { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x06000292 RID: 658
		public virtual extern int _Database2_Size { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x06000293 RID: 659
		public virtual extern int _Database2_SpaceAvailable { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x06000294 RID: 660
		public virtual extern float _Database2_IndexSpaceUsage { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x06000295 RID: 661
		public virtual extern float _Database2_SpaceAvailableInMB { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x06000296 RID: 662
		public virtual extern Views _Database2_Views { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x06000297 RID: 663
		public virtual extern StoredProcedures _Database2_StoredProcedures { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x06000298 RID: 664
		public virtual extern Defaults _Database2_Defaults { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x06000299 RID: 665
		public virtual extern Rules _Database2_Rules { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x0600029A RID: 666
		public virtual extern UserDefinedDatatypes _Database2_UserDefinedDatatypes { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x0600029B RID: 667
		public virtual extern Users _Database2_Users { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x0600029C RID: 668
		public virtual extern Groups _Database2_Groups { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x0600029D RID: 669
		public virtual extern SystemDatatypes _Database2_SystemDatatypes { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x0600029E RID: 670
		public virtual extern TransactionLog _Database2_TransactionLog { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x0600029F RID: 671
		public virtual extern DBOption _Database2_DBOption { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x060002A0 RID: 672
		public virtual extern bool _Database2_DboLogin { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060002A1 RID: 673
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Database2_Grant([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string GranteeNames);

		// Token: 0x060002A2 RID: 674
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Database2_Revoke([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string RevokeeNames);

		// Token: 0x060002A3 RID: 675
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Database2_ExecuteImmediate([MarshalAs(UnmanagedType.BStr)] [In] string Command, [In] SQLDMO_EXEC_TYPE ExecType = SQLDMO_EXEC_TYPE.SQLDMOExec_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x060002A4 RID: 676
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern DBObject _Database2_GetObjectByName([MarshalAs(UnmanagedType.BStr)] [In] string ObjectName, [In] SQLDMO_OBJECT_TYPE ObjectType = SQLDMO_OBJECT_TYPE.SQLDMOObj_AllDatabaseObjects, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Owner);

		// Token: 0x060002A5 RID: 677
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Database2_Checkpoint();

		// Token: 0x060002A6 RID: 678
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Database2_CheckTables([In] SQLDMO_DBCC_REPAIR_TYPE RepairType = SQLDMO_DBCC_REPAIR_TYPE.SQLDMORepair_None);

		// Token: 0x060002A7 RID: 679
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Database2_CheckAllocations([In] SQLDMO_DBCC_REPAIR_TYPE RepairType = SQLDMO_DBCC_REPAIR_TYPE.SQLDMORepair_None);

		// Token: 0x060002A8 RID: 680
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Database2_CheckCatalog();

		// Token: 0x060002A9 RID: 681
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Database2_GetMemoryUsage();

		// Token: 0x060002AA RID: 682
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _Database2_ExecuteWithResults([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x060002AB RID: 683
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList _Database2_ListObjectPermissions([In] SQLDMO_PRIVILEGE_TYPE PrivilegeTypes = SQLDMO_PRIVILEGE_TYPE.SQLDMOPriv_AllObjectPrivs);

		// Token: 0x060002AC RID: 684
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _Database2_EnumLocks([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Who);

		// Token: 0x060002AD RID: 685
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList _Database2_ListObjects([In] SQLDMO_OBJECT_TYPE ObjectTypes = SQLDMO_OBJECT_TYPE.SQLDMOObj_AllDatabaseObjects, [In] SQLDMO_OBJSORT_TYPE SortBy = SQLDMO_OBJSORT_TYPE.SQLDMOObjSort_Name);

		// Token: 0x060002AE RID: 686
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _Database2_EnumDependencies([In] SQLDMO_DEPENDENCY_TYPE DependencyType = SQLDMO_DEPENDENCY_TYPE.SQLDMODep_Parents);

		// Token: 0x060002AF RID: 687
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Database2_SetOwner([MarshalAs(UnmanagedType.BStr)] [In] string LoginName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TransferAliases, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object OverrideIfAlreadyUser);

		// Token: 0x060002B0 RID: 688
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList _Database2_ListDatabasePermissions([In] SQLDMO_PRIVILEGE_TYPE PrivilegeTypes = SQLDMO_PRIVILEGE_TYPE.SQLDMOPriv_AllDatabasePrivs);

		// Token: 0x060002B1 RID: 689
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Database2_Remove();

		// Token: 0x060002B2 RID: 690
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Database2_RecalcSpaceUsage();

		// Token: 0x060002B3 RID: 691
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _Database2_EnumCandidateKeys();

		// Token: 0x060002B4 RID: 692
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool _Database2_IsValidKeyDatatype([MarshalAs(UnmanagedType.BStr)] [In] string KeyColType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReferencingColType);

		// Token: 0x060002B5 RID: 693
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern _IVSQLDMOStdObject _Database2_GetDatatypeByName([MarshalAs(UnmanagedType.BStr)] [In] string TypeName);

		// Token: 0x060002B6 RID: 694
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Database2_ScriptTransfer([MarshalAs(UnmanagedType.Interface)] [In] _Transfer TransferSpec, [In] SQLDMO_XFRSCRIPTMODE_TYPE ScriptFileMode = SQLDMO_XFRSCRIPTMODE_TYPE.SQLDMOXfrFile_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x060002B7 RID: 695
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Database2_Transfer([MarshalAs(UnmanagedType.Interface)] [In] _Transfer TransferSpec);

		// Token: 0x060002B8 RID: 696
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Database2_CheckIdentityValues();

		// Token: 0x060002B9 RID: 697
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _Database2_ExecuteWithResultsAndMessages([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length, [MarshalAs(UnmanagedType.BStr)] [Optional] out string Messages);

		// Token: 0x060002BA RID: 698
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Database2_Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x060002BB RID: 699
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Database2_CheckTablesDataOnly();

		// Token: 0x060002BC RID: 700
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Database2_CheckAllocationsDataOnly();

		// Token: 0x060002BD RID: 701
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Database2_UpdateIndexStatistics();

		// Token: 0x060002BE RID: 702
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _Database2_EnumLoginMappings();

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x060002BF RID: 703
		public virtual extern string _Database2_PrimaryFilePath { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x060002C0 RID: 704
		public virtual extern FileGroups _Database2_FileGroups { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x060002C1 RID: 705
		public virtual extern DatabaseRoles _Database2_DatabaseRoles { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x060002C2 RID: 706
		public virtual extern SQLDMO_PRIVILEGE_TYPE _Database2_Permissions { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x060002C3 RID: 707
		public virtual extern bool _Database2_Isdb_accessadmin { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x060002C4 RID: 708
		public virtual extern bool _Database2_Isdb_datareader { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x060002C5 RID: 709
		public virtual extern bool _Database2_Isdb_ddladmin { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x060002C6 RID: 710
		public virtual extern bool _Database2_Isdb_denydatareader { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x060002C7 RID: 711
		public virtual extern bool _Database2_Isdb_denydatawriter { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x060002C8 RID: 712
		public virtual extern bool _Database2_Isdb_backupoperator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x060002C9 RID: 713
		public virtual extern bool _Database2_Isdb_owner { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x060002CA RID: 714
		public virtual extern bool _Database2_Isdb_securityadmin { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x060002CB RID: 715
		public virtual extern bool _Database2_Isdb_datawriter { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060002CC RID: 716
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _Database2_EnumFiles();

		// Token: 0x060002CD RID: 717
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _Database2_EnumFileGroups();

		// Token: 0x060002CE RID: 718
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _Database2_EnumUsers([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Who);

		// Token: 0x060002CF RID: 719
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _Database2_EnumNTGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Who);

		// Token: 0x060002D0 RID: 720
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Database2_Deny([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string DenyeeNames);

		// Token: 0x060002D1 RID: 721
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool _Database2_IsUser([MarshalAs(UnmanagedType.BStr)] [In] string UserName);

		// Token: 0x060002D2 RID: 722
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Database2_GenerateSQL();

		// Token: 0x060002D3 RID: 723
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Database2_Shrink([In] int FreeSpaceInPercent, [In] SQLDMO_SHRINK_TYPE Truncate);

		// Token: 0x060002D4 RID: 724
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Database2_CheckTextAllocsFast();

		// Token: 0x060002D5 RID: 725
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Database2_CheckTextAllocsFull();

		// Token: 0x060002D6 RID: 726
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _Database2_EnumMatchingSPs([MarshalAs(UnmanagedType.BStr)] [In] string Text, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IncludeSystemSP);

		// Token: 0x060002D7 RID: 727
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Database2_EnableFullTextCatalogs();

		// Token: 0x060002D8 RID: 728
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Database2_RemoveFullTextCatalogs();

		// Token: 0x060002D9 RID: 729
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Database2_FullTextIndexScript();

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x060002DA RID: 730
		public virtual extern bool _Database2_IsFullTextEnabled { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x060002DB RID: 731
		public virtual extern FullTextCatalogs _Database2_FullTextCatalogs { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060002DC RID: 732
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Database2_DisableFullTextCatalogs();

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x060002DD RID: 733
		// (set) Token: 0x060002DE RID: 734
		public virtual extern SQLDMO_COMP_LEVEL_TYPE _Database2_CompatibilityLevel { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x060002DF RID: 735
		// (set) Token: 0x060002E0 RID: 736
		public virtual extern string _Database2_UseServerName { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060002E1 RID: 737
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults CheckTablesWithResult([In] SQLDMO_DBCC_REPAIR_TYPE RepairType = SQLDMO_DBCC_REPAIR_TYPE.SQLDMORepair_None);

		// Token: 0x060002E2 RID: 738
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults CheckAllocationsWithResult([In] SQLDMO_DBCC_REPAIR_TYPE RepairType = SQLDMO_DBCC_REPAIR_TYPE.SQLDMORepair_None);

		// Token: 0x060002E3 RID: 739
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults CheckCatalogWithResult();

		// Token: 0x060002E4 RID: 740
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults CheckTablesDataOnlyWithResult();

		// Token: 0x060002E5 RID: 741
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults CheckAllocationsDataOnlyWithResult();

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x060002E6 RID: 742
		// (set) Token: 0x060002E7 RID: 743
		public virtual extern string CurrentCompatibility { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x060002E8 RID: 744
		public virtual extern UserDefinedFunctions UserDefinedFunctions { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x060002E9 RID: 745
		// (set) Token: 0x060002EA RID: 746
		public virtual extern string Collation { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x060002EB RID: 747
		public virtual extern float SizeInKB { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060002EC RID: 748
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults ExecuteWithResultsAndMessages2([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.BStr)] out string Messages, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x060002ED RID: 749
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CheckRuleSyntax([MarshalAs(UnmanagedType.Interface)] [In] _Rule Rule);

		// Token: 0x060002EE RID: 750
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CheckDefaultSyntax([MarshalAs(UnmanagedType.Interface)] [In] _Default Default);

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x060002EF RID: 751
		public virtual extern bool IsDeleted { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060002F0 RID: 752
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool IsObjectDeleted([In] SQLDMO_OBJECT_TYPE ObjectType, [MarshalAs(UnmanagedType.BStr)] [In] string ObjectName, [MarshalAs(UnmanagedType.BStr)] [In] string ObjectOwner = "0");
	}
}
