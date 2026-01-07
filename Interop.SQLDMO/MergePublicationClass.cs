using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000187 RID: 391
	[Guid("10030400-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(2)]
	[ClassInterface(0)]
	[ComImport]
	public class MergePublicationClass : _MergePublication, MergePublication, _MergePublication2
	{
		// Token: 0x06001C3B RID: 7227
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern MergePublicationClass();

		// Token: 0x17000E05 RID: 3589
		// (get) Token: 0x06001C3C RID: 7228
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E06 RID: 3590
		// (get) Token: 0x06001C3D RID: 7229
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E07 RID: 3591
		// (get) Token: 0x06001C3E RID: 7230
		// (set) Token: 0x06001C3F RID: 7231
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E08 RID: 3592
		// (get) Token: 0x06001C40 RID: 7232
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E09 RID: 3593
		// (get) Token: 0x06001C41 RID: 7233
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E0A RID: 3594
		// (get) Token: 0x06001C42 RID: 7234
		// (set) Token: 0x06001C43 RID: 7235
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000E0B RID: 3595
		// (get) Token: 0x06001C44 RID: 7236
		[DispId(10)]
		public virtual extern int ID { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E0C RID: 3596
		// (get) Token: 0x06001C45 RID: 7237
		// (set) Token: 0x06001C46 RID: 7238
		[DispId(11)]
		public virtual extern string Description { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000E0D RID: 3597
		// (get) Token: 0x06001C47 RID: 7239
		// (set) Token: 0x06001C48 RID: 7240
		[DispId(12)]
		public virtual extern bool Enabled { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E0E RID: 3598
		// (get) Token: 0x06001C49 RID: 7241
		// (set) Token: 0x06001C4A RID: 7242
		[DispId(13)]
		public virtual extern int RetentionPeriod { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E0F RID: 3599
		// (get) Token: 0x06001C4B RID: 7243
		// (set) Token: 0x06001C4C RID: 7244
		[DispId(14)]
		public virtual extern SQLDMO_INITIALSYNC_TYPE SnapshotMethod { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E10 RID: 3600
		// (get) Token: 0x06001C4D RID: 7245
		// (set) Token: 0x06001C4E RID: 7246
		[DispId(15)]
		public virtual extern bool SnapshotAvailable { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E11 RID: 3601
		// (get) Token: 0x06001C4F RID: 7247
		[DispId(16)]
		public virtual extern Schedule SnapshotSchedule { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E12 RID: 3602
		// (get) Token: 0x06001C50 RID: 7248
		[DispId(17)]
		public virtual extern string SnapshotJobID { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000E13 RID: 3603
		// (get) Token: 0x06001C51 RID: 7249
		// (set) Token: 0x06001C52 RID: 7250
		[DispId(18)]
		public virtual extern SQLDMO_PUBATTRIB_TYPE PublicationAttributes { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E14 RID: 3604
		// (get) Token: 0x06001C53 RID: 7251
		[DispId(20)]
		public virtual extern bool HasSubscription { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E15 RID: 3605
		// (get) Token: 0x06001C54 RID: 7252
		// (set) Token: 0x06001C55 RID: 7253
		[DispId(30)]
		public virtual extern bool CentralizedConflicts { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E16 RID: 3606
		// (get) Token: 0x06001C56 RID: 7254
		[DispId(31)]
		public virtual extern float Priority { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E17 RID: 3607
		// (get) Token: 0x06001C57 RID: 7255
		// (set) Token: 0x06001C58 RID: 7256
		[DispId(32)]
		public virtual extern bool DynamicFilters { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E18 RID: 3608
		// (get) Token: 0x06001C59 RID: 7257
		[DispId(50)]
		public virtual extern MergeArticles MergeArticles { [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E19 RID: 3609
		// (get) Token: 0x06001C5A RID: 7258
		[DispId(51)]
		public virtual extern MergeSubscriptions MergeSubscriptions { [DispId(51)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001C5B RID: 7259
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x06001C5C RID: 7260
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void BeginAlter();

		// Token: 0x06001C5D RID: 7261
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DoAlter();

		// Token: 0x06001C5E RID: 7262
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CancelAlter();

		// Token: 0x06001C5F RID: 7263
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x06001C60 RID: 7264
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumSubscriptions();

		// Token: 0x06001C61 RID: 7265
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RefreshChildren();

		// Token: 0x06001C62 RID: 7266
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumPublicationReferences();

		// Token: 0x06001C63 RID: 7267
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ReInitializeAllSubscriptions();

		// Token: 0x06001C64 RID: 7268
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumPublicationAccesses([In] [Optional] bool bReturnGranted);

		// Token: 0x06001C65 RID: 7269
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void GrantPublicationAccess([MarshalAs(UnmanagedType.BStr)] [In] string szLoginName);

		// Token: 0x06001C66 RID: 7270
		[DispId(111)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RevokePublicationAccess([MarshalAs(UnmanagedType.BStr)] [In] string szLoginName);

		// Token: 0x06001C67 RID: 7271
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void GenerateFilters();

		// Token: 0x06001C68 RID: 7272
		[DispId(113)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumGeneratedSubsetFilters([MarshalAs(UnmanagedType.BStr)] [In] string ArticleName, [MarshalAs(UnmanagedType.BStr)] [In] string SubsetFilterClause);

		// Token: 0x06001C69 RID: 7273
		[DispId(114)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumAllSubsetFilters();

		// Token: 0x17000E1A RID: 3610
		// (get) Token: 0x06001C6A RID: 7274
		public virtual extern Application _MergePublication2_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E1B RID: 3611
		// (get) Token: 0x06001C6B RID: 7275
		public virtual extern _IVSQLDMOStdObject _MergePublication2_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E1C RID: 3612
		// (get) Token: 0x06001C6C RID: 7276
		// (set) Token: 0x06001C6D RID: 7277
		public virtual extern int _MergePublication2_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E1D RID: 3613
		// (get) Token: 0x06001C6E RID: 7278
		public virtual extern SQLDMO_OBJECT_TYPE _MergePublication2_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E1E RID: 3614
		// (get) Token: 0x06001C6F RID: 7279
		public virtual extern Properties _MergePublication2_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E1F RID: 3615
		// (get) Token: 0x06001C70 RID: 7280
		// (set) Token: 0x06001C71 RID: 7281
		public virtual extern string _MergePublication2_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000E20 RID: 3616
		// (get) Token: 0x06001C72 RID: 7282
		public virtual extern int _MergePublication2_ID { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E21 RID: 3617
		// (get) Token: 0x06001C73 RID: 7283
		// (set) Token: 0x06001C74 RID: 7284
		public virtual extern string _MergePublication2_Description { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000E22 RID: 3618
		// (get) Token: 0x06001C75 RID: 7285
		// (set) Token: 0x06001C76 RID: 7286
		public virtual extern bool _MergePublication2_Enabled { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E23 RID: 3619
		// (get) Token: 0x06001C77 RID: 7287
		// (set) Token: 0x06001C78 RID: 7288
		public virtual extern int _MergePublication2_RetentionPeriod { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E24 RID: 3620
		// (get) Token: 0x06001C79 RID: 7289
		// (set) Token: 0x06001C7A RID: 7290
		public virtual extern SQLDMO_INITIALSYNC_TYPE _MergePublication2_SnapshotMethod { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E25 RID: 3621
		// (get) Token: 0x06001C7B RID: 7291
		// (set) Token: 0x06001C7C RID: 7292
		public virtual extern bool _MergePublication2_SnapshotAvailable { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E26 RID: 3622
		// (get) Token: 0x06001C7D RID: 7293
		public virtual extern Schedule _MergePublication2_SnapshotSchedule { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E27 RID: 3623
		// (get) Token: 0x06001C7E RID: 7294
		public virtual extern string _MergePublication2_SnapshotJobID { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000E28 RID: 3624
		// (get) Token: 0x06001C7F RID: 7295
		// (set) Token: 0x06001C80 RID: 7296
		public virtual extern SQLDMO_PUBATTRIB_TYPE _MergePublication2_PublicationAttributes { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E29 RID: 3625
		// (get) Token: 0x06001C81 RID: 7297
		public virtual extern bool _MergePublication2_HasSubscription { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E2A RID: 3626
		// (get) Token: 0x06001C82 RID: 7298
		// (set) Token: 0x06001C83 RID: 7299
		public virtual extern bool _MergePublication2_CentralizedConflicts { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E2B RID: 3627
		// (get) Token: 0x06001C84 RID: 7300
		public virtual extern float _MergePublication2_Priority { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E2C RID: 3628
		// (get) Token: 0x06001C85 RID: 7301
		// (set) Token: 0x06001C86 RID: 7302
		public virtual extern bool _MergePublication2_DynamicFilters { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E2D RID: 3629
		// (get) Token: 0x06001C87 RID: 7303
		public virtual extern MergeArticles _MergePublication2_MergeArticles { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E2E RID: 3630
		// (get) Token: 0x06001C88 RID: 7304
		public virtual extern MergeSubscriptions _MergePublication2_MergeSubscriptions { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001C89 RID: 7305
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _MergePublication2_Remove();

		// Token: 0x06001C8A RID: 7306
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _MergePublication2_BeginAlter();

		// Token: 0x06001C8B RID: 7307
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _MergePublication2_DoAlter();

		// Token: 0x06001C8C RID: 7308
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _MergePublication2_CancelAlter();

		// Token: 0x06001C8D RID: 7309
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _MergePublication2_Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x06001C8E RID: 7310
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _MergePublication2_EnumSubscriptions();

		// Token: 0x06001C8F RID: 7311
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _MergePublication2_RefreshChildren();

		// Token: 0x06001C90 RID: 7312
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _MergePublication2_EnumPublicationReferences();

		// Token: 0x06001C91 RID: 7313
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _MergePublication2_ReInitializeAllSubscriptions();

		// Token: 0x06001C92 RID: 7314
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _MergePublication2_EnumPublicationAccesses([In] [Optional] bool bReturnGranted);

		// Token: 0x06001C93 RID: 7315
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _MergePublication2_GrantPublicationAccess([MarshalAs(UnmanagedType.BStr)] [In] string szLoginName);

		// Token: 0x06001C94 RID: 7316
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _MergePublication2_RevokePublicationAccess([MarshalAs(UnmanagedType.BStr)] [In] string szLoginName);

		// Token: 0x06001C95 RID: 7317
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _MergePublication2_GenerateFilters();

		// Token: 0x06001C96 RID: 7318
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _MergePublication2_EnumGeneratedSubsetFilters([MarshalAs(UnmanagedType.BStr)] [In] string ArticleName, [MarshalAs(UnmanagedType.BStr)] [In] string SubsetFilterClause);

		// Token: 0x06001C97 RID: 7319
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _MergePublication2_EnumAllSubsetFilters();

		// Token: 0x17000E2F RID: 3631
		// (get) Token: 0x06001C98 RID: 7320
		// (set) Token: 0x06001C99 RID: 7321
		public virtual extern string AltSnapshotFolder { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000E30 RID: 3632
		// (get) Token: 0x06001C9A RID: 7322
		// (set) Token: 0x06001C9B RID: 7323
		public virtual extern string PreSnapshotScript { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000E31 RID: 3633
		// (get) Token: 0x06001C9C RID: 7324
		// (set) Token: 0x06001C9D RID: 7325
		public virtual extern string PostSnapshotScript { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000E32 RID: 3634
		// (get) Token: 0x06001C9E RID: 7326
		// (set) Token: 0x06001C9F RID: 7327
		public virtual extern string FTPAddress { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000E33 RID: 3635
		// (get) Token: 0x06001CA0 RID: 7328
		// (set) Token: 0x06001CA1 RID: 7329
		public virtual extern int FTPPort { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E34 RID: 3636
		// (get) Token: 0x06001CA2 RID: 7330
		// (set) Token: 0x06001CA3 RID: 7331
		public virtual extern string FTPSubdirectory { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000E35 RID: 3637
		// (get) Token: 0x06001CA4 RID: 7332
		// (set) Token: 0x06001CA5 RID: 7333
		public virtual extern string FTPLogin { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000E36 RID: 3638
		// (set) Token: 0x06001CA6 RID: 7334
		public virtual extern string FTPPassword { [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000E37 RID: 3639
		// (get) Token: 0x06001CA7 RID: 7335
		// (set) Token: 0x06001CA8 RID: 7336
		public virtual extern int ConflictRetention { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E38 RID: 3640
		// (get) Token: 0x06001CA9 RID: 7337
		// (set) Token: 0x06001CAA RID: 7338
		public virtual extern bool KeepPartitionChanges { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E39 RID: 3641
		// (get) Token: 0x06001CAB RID: 7339
		// (set) Token: 0x06001CAC RID: 7340
		public virtual extern bool AllowSyncToAlternate { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E3A RID: 3642
		// (get) Token: 0x06001CAD RID: 7341
		public virtual extern SQLDMO_REPLCOMPLEVEL_TYPE CompatibilityLevel { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E3B RID: 3643
		// (get) Token: 0x06001CAE RID: 7342
		// (set) Token: 0x06001CAF RID: 7343
		public virtual extern string ValidateSubscriberInfo { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000E3C RID: 3644
		// (get) Token: 0x06001CB0 RID: 7344
		// (set) Token: 0x06001CB1 RID: 7345
		public virtual extern bool InActiveDirectory { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E3D RID: 3645
		// (get) Token: 0x06001CB2 RID: 7346
		// (set) Token: 0x06001CB3 RID: 7347
		public virtual extern int MaxConcurrentMerge { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E3E RID: 3646
		// (get) Token: 0x06001CB4 RID: 7348
		// (set) Token: 0x06001CB5 RID: 7349
		public virtual extern int MaxConcurrentDynamicSnapshots { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E3F RID: 3647
		// (get) Token: 0x06001CB6 RID: 7350
		public virtual extern MergeDynamicSnapshotJobs MergeDynamicSnapshotJobs { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001CB7 RID: 7351
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string BrowseSnapshotFolder();

		// Token: 0x06001CB8 RID: 7352
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void AddAlternatePublisher([MarshalAs(UnmanagedType.BStr)] [In] string szAlternatePublisher, [MarshalAs(UnmanagedType.BStr)] [In] string szAlternatePublicationDB, [MarshalAs(UnmanagedType.BStr)] [In] string szAlternatePublication, [MarshalAs(UnmanagedType.BStr)] [In] [Optional] string szAlternateDistributor, [MarshalAs(UnmanagedType.BStr)] [In] [Optional] string szFriendlyName);

		// Token: 0x06001CB9 RID: 7353
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RemoveAlternatePublisher([MarshalAs(UnmanagedType.BStr)] [In] string szAlternatePublisher, [MarshalAs(UnmanagedType.BStr)] [In] string szAlternatePublicationDB, [MarshalAs(UnmanagedType.BStr)] [In] string szAlternatePublication);

		// Token: 0x06001CBA RID: 7354
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumAlternatePublishers();

		// Token: 0x06001CBB RID: 7355
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ReInitializeAllSubscriptions2([In] [Optional] bool bUploadFirst);

		// Token: 0x06001CBC RID: 7356
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ValidatePublication([In] [Optional] SQLDMO_VALIDATIONOPTION_TYPE ValidationOption);

		// Token: 0x06001CBD RID: 7357
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ValidateSubscription([MarshalAs(UnmanagedType.BStr)] [In] string szSubscriberName, [MarshalAs(UnmanagedType.BStr)] [In] string szSubscriberDB, [In] [Optional] SQLDMO_VALIDATIONOPTION_TYPE ValidationOption);

		// Token: 0x06001CBE RID: 7358
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ReSynchronizeSubscription([MarshalAs(UnmanagedType.BStr)] [In] string szSubscriberName, [MarshalAs(UnmanagedType.BStr)] [In] string szSubscriberDB, [In] SQLDMO_RESYNC_TYPE ResyncType, [MarshalAs(UnmanagedType.BStr)] [In] [Optional] string szDateTime);

		// Token: 0x06001CBF RID: 7359
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ReadLastValidationDateTimes([MarshalAs(UnmanagedType.BStr)] [In] string szSubscriberName, [MarshalAs(UnmanagedType.BStr)] [In] string szSubscriberDB, [MarshalAs(UnmanagedType.BStr)] out string pszSuccessfulDateTime, [MarshalAs(UnmanagedType.BStr)] [Optional] out string pszAttemptedDateTime);

		// Token: 0x06001CC0 RID: 7360
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ReplicateUserDefinedScript([MarshalAs(UnmanagedType.BStr)] [In] string szScriptFilePath);

		// Token: 0x06001CC1 RID: 7361
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CopySnapshot([MarshalAs(UnmanagedType.BStr)] [In] string szDestinationFolder);
	}
}
