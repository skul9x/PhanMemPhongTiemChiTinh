using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000211 RID: 529
	[TypeLibType(2)]
	[ClassInterface(0)]
	[Guid("100304C1-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public class MergePublication2Class : _MergePublication2, MergePublication2, _MergePublication
	{
		// Token: 0x06002FFB RID: 12283
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern MergePublication2Class();

		// Token: 0x170017DF RID: 6111
		// (get) Token: 0x06002FFC RID: 12284
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170017E0 RID: 6112
		// (get) Token: 0x06002FFD RID: 12285
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170017E1 RID: 6113
		// (get) Token: 0x06002FFE RID: 12286
		// (set) Token: 0x06002FFF RID: 12287
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017E2 RID: 6114
		// (get) Token: 0x06003000 RID: 12288
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170017E3 RID: 6115
		// (get) Token: 0x06003001 RID: 12289
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170017E4 RID: 6116
		// (get) Token: 0x06003002 RID: 12290
		// (set) Token: 0x06003003 RID: 12291
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170017E5 RID: 6117
		// (get) Token: 0x06003004 RID: 12292
		[DispId(10)]
		public virtual extern int ID { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170017E6 RID: 6118
		// (get) Token: 0x06003005 RID: 12293
		// (set) Token: 0x06003006 RID: 12294
		[DispId(11)]
		public virtual extern string Description { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170017E7 RID: 6119
		// (get) Token: 0x06003007 RID: 12295
		// (set) Token: 0x06003008 RID: 12296
		[DispId(12)]
		public virtual extern bool Enabled { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017E8 RID: 6120
		// (get) Token: 0x06003009 RID: 12297
		// (set) Token: 0x0600300A RID: 12298
		[DispId(13)]
		public virtual extern int RetentionPeriod { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017E9 RID: 6121
		// (get) Token: 0x0600300B RID: 12299
		// (set) Token: 0x0600300C RID: 12300
		[DispId(14)]
		public virtual extern SQLDMO_INITIALSYNC_TYPE SnapshotMethod { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017EA RID: 6122
		// (get) Token: 0x0600300D RID: 12301
		// (set) Token: 0x0600300E RID: 12302
		[DispId(15)]
		public virtual extern bool SnapshotAvailable { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017EB RID: 6123
		// (get) Token: 0x0600300F RID: 12303
		[DispId(16)]
		public virtual extern Schedule SnapshotSchedule { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170017EC RID: 6124
		// (get) Token: 0x06003010 RID: 12304
		[DispId(17)]
		public virtual extern string SnapshotJobID { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170017ED RID: 6125
		// (get) Token: 0x06003011 RID: 12305
		// (set) Token: 0x06003012 RID: 12306
		[DispId(18)]
		public virtual extern SQLDMO_PUBATTRIB_TYPE PublicationAttributes { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017EE RID: 6126
		// (get) Token: 0x06003013 RID: 12307
		[DispId(20)]
		public virtual extern bool HasSubscription { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170017EF RID: 6127
		// (get) Token: 0x06003014 RID: 12308
		// (set) Token: 0x06003015 RID: 12309
		[DispId(30)]
		public virtual extern bool CentralizedConflicts { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017F0 RID: 6128
		// (get) Token: 0x06003016 RID: 12310
		[DispId(31)]
		public virtual extern float Priority { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170017F1 RID: 6129
		// (get) Token: 0x06003017 RID: 12311
		// (set) Token: 0x06003018 RID: 12312
		[DispId(32)]
		public virtual extern bool DynamicFilters { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017F2 RID: 6130
		// (get) Token: 0x06003019 RID: 12313
		[DispId(50)]
		public virtual extern MergeArticles MergeArticles { [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170017F3 RID: 6131
		// (get) Token: 0x0600301A RID: 12314
		[DispId(51)]
		public virtual extern MergeSubscriptions MergeSubscriptions { [DispId(51)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600301B RID: 12315
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x0600301C RID: 12316
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void BeginAlter();

		// Token: 0x0600301D RID: 12317
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DoAlter();

		// Token: 0x0600301E RID: 12318
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CancelAlter();

		// Token: 0x0600301F RID: 12319
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x06003020 RID: 12320
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumSubscriptions();

		// Token: 0x06003021 RID: 12321
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RefreshChildren();

		// Token: 0x06003022 RID: 12322
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumPublicationReferences();

		// Token: 0x06003023 RID: 12323
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ReInitializeAllSubscriptions();

		// Token: 0x06003024 RID: 12324
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumPublicationAccesses([In] [Optional] bool bReturnGranted);

		// Token: 0x06003025 RID: 12325
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void GrantPublicationAccess([MarshalAs(UnmanagedType.BStr)] [In] string szLoginName);

		// Token: 0x06003026 RID: 12326
		[DispId(111)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RevokePublicationAccess([MarshalAs(UnmanagedType.BStr)] [In] string szLoginName);

		// Token: 0x06003027 RID: 12327
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void GenerateFilters();

		// Token: 0x06003028 RID: 12328
		[DispId(113)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumGeneratedSubsetFilters([MarshalAs(UnmanagedType.BStr)] [In] string ArticleName, [MarshalAs(UnmanagedType.BStr)] [In] string SubsetFilterClause);

		// Token: 0x06003029 RID: 12329
		[DispId(114)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumAllSubsetFilters();

		// Token: 0x170017F4 RID: 6132
		// (get) Token: 0x0600302A RID: 12330
		// (set) Token: 0x0600302B RID: 12331
		[DispId(33)]
		public virtual extern string AltSnapshotFolder { [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170017F5 RID: 6133
		// (get) Token: 0x0600302C RID: 12332
		// (set) Token: 0x0600302D RID: 12333
		[DispId(34)]
		public virtual extern string PreSnapshotScript { [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170017F6 RID: 6134
		// (get) Token: 0x0600302E RID: 12334
		// (set) Token: 0x0600302F RID: 12335
		[DispId(35)]
		public virtual extern string PostSnapshotScript { [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170017F7 RID: 6135
		// (get) Token: 0x06003030 RID: 12336
		// (set) Token: 0x06003031 RID: 12337
		[DispId(36)]
		public virtual extern string FTPAddress { [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170017F8 RID: 6136
		// (get) Token: 0x06003032 RID: 12338
		// (set) Token: 0x06003033 RID: 12339
		[DispId(37)]
		public virtual extern int FTPPort { [DispId(37)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(37)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017F9 RID: 6137
		// (get) Token: 0x06003034 RID: 12340
		// (set) Token: 0x06003035 RID: 12341
		[DispId(38)]
		public virtual extern string FTPSubdirectory { [DispId(38)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(38)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170017FA RID: 6138
		// (get) Token: 0x06003036 RID: 12342
		// (set) Token: 0x06003037 RID: 12343
		[DispId(39)]
		public virtual extern string FTPLogin { [DispId(39)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(39)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170017FB RID: 6139
		// (set) Token: 0x06003038 RID: 12344
		[DispId(40)]
		public virtual extern string FTPPassword { [DispId(40)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170017FC RID: 6140
		// (get) Token: 0x06003039 RID: 12345
		// (set) Token: 0x0600303A RID: 12346
		[DispId(41)]
		public virtual extern int ConflictRetention { [DispId(41)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(41)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017FD RID: 6141
		// (get) Token: 0x0600303B RID: 12347
		// (set) Token: 0x0600303C RID: 12348
		[DispId(42)]
		public virtual extern bool KeepPartitionChanges { [DispId(42)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(42)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017FE RID: 6142
		// (get) Token: 0x0600303D RID: 12349
		// (set) Token: 0x0600303E RID: 12350
		[DispId(43)]
		public virtual extern bool AllowSyncToAlternate { [DispId(43)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(43)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017FF RID: 6143
		// (get) Token: 0x0600303F RID: 12351
		[DispId(44)]
		public virtual extern SQLDMO_REPLCOMPLEVEL_TYPE CompatibilityLevel { [DispId(44)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001800 RID: 6144
		// (get) Token: 0x06003040 RID: 12352
		// (set) Token: 0x06003041 RID: 12353
		[DispId(45)]
		public virtual extern string ValidateSubscriberInfo { [DispId(45)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(45)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001801 RID: 6145
		// (get) Token: 0x06003042 RID: 12354
		// (set) Token: 0x06003043 RID: 12355
		[DispId(46)]
		public virtual extern bool InActiveDirectory { [DispId(46)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(46)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001802 RID: 6146
		// (get) Token: 0x06003044 RID: 12356
		// (set) Token: 0x06003045 RID: 12357
		[DispId(47)]
		public virtual extern int MaxConcurrentMerge { [DispId(47)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(47)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001803 RID: 6147
		// (get) Token: 0x06003046 RID: 12358
		// (set) Token: 0x06003047 RID: 12359
		[DispId(48)]
		public virtual extern int MaxConcurrentDynamicSnapshots { [DispId(48)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(48)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001804 RID: 6148
		// (get) Token: 0x06003048 RID: 12360
		[DispId(52)]
		public virtual extern MergeDynamicSnapshotJobs MergeDynamicSnapshotJobs { [DispId(52)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003049 RID: 12361
		[DispId(115)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string BrowseSnapshotFolder();

		// Token: 0x0600304A RID: 12362
		[DispId(116)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void AddAlternatePublisher([MarshalAs(UnmanagedType.BStr)] [In] string szAlternatePublisher, [MarshalAs(UnmanagedType.BStr)] [In] string szAlternatePublicationDB, [MarshalAs(UnmanagedType.BStr)] [In] string szAlternatePublication, [MarshalAs(UnmanagedType.BStr)] [In] [Optional] string szAlternateDistributor, [MarshalAs(UnmanagedType.BStr)] [In] [Optional] string szFriendlyName);

		// Token: 0x0600304B RID: 12363
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RemoveAlternatePublisher([MarshalAs(UnmanagedType.BStr)] [In] string szAlternatePublisher, [MarshalAs(UnmanagedType.BStr)] [In] string szAlternatePublicationDB, [MarshalAs(UnmanagedType.BStr)] [In] string szAlternatePublication);

		// Token: 0x0600304C RID: 12364
		[DispId(118)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumAlternatePublishers();

		// Token: 0x0600304D RID: 12365
		[DispId(119)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ReInitializeAllSubscriptions2([In] [Optional] bool bUploadFirst);

		// Token: 0x0600304E RID: 12366
		[DispId(120)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ValidatePublication([In] [Optional] SQLDMO_VALIDATIONOPTION_TYPE ValidationOption);

		// Token: 0x0600304F RID: 12367
		[DispId(121)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ValidateSubscription([MarshalAs(UnmanagedType.BStr)] [In] string szSubscriberName, [MarshalAs(UnmanagedType.BStr)] [In] string szSubscriberDB, [In] [Optional] SQLDMO_VALIDATIONOPTION_TYPE ValidationOption);

		// Token: 0x06003050 RID: 12368
		[DispId(122)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ReSynchronizeSubscription([MarshalAs(UnmanagedType.BStr)] [In] string szSubscriberName, [MarshalAs(UnmanagedType.BStr)] [In] string szSubscriberDB, [In] SQLDMO_RESYNC_TYPE ResyncType, [MarshalAs(UnmanagedType.BStr)] [In] [Optional] string szDateTime);

		// Token: 0x06003051 RID: 12369
		[DispId(123)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ReadLastValidationDateTimes([MarshalAs(UnmanagedType.BStr)] [In] string szSubscriberName, [MarshalAs(UnmanagedType.BStr)] [In] string szSubscriberDB, [MarshalAs(UnmanagedType.BStr)] out string pszSuccessfulDateTime, [MarshalAs(UnmanagedType.BStr)] [Optional] out string pszAttemptedDateTime);

		// Token: 0x06003052 RID: 12370
		[DispId(124)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ReplicateUserDefinedScript([MarshalAs(UnmanagedType.BStr)] [In] string szScriptFilePath);

		// Token: 0x06003053 RID: 12371
		[DispId(125)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CopySnapshot([MarshalAs(UnmanagedType.BStr)] [In] string szDestinationFolder);

		// Token: 0x17001805 RID: 6149
		// (get) Token: 0x06003054 RID: 12372
		public virtual extern Application _MergePublication_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001806 RID: 6150
		// (get) Token: 0x06003055 RID: 12373
		public virtual extern _IVSQLDMOStdObject _MergePublication_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001807 RID: 6151
		// (get) Token: 0x06003056 RID: 12374
		// (set) Token: 0x06003057 RID: 12375
		public virtual extern int _MergePublication_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001808 RID: 6152
		// (get) Token: 0x06003058 RID: 12376
		public virtual extern SQLDMO_OBJECT_TYPE _MergePublication_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001809 RID: 6153
		// (get) Token: 0x06003059 RID: 12377
		public virtual extern Properties _MergePublication_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700180A RID: 6154
		// (get) Token: 0x0600305A RID: 12378
		// (set) Token: 0x0600305B RID: 12379
		public virtual extern string _MergePublication_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700180B RID: 6155
		// (get) Token: 0x0600305C RID: 12380
		public virtual extern int _MergePublication_ID { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700180C RID: 6156
		// (get) Token: 0x0600305D RID: 12381
		// (set) Token: 0x0600305E RID: 12382
		public virtual extern string _MergePublication_Description { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700180D RID: 6157
		// (get) Token: 0x0600305F RID: 12383
		// (set) Token: 0x06003060 RID: 12384
		public virtual extern bool _MergePublication_Enabled { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700180E RID: 6158
		// (get) Token: 0x06003061 RID: 12385
		// (set) Token: 0x06003062 RID: 12386
		public virtual extern int _MergePublication_RetentionPeriod { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700180F RID: 6159
		// (get) Token: 0x06003063 RID: 12387
		// (set) Token: 0x06003064 RID: 12388
		public virtual extern SQLDMO_INITIALSYNC_TYPE _MergePublication_SnapshotMethod { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001810 RID: 6160
		// (get) Token: 0x06003065 RID: 12389
		// (set) Token: 0x06003066 RID: 12390
		public virtual extern bool _MergePublication_SnapshotAvailable { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001811 RID: 6161
		// (get) Token: 0x06003067 RID: 12391
		public virtual extern Schedule _MergePublication_SnapshotSchedule { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001812 RID: 6162
		// (get) Token: 0x06003068 RID: 12392
		public virtual extern string _MergePublication_SnapshotJobID { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001813 RID: 6163
		// (get) Token: 0x06003069 RID: 12393
		// (set) Token: 0x0600306A RID: 12394
		public virtual extern SQLDMO_PUBATTRIB_TYPE _MergePublication_PublicationAttributes { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001814 RID: 6164
		// (get) Token: 0x0600306B RID: 12395
		public virtual extern bool _MergePublication_HasSubscription { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001815 RID: 6165
		// (get) Token: 0x0600306C RID: 12396
		// (set) Token: 0x0600306D RID: 12397
		public virtual extern bool _MergePublication_CentralizedConflicts { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001816 RID: 6166
		// (get) Token: 0x0600306E RID: 12398
		public virtual extern float _MergePublication_Priority { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001817 RID: 6167
		// (get) Token: 0x0600306F RID: 12399
		// (set) Token: 0x06003070 RID: 12400
		public virtual extern bool _MergePublication_DynamicFilters { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001818 RID: 6168
		// (get) Token: 0x06003071 RID: 12401
		public virtual extern MergeArticles _MergePublication_MergeArticles { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001819 RID: 6169
		// (get) Token: 0x06003072 RID: 12402
		public virtual extern MergeSubscriptions _MergePublication_MergeSubscriptions { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003073 RID: 12403
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _MergePublication_Remove();

		// Token: 0x06003074 RID: 12404
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _MergePublication_BeginAlter();

		// Token: 0x06003075 RID: 12405
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _MergePublication_DoAlter();

		// Token: 0x06003076 RID: 12406
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _MergePublication_CancelAlter();

		// Token: 0x06003077 RID: 12407
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _MergePublication_Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x06003078 RID: 12408
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _MergePublication_EnumSubscriptions();

		// Token: 0x06003079 RID: 12409
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _MergePublication_RefreshChildren();

		// Token: 0x0600307A RID: 12410
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _MergePublication_EnumPublicationReferences();

		// Token: 0x0600307B RID: 12411
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _MergePublication_ReInitializeAllSubscriptions();

		// Token: 0x0600307C RID: 12412
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _MergePublication_EnumPublicationAccesses([In] [Optional] bool bReturnGranted);

		// Token: 0x0600307D RID: 12413
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _MergePublication_GrantPublicationAccess([MarshalAs(UnmanagedType.BStr)] [In] string szLoginName);

		// Token: 0x0600307E RID: 12414
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _MergePublication_RevokePublicationAccess([MarshalAs(UnmanagedType.BStr)] [In] string szLoginName);

		// Token: 0x0600307F RID: 12415
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _MergePublication_GenerateFilters();

		// Token: 0x06003080 RID: 12416
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _MergePublication_EnumGeneratedSubsetFilters([MarshalAs(UnmanagedType.BStr)] [In] string ArticleName, [MarshalAs(UnmanagedType.BStr)] [In] string SubsetFilterClause);

		// Token: 0x06003081 RID: 12417
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _MergePublication_EnumAllSubsetFilters();
	}
}
