using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x0200018B RID: 395
	[Guid("10030500-E260-11CF-AE68-00AA004A34D5")]
	[ClassInterface(0)]
	[TypeLibType(2)]
	[ComImport]
	public class MergeArticleClass : _MergeArticle, MergeArticle, _MergeArticle2
	{
		// Token: 0x06001CFC RID: 7420
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern MergeArticleClass();

		// Token: 0x17000E5A RID: 3674
		// (get) Token: 0x06001CFD RID: 7421
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E5B RID: 3675
		// (get) Token: 0x06001CFE RID: 7422
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E5C RID: 3676
		// (get) Token: 0x06001CFF RID: 7423
		// (set) Token: 0x06001D00 RID: 7424
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E5D RID: 3677
		// (get) Token: 0x06001D01 RID: 7425
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E5E RID: 3678
		// (get) Token: 0x06001D02 RID: 7426
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E5F RID: 3679
		// (get) Token: 0x06001D03 RID: 7427
		// (set) Token: 0x06001D04 RID: 7428
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000E60 RID: 3680
		// (get) Token: 0x06001D05 RID: 7429
		[DispId(10)]
		public virtual extern int ID { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E61 RID: 3681
		// (get) Token: 0x06001D06 RID: 7430
		// (set) Token: 0x06001D07 RID: 7431
		[DispId(11)]
		public virtual extern string SourceObjectOwner { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000E62 RID: 3682
		// (get) Token: 0x06001D08 RID: 7432
		// (set) Token: 0x06001D09 RID: 7433
		[DispId(12)]
		public virtual extern string SourceObjectName { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000E63 RID: 3683
		// (get) Token: 0x06001D0A RID: 7434
		// (set) Token: 0x06001D0B RID: 7435
		[DispId(13)]
		public virtual extern SQLDMO_ARTSTATUS_TYPE Status { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E64 RID: 3684
		// (get) Token: 0x06001D0C RID: 7436
		// (set) Token: 0x06001D0D RID: 7437
		[DispId(14)]
		public virtual extern string Description { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000E65 RID: 3685
		// (get) Token: 0x06001D0E RID: 7438
		[DispId(15)]
		public virtual extern string ConflictTable { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000E66 RID: 3686
		// (get) Token: 0x06001D0F RID: 7439
		// (set) Token: 0x06001D10 RID: 7440
		[DispId(16)]
		public virtual extern string ArticleResolver { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000E67 RID: 3687
		// (get) Token: 0x06001D11 RID: 7441
		// (set) Token: 0x06001D12 RID: 7442
		[DispId(17)]
		public virtual extern string SubsetFilterClause { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000E68 RID: 3688
		// (get) Token: 0x06001D13 RID: 7443
		// (set) Token: 0x06001D14 RID: 7444
		[DispId(18)]
		public virtual extern SQLDMO_PREARTICLE_TYPE PreCreationMethod { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E69 RID: 3689
		// (get) Token: 0x06001D15 RID: 7445
		// (set) Token: 0x06001D16 RID: 7446
		[DispId(19)]
		public virtual extern SQLDMO_CREATIONSCRIPT_TYPE CreationScriptOptions { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E6A RID: 3690
		// (get) Token: 0x06001D17 RID: 7447
		// (set) Token: 0x06001D18 RID: 7448
		[DispId(20)]
		public virtual extern SQLDMO_ARTICLE_TYPE ArticleType { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E6B RID: 3691
		// (get) Token: 0x06001D19 RID: 7449
		// (set) Token: 0x06001D1A RID: 7450
		[DispId(21)]
		public virtual extern bool ColumnTracking { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E6C RID: 3692
		// (get) Token: 0x06001D1B RID: 7451
		// (set) Token: 0x06001D1C RID: 7452
		[DispId(23)]
		public virtual extern string CreationScriptPath { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000E6D RID: 3693
		// (get) Token: 0x06001D1D RID: 7453
		[DispId(24)]
		public virtual extern string SnapshotObjectOwner { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000E6E RID: 3694
		// (get) Token: 0x06001D1E RID: 7454
		[DispId(25)]
		public virtual extern string SnapshotObjectName { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000E6F RID: 3695
		// (get) Token: 0x06001D1F RID: 7455
		// (set) Token: 0x06001D20 RID: 7456
		[DispId(26)]
		public virtual extern string ResolverInfo { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000E70 RID: 3696
		// (get) Token: 0x06001D21 RID: 7457
		[DispId(50)]
		public virtual extern MergeSubsetFilters MergeSubsetFilters { [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001D22 RID: 7458
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x06001D23 RID: 7459
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void BeginAlter();

		// Token: 0x06001D24 RID: 7460
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DoAlter();

		// Token: 0x06001D25 RID: 7461
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CancelAlter();

		// Token: 0x06001D26 RID: 7462
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x06001D27 RID: 7463
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string ScriptDestinationObject([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Script2Type);

		// Token: 0x17000E71 RID: 3697
		// (get) Token: 0x06001D28 RID: 7464
		public virtual extern Application _MergeArticle2_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E72 RID: 3698
		// (get) Token: 0x06001D29 RID: 7465
		public virtual extern _IVSQLDMOStdObject _MergeArticle2_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E73 RID: 3699
		// (get) Token: 0x06001D2A RID: 7466
		// (set) Token: 0x06001D2B RID: 7467
		public virtual extern int _MergeArticle2_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E74 RID: 3700
		// (get) Token: 0x06001D2C RID: 7468
		public virtual extern SQLDMO_OBJECT_TYPE _MergeArticle2_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E75 RID: 3701
		// (get) Token: 0x06001D2D RID: 7469
		public virtual extern Properties _MergeArticle2_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E76 RID: 3702
		// (get) Token: 0x06001D2E RID: 7470
		// (set) Token: 0x06001D2F RID: 7471
		public virtual extern string _MergeArticle2_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000E77 RID: 3703
		// (get) Token: 0x06001D30 RID: 7472
		public virtual extern int _MergeArticle2_ID { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E78 RID: 3704
		// (get) Token: 0x06001D31 RID: 7473
		// (set) Token: 0x06001D32 RID: 7474
		public virtual extern string _MergeArticle2_SourceObjectOwner { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000E79 RID: 3705
		// (get) Token: 0x06001D33 RID: 7475
		// (set) Token: 0x06001D34 RID: 7476
		public virtual extern string _MergeArticle2_SourceObjectName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000E7A RID: 3706
		// (get) Token: 0x06001D35 RID: 7477
		// (set) Token: 0x06001D36 RID: 7478
		public virtual extern SQLDMO_ARTSTATUS_TYPE _MergeArticle2_Status { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E7B RID: 3707
		// (get) Token: 0x06001D37 RID: 7479
		// (set) Token: 0x06001D38 RID: 7480
		public virtual extern string _MergeArticle2_Description { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000E7C RID: 3708
		// (get) Token: 0x06001D39 RID: 7481
		public virtual extern string _MergeArticle2_ConflictTable { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000E7D RID: 3709
		// (get) Token: 0x06001D3A RID: 7482
		// (set) Token: 0x06001D3B RID: 7483
		public virtual extern string _MergeArticle2_ArticleResolver { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000E7E RID: 3710
		// (get) Token: 0x06001D3C RID: 7484
		// (set) Token: 0x06001D3D RID: 7485
		public virtual extern string _MergeArticle2_SubsetFilterClause { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000E7F RID: 3711
		// (get) Token: 0x06001D3E RID: 7486
		// (set) Token: 0x06001D3F RID: 7487
		public virtual extern SQLDMO_PREARTICLE_TYPE _MergeArticle2_PreCreationMethod { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E80 RID: 3712
		// (get) Token: 0x06001D40 RID: 7488
		// (set) Token: 0x06001D41 RID: 7489
		public virtual extern SQLDMO_CREATIONSCRIPT_TYPE _MergeArticle2_CreationScriptOptions { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E81 RID: 3713
		// (get) Token: 0x06001D42 RID: 7490
		// (set) Token: 0x06001D43 RID: 7491
		public virtual extern SQLDMO_ARTICLE_TYPE _MergeArticle2_ArticleType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E82 RID: 3714
		// (get) Token: 0x06001D44 RID: 7492
		// (set) Token: 0x06001D45 RID: 7493
		public virtual extern bool _MergeArticle2_ColumnTracking { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E83 RID: 3715
		// (get) Token: 0x06001D46 RID: 7494
		// (set) Token: 0x06001D47 RID: 7495
		public virtual extern string _MergeArticle2_CreationScriptPath { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000E84 RID: 3716
		// (get) Token: 0x06001D48 RID: 7496
		public virtual extern string _MergeArticle2_SnapshotObjectOwner { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000E85 RID: 3717
		// (get) Token: 0x06001D49 RID: 7497
		public virtual extern string _MergeArticle2_SnapshotObjectName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000E86 RID: 3718
		// (get) Token: 0x06001D4A RID: 7498
		// (set) Token: 0x06001D4B RID: 7499
		public virtual extern string _MergeArticle2_ResolverInfo { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000E87 RID: 3719
		// (get) Token: 0x06001D4C RID: 7500
		public virtual extern MergeSubsetFilters _MergeArticle2_MergeSubsetFilters { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001D4D RID: 7501
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _MergeArticle2_Remove();

		// Token: 0x06001D4E RID: 7502
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _MergeArticle2_BeginAlter();

		// Token: 0x06001D4F RID: 7503
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _MergeArticle2_DoAlter();

		// Token: 0x06001D50 RID: 7504
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _MergeArticle2_CancelAlter();

		// Token: 0x06001D51 RID: 7505
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _MergeArticle2_Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x06001D52 RID: 7506
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _MergeArticle2_ScriptDestinationObject([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Script2Type);

		// Token: 0x17000E88 RID: 3720
		// (get) Token: 0x06001D53 RID: 7507
		// (set) Token: 0x06001D54 RID: 7508
		public virtual extern string DestinationOwnerName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000E89 RID: 3721
		// (get) Token: 0x06001D55 RID: 7509
		// (set) Token: 0x06001D56 RID: 7510
		public virtual extern bool AutoIdentityRange { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E8A RID: 3722
		// (get) Token: 0x06001D57 RID: 7511
		// (set) Token: 0x06001D58 RID: 7512
		public virtual extern string PublisherIdentityRangeSize { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000E8B RID: 3723
		// (get) Token: 0x06001D59 RID: 7513
		// (set) Token: 0x06001D5A RID: 7514
		public virtual extern string SubscriberIdentityRangeSize { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000E8C RID: 3724
		// (get) Token: 0x06001D5B RID: 7515
		// (set) Token: 0x06001D5C RID: 7516
		public virtual extern int IdentityRangeThreshold { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E8D RID: 3725
		// (get) Token: 0x06001D5D RID: 7517
		// (set) Token: 0x06001D5E RID: 7518
		public virtual extern SQLDMO_VERIFYSIGNATURE_TYPE VerifyResolverSignature { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E8E RID: 3726
		// (get) Token: 0x06001D5F RID: 7519
		// (set) Token: 0x06001D60 RID: 7520
		public virtual extern string DestinationObjectName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000E8F RID: 3727
		// (get) Token: 0x06001D61 RID: 7521
		// (set) Token: 0x06001D62 RID: 7522
		public virtual extern bool AllowInteractiveResolver { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E90 RID: 3728
		// (get) Token: 0x06001D63 RID: 7523
		// (set) Token: 0x06001D64 RID: 7524
		public virtual extern bool MultipleColumnUpdate { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E91 RID: 3729
		// (get) Token: 0x06001D65 RID: 7525
		// (set) Token: 0x06001D66 RID: 7526
		public virtual extern SQLDMO_CHECKPERMISSIONS_TYPE CheckPermissions { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001D67 RID: 7527
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList ListReplicatedColumns();

		// Token: 0x06001D68 RID: 7528
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void AddReplicatedColumns([MarshalAs(UnmanagedType.BStr)] [In] string Columns);

		// Token: 0x06001D69 RID: 7529
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RemoveReplicatedColumns([MarshalAs(UnmanagedType.BStr)] [In] string Columns);

		// Token: 0x06001D6A RID: 7530
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string ScriptDestinationObject2([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Script2Type, [MarshalAs(UnmanagedType.BStr)] [In] [Optional] string bstrDestinationObject);
	}
}
