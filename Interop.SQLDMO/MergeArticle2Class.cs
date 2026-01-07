using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000213 RID: 531
	[Guid("100305C1-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(2)]
	[ClassInterface(0)]
	[ComImport]
	public class MergeArticle2Class : _MergeArticle2, MergeArticle2, _MergeArticle
	{
		// Token: 0x06003082 RID: 12418
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern MergeArticle2Class();

		// Token: 0x1700181A RID: 6170
		// (get) Token: 0x06003083 RID: 12419
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700181B RID: 6171
		// (get) Token: 0x06003084 RID: 12420
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700181C RID: 6172
		// (get) Token: 0x06003085 RID: 12421
		// (set) Token: 0x06003086 RID: 12422
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700181D RID: 6173
		// (get) Token: 0x06003087 RID: 12423
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700181E RID: 6174
		// (get) Token: 0x06003088 RID: 12424
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700181F RID: 6175
		// (get) Token: 0x06003089 RID: 12425
		// (set) Token: 0x0600308A RID: 12426
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001820 RID: 6176
		// (get) Token: 0x0600308B RID: 12427
		[DispId(10)]
		public virtual extern int ID { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001821 RID: 6177
		// (get) Token: 0x0600308C RID: 12428
		// (set) Token: 0x0600308D RID: 12429
		[DispId(11)]
		public virtual extern string SourceObjectOwner { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001822 RID: 6178
		// (get) Token: 0x0600308E RID: 12430
		// (set) Token: 0x0600308F RID: 12431
		[DispId(12)]
		public virtual extern string SourceObjectName { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001823 RID: 6179
		// (get) Token: 0x06003090 RID: 12432
		// (set) Token: 0x06003091 RID: 12433
		[DispId(13)]
		public virtual extern SQLDMO_ARTSTATUS_TYPE Status { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001824 RID: 6180
		// (get) Token: 0x06003092 RID: 12434
		// (set) Token: 0x06003093 RID: 12435
		[DispId(14)]
		public virtual extern string Description { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001825 RID: 6181
		// (get) Token: 0x06003094 RID: 12436
		[DispId(15)]
		public virtual extern string ConflictTable { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001826 RID: 6182
		// (get) Token: 0x06003095 RID: 12437
		// (set) Token: 0x06003096 RID: 12438
		[DispId(16)]
		public virtual extern string ArticleResolver { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001827 RID: 6183
		// (get) Token: 0x06003097 RID: 12439
		// (set) Token: 0x06003098 RID: 12440
		[DispId(17)]
		public virtual extern string SubsetFilterClause { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001828 RID: 6184
		// (get) Token: 0x06003099 RID: 12441
		// (set) Token: 0x0600309A RID: 12442
		[DispId(18)]
		public virtual extern SQLDMO_PREARTICLE_TYPE PreCreationMethod { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001829 RID: 6185
		// (get) Token: 0x0600309B RID: 12443
		// (set) Token: 0x0600309C RID: 12444
		[DispId(19)]
		public virtual extern SQLDMO_CREATIONSCRIPT_TYPE CreationScriptOptions { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700182A RID: 6186
		// (get) Token: 0x0600309D RID: 12445
		// (set) Token: 0x0600309E RID: 12446
		[DispId(20)]
		public virtual extern SQLDMO_ARTICLE_TYPE ArticleType { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700182B RID: 6187
		// (get) Token: 0x0600309F RID: 12447
		// (set) Token: 0x060030A0 RID: 12448
		[DispId(21)]
		public virtual extern bool ColumnTracking { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700182C RID: 6188
		// (get) Token: 0x060030A1 RID: 12449
		// (set) Token: 0x060030A2 RID: 12450
		[DispId(23)]
		public virtual extern string CreationScriptPath { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700182D RID: 6189
		// (get) Token: 0x060030A3 RID: 12451
		[DispId(24)]
		public virtual extern string SnapshotObjectOwner { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700182E RID: 6190
		// (get) Token: 0x060030A4 RID: 12452
		[DispId(25)]
		public virtual extern string SnapshotObjectName { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700182F RID: 6191
		// (get) Token: 0x060030A5 RID: 12453
		// (set) Token: 0x060030A6 RID: 12454
		[DispId(26)]
		public virtual extern string ResolverInfo { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001830 RID: 6192
		// (get) Token: 0x060030A7 RID: 12455
		[DispId(50)]
		public virtual extern MergeSubsetFilters MergeSubsetFilters { [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060030A8 RID: 12456
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x060030A9 RID: 12457
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void BeginAlter();

		// Token: 0x060030AA RID: 12458
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DoAlter();

		// Token: 0x060030AB RID: 12459
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CancelAlter();

		// Token: 0x060030AC RID: 12460
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x060030AD RID: 12461
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string ScriptDestinationObject([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Script2Type);

		// Token: 0x17001831 RID: 6193
		// (get) Token: 0x060030AE RID: 12462
		// (set) Token: 0x060030AF RID: 12463
		[DispId(27)]
		public virtual extern string DestinationOwnerName { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001832 RID: 6194
		// (get) Token: 0x060030B0 RID: 12464
		// (set) Token: 0x060030B1 RID: 12465
		[DispId(28)]
		public virtual extern bool AutoIdentityRange { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001833 RID: 6195
		// (get) Token: 0x060030B2 RID: 12466
		// (set) Token: 0x060030B3 RID: 12467
		[DispId(29)]
		public virtual extern string PublisherIdentityRangeSize { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001834 RID: 6196
		// (get) Token: 0x060030B4 RID: 12468
		// (set) Token: 0x060030B5 RID: 12469
		[DispId(30)]
		public virtual extern string SubscriberIdentityRangeSize { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001835 RID: 6197
		// (get) Token: 0x060030B6 RID: 12470
		// (set) Token: 0x060030B7 RID: 12471
		[DispId(31)]
		public virtual extern int IdentityRangeThreshold { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001836 RID: 6198
		// (get) Token: 0x060030B8 RID: 12472
		// (set) Token: 0x060030B9 RID: 12473
		[DispId(32)]
		public virtual extern SQLDMO_VERIFYSIGNATURE_TYPE VerifyResolverSignature { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001837 RID: 6199
		// (get) Token: 0x060030BA RID: 12474
		// (set) Token: 0x060030BB RID: 12475
		[DispId(33)]
		public virtual extern string DestinationObjectName { [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001838 RID: 6200
		// (get) Token: 0x060030BC RID: 12476
		// (set) Token: 0x060030BD RID: 12477
		[DispId(34)]
		public virtual extern bool AllowInteractiveResolver { [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001839 RID: 6201
		// (get) Token: 0x060030BE RID: 12478
		// (set) Token: 0x060030BF RID: 12479
		[DispId(35)]
		public virtual extern bool MultipleColumnUpdate { [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700183A RID: 6202
		// (get) Token: 0x060030C0 RID: 12480
		// (set) Token: 0x060030C1 RID: 12481
		[DispId(36)]
		public virtual extern SQLDMO_CHECKPERMISSIONS_TYPE CheckPermissions { [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060030C2 RID: 12482
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList ListReplicatedColumns();

		// Token: 0x060030C3 RID: 12483
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void AddReplicatedColumns([MarshalAs(UnmanagedType.BStr)] [In] string Columns);

		// Token: 0x060030C4 RID: 12484
		[DispId(111)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RemoveReplicatedColumns([MarshalAs(UnmanagedType.BStr)] [In] string Columns);

		// Token: 0x060030C5 RID: 12485
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string ScriptDestinationObject2([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Script2Type, [MarshalAs(UnmanagedType.BStr)] [In] [Optional] string bstrDestinationObject);

		// Token: 0x1700183B RID: 6203
		// (get) Token: 0x060030C6 RID: 12486
		public virtual extern Application _MergeArticle_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700183C RID: 6204
		// (get) Token: 0x060030C7 RID: 12487
		public virtual extern _IVSQLDMOStdObject _MergeArticle_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700183D RID: 6205
		// (get) Token: 0x060030C8 RID: 12488
		// (set) Token: 0x060030C9 RID: 12489
		public virtual extern int _MergeArticle_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700183E RID: 6206
		// (get) Token: 0x060030CA RID: 12490
		public virtual extern SQLDMO_OBJECT_TYPE _MergeArticle_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700183F RID: 6207
		// (get) Token: 0x060030CB RID: 12491
		public virtual extern Properties _MergeArticle_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001840 RID: 6208
		// (get) Token: 0x060030CC RID: 12492
		// (set) Token: 0x060030CD RID: 12493
		public virtual extern string _MergeArticle_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001841 RID: 6209
		// (get) Token: 0x060030CE RID: 12494
		public virtual extern int _MergeArticle_ID { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001842 RID: 6210
		// (get) Token: 0x060030CF RID: 12495
		// (set) Token: 0x060030D0 RID: 12496
		public virtual extern string _MergeArticle_SourceObjectOwner { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001843 RID: 6211
		// (get) Token: 0x060030D1 RID: 12497
		// (set) Token: 0x060030D2 RID: 12498
		public virtual extern string _MergeArticle_SourceObjectName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001844 RID: 6212
		// (get) Token: 0x060030D3 RID: 12499
		// (set) Token: 0x060030D4 RID: 12500
		public virtual extern SQLDMO_ARTSTATUS_TYPE _MergeArticle_Status { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001845 RID: 6213
		// (get) Token: 0x060030D5 RID: 12501
		// (set) Token: 0x060030D6 RID: 12502
		public virtual extern string _MergeArticle_Description { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001846 RID: 6214
		// (get) Token: 0x060030D7 RID: 12503
		public virtual extern string _MergeArticle_ConflictTable { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001847 RID: 6215
		// (get) Token: 0x060030D8 RID: 12504
		// (set) Token: 0x060030D9 RID: 12505
		public virtual extern string _MergeArticle_ArticleResolver { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001848 RID: 6216
		// (get) Token: 0x060030DA RID: 12506
		// (set) Token: 0x060030DB RID: 12507
		public virtual extern string _MergeArticle_SubsetFilterClause { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001849 RID: 6217
		// (get) Token: 0x060030DC RID: 12508
		// (set) Token: 0x060030DD RID: 12509
		public virtual extern SQLDMO_PREARTICLE_TYPE _MergeArticle_PreCreationMethod { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700184A RID: 6218
		// (get) Token: 0x060030DE RID: 12510
		// (set) Token: 0x060030DF RID: 12511
		public virtual extern SQLDMO_CREATIONSCRIPT_TYPE _MergeArticle_CreationScriptOptions { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700184B RID: 6219
		// (get) Token: 0x060030E0 RID: 12512
		// (set) Token: 0x060030E1 RID: 12513
		public virtual extern SQLDMO_ARTICLE_TYPE _MergeArticle_ArticleType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700184C RID: 6220
		// (get) Token: 0x060030E2 RID: 12514
		// (set) Token: 0x060030E3 RID: 12515
		public virtual extern bool _MergeArticle_ColumnTracking { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700184D RID: 6221
		// (get) Token: 0x060030E4 RID: 12516
		// (set) Token: 0x060030E5 RID: 12517
		public virtual extern string _MergeArticle_CreationScriptPath { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700184E RID: 6222
		// (get) Token: 0x060030E6 RID: 12518
		public virtual extern string _MergeArticle_SnapshotObjectOwner { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700184F RID: 6223
		// (get) Token: 0x060030E7 RID: 12519
		public virtual extern string _MergeArticle_SnapshotObjectName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001850 RID: 6224
		// (get) Token: 0x060030E8 RID: 12520
		// (set) Token: 0x060030E9 RID: 12521
		public virtual extern string _MergeArticle_ResolverInfo { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001851 RID: 6225
		// (get) Token: 0x060030EA RID: 12522
		public virtual extern MergeSubsetFilters _MergeArticle_MergeSubsetFilters { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060030EB RID: 12523
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _MergeArticle_Remove();

		// Token: 0x060030EC RID: 12524
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _MergeArticle_BeginAlter();

		// Token: 0x060030ED RID: 12525
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _MergeArticle_DoAlter();

		// Token: 0x060030EE RID: 12526
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _MergeArticle_CancelAlter();

		// Token: 0x060030EF RID: 12527
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _MergeArticle_Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x060030F0 RID: 12528
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _MergeArticle_ScriptDestinationObject([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Script2Type);
	}
}
