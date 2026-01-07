using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x0200017C RID: 380
	[Guid("10030200-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(2)]
	[ClassInterface(0)]
	[ComImport]
	public class TransArticleClass : _TransArticle, TransArticle, _TransArticle2
	{
		// Token: 0x06001A63 RID: 6755
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern TransArticleClass();

		// Token: 0x17000D18 RID: 3352
		// (get) Token: 0x06001A64 RID: 6756
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D19 RID: 3353
		// (get) Token: 0x06001A65 RID: 6757
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D1A RID: 3354
		// (get) Token: 0x06001A66 RID: 6758
		// (set) Token: 0x06001A67 RID: 6759
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D1B RID: 3355
		// (get) Token: 0x06001A68 RID: 6760
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D1C RID: 3356
		// (get) Token: 0x06001A69 RID: 6761
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D1D RID: 3357
		// (get) Token: 0x06001A6A RID: 6762
		// (set) Token: 0x06001A6B RID: 6763
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D1E RID: 3358
		// (get) Token: 0x06001A6C RID: 6764
		[DispId(10)]
		public virtual extern int ID { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D1F RID: 3359
		// (get) Token: 0x06001A6D RID: 6765
		// (set) Token: 0x06001A6E RID: 6766
		[DispId(11)]
		public virtual extern string SourceObjectOwner { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D20 RID: 3360
		// (get) Token: 0x06001A6F RID: 6767
		// (set) Token: 0x06001A70 RID: 6768
		[DispId(12)]
		public virtual extern string SourceObjectName { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D21 RID: 3361
		// (get) Token: 0x06001A71 RID: 6769
		// (set) Token: 0x06001A72 RID: 6770
		[DispId(13)]
		public virtual extern string Description { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D22 RID: 3362
		// (get) Token: 0x06001A73 RID: 6771
		[DispId(14)]
		public virtual extern bool ReplicateAllColumns { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D23 RID: 3363
		// (get) Token: 0x06001A74 RID: 6772
		// (set) Token: 0x06001A75 RID: 6773
		[DispId(15)]
		public virtual extern string SnapshotObjectOwner { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D24 RID: 3364
		// (get) Token: 0x06001A76 RID: 6774
		// (set) Token: 0x06001A77 RID: 6775
		[DispId(16)]
		public virtual extern string SnapshotObjectName { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D25 RID: 3365
		// (get) Token: 0x06001A78 RID: 6776
		// (set) Token: 0x06001A79 RID: 6777
		[DispId(17)]
		public virtual extern SQLDMO_ARTICLE_TYPE ArticleType { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D26 RID: 3366
		// (get) Token: 0x06001A7A RID: 6778
		// (set) Token: 0x06001A7B RID: 6779
		[DispId(18)]
		public virtual extern string InsertCommand { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D27 RID: 3367
		// (get) Token: 0x06001A7C RID: 6780
		// (set) Token: 0x06001A7D RID: 6781
		[DispId(19)]
		public virtual extern string UpdateCommand { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D28 RID: 3368
		// (get) Token: 0x06001A7E RID: 6782
		// (set) Token: 0x06001A7F RID: 6783
		[DispId(20)]
		public virtual extern string DeleteCommand { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D29 RID: 3369
		// (get) Token: 0x06001A80 RID: 6784
		// (set) Token: 0x06001A81 RID: 6785
		[DispId(21)]
		public virtual extern string ReplicationFilterProcOwner { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D2A RID: 3370
		// (get) Token: 0x06001A82 RID: 6786
		// (set) Token: 0x06001A83 RID: 6787
		[DispId(22)]
		public virtual extern string ReplicationFilterProcName { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D2B RID: 3371
		// (get) Token: 0x06001A84 RID: 6788
		// (set) Token: 0x06001A85 RID: 6789
		[DispId(23)]
		public virtual extern string CreationScriptPath { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D2C RID: 3372
		// (get) Token: 0x06001A86 RID: 6790
		// (set) Token: 0x06001A87 RID: 6791
		[DispId(24)]
		public virtual extern string DestinationOwnerName { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D2D RID: 3373
		// (get) Token: 0x06001A88 RID: 6792
		// (set) Token: 0x06001A89 RID: 6793
		[DispId(25)]
		public virtual extern string DestinationObjectName { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D2E RID: 3374
		// (get) Token: 0x06001A8A RID: 6794
		// (set) Token: 0x06001A8B RID: 6795
		[DispId(26)]
		public virtual extern SQLDMO_PREARTICLE_TYPE PreCreationMethod { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D2F RID: 3375
		// (get) Token: 0x06001A8C RID: 6796
		// (set) Token: 0x06001A8D RID: 6797
		[DispId(27)]
		public virtual extern string FilterClause { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D30 RID: 3376
		// (get) Token: 0x06001A8E RID: 6798
		// (set) Token: 0x06001A8F RID: 6799
		[DispId(28)]
		public virtual extern SQLDMO_CREATIONSCRIPT_TYPE CreationScriptOptions { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D31 RID: 3377
		// (get) Token: 0x06001A90 RID: 6800
		// (set) Token: 0x06001A91 RID: 6801
		[DispId(29)]
		public virtual extern SQLDMO_COMMANDOPTION_TYPE CommandOptions { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D32 RID: 3378
		// (get) Token: 0x06001A92 RID: 6802
		[DispId(50)]
		public virtual extern TransSubscriptions TransSubscriptions { [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001A93 RID: 6803
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x06001A94 RID: 6804
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList ListReplicatedColumns();

		// Token: 0x06001A95 RID: 6805
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void AddReplicatedColumns([MarshalAs(UnmanagedType.BStr)] [In] string Columns);

		// Token: 0x06001A96 RID: 6806
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RemoveReplicatedColumns([MarshalAs(UnmanagedType.BStr)] [In] string Columns);

		// Token: 0x06001A97 RID: 6807
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void BeginAlter();

		// Token: 0x06001A98 RID: 6808
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DoAlter();

		// Token: 0x06001A99 RID: 6809
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CancelAlter();

		// Token: 0x06001A9A RID: 6810
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string ScriptDestinationObject([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Script2Type);

		// Token: 0x17000D33 RID: 3379
		// (get) Token: 0x06001A9B RID: 6811
		public virtual extern Application _TransArticle2_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D34 RID: 3380
		// (get) Token: 0x06001A9C RID: 6812
		public virtual extern _IVSQLDMOStdObject _TransArticle2_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D35 RID: 3381
		// (get) Token: 0x06001A9D RID: 6813
		// (set) Token: 0x06001A9E RID: 6814
		public virtual extern int _TransArticle2_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D36 RID: 3382
		// (get) Token: 0x06001A9F RID: 6815
		public virtual extern SQLDMO_OBJECT_TYPE _TransArticle2_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D37 RID: 3383
		// (get) Token: 0x06001AA0 RID: 6816
		public virtual extern Properties _TransArticle2_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D38 RID: 3384
		// (get) Token: 0x06001AA1 RID: 6817
		// (set) Token: 0x06001AA2 RID: 6818
		public virtual extern string _TransArticle2_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D39 RID: 3385
		// (get) Token: 0x06001AA3 RID: 6819
		public virtual extern int _TransArticle2_ID { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D3A RID: 3386
		// (get) Token: 0x06001AA4 RID: 6820
		// (set) Token: 0x06001AA5 RID: 6821
		public virtual extern string _TransArticle2_SourceObjectOwner { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D3B RID: 3387
		// (get) Token: 0x06001AA6 RID: 6822
		// (set) Token: 0x06001AA7 RID: 6823
		public virtual extern string _TransArticle2_SourceObjectName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D3C RID: 3388
		// (get) Token: 0x06001AA8 RID: 6824
		// (set) Token: 0x06001AA9 RID: 6825
		public virtual extern string _TransArticle2_Description { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D3D RID: 3389
		// (get) Token: 0x06001AAA RID: 6826
		public virtual extern bool _TransArticle2_ReplicateAllColumns { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D3E RID: 3390
		// (get) Token: 0x06001AAB RID: 6827
		// (set) Token: 0x06001AAC RID: 6828
		public virtual extern string _TransArticle2_SnapshotObjectOwner { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D3F RID: 3391
		// (get) Token: 0x06001AAD RID: 6829
		// (set) Token: 0x06001AAE RID: 6830
		public virtual extern string _TransArticle2_SnapshotObjectName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D40 RID: 3392
		// (get) Token: 0x06001AAF RID: 6831
		// (set) Token: 0x06001AB0 RID: 6832
		public virtual extern SQLDMO_ARTICLE_TYPE _TransArticle2_ArticleType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D41 RID: 3393
		// (get) Token: 0x06001AB1 RID: 6833
		// (set) Token: 0x06001AB2 RID: 6834
		public virtual extern string _TransArticle2_InsertCommand { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D42 RID: 3394
		// (get) Token: 0x06001AB3 RID: 6835
		// (set) Token: 0x06001AB4 RID: 6836
		public virtual extern string _TransArticle2_UpdateCommand { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D43 RID: 3395
		// (get) Token: 0x06001AB5 RID: 6837
		// (set) Token: 0x06001AB6 RID: 6838
		public virtual extern string _TransArticle2_DeleteCommand { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D44 RID: 3396
		// (get) Token: 0x06001AB7 RID: 6839
		// (set) Token: 0x06001AB8 RID: 6840
		public virtual extern string _TransArticle2_ReplicationFilterProcOwner { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D45 RID: 3397
		// (get) Token: 0x06001AB9 RID: 6841
		// (set) Token: 0x06001ABA RID: 6842
		public virtual extern string _TransArticle2_ReplicationFilterProcName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D46 RID: 3398
		// (get) Token: 0x06001ABB RID: 6843
		// (set) Token: 0x06001ABC RID: 6844
		public virtual extern string _TransArticle2_CreationScriptPath { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D47 RID: 3399
		// (get) Token: 0x06001ABD RID: 6845
		// (set) Token: 0x06001ABE RID: 6846
		public virtual extern string _TransArticle2_DestinationOwnerName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D48 RID: 3400
		// (get) Token: 0x06001ABF RID: 6847
		// (set) Token: 0x06001AC0 RID: 6848
		public virtual extern string _TransArticle2_DestinationObjectName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D49 RID: 3401
		// (get) Token: 0x06001AC1 RID: 6849
		// (set) Token: 0x06001AC2 RID: 6850
		public virtual extern SQLDMO_PREARTICLE_TYPE _TransArticle2_PreCreationMethod { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D4A RID: 3402
		// (get) Token: 0x06001AC3 RID: 6851
		// (set) Token: 0x06001AC4 RID: 6852
		public virtual extern string _TransArticle2_FilterClause { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D4B RID: 3403
		// (get) Token: 0x06001AC5 RID: 6853
		// (set) Token: 0x06001AC6 RID: 6854
		public virtual extern SQLDMO_CREATIONSCRIPT_TYPE _TransArticle2_CreationScriptOptions { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D4C RID: 3404
		// (get) Token: 0x06001AC7 RID: 6855
		// (set) Token: 0x06001AC8 RID: 6856
		public virtual extern SQLDMO_COMMANDOPTION_TYPE _TransArticle2_CommandOptions { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D4D RID: 3405
		// (get) Token: 0x06001AC9 RID: 6857
		public virtual extern TransSubscriptions _TransArticle2_TransSubscriptions { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001ACA RID: 6858
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _TransArticle2_Remove();

		// Token: 0x06001ACB RID: 6859
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList _TransArticle2_ListReplicatedColumns();

		// Token: 0x06001ACC RID: 6860
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _TransArticle2_AddReplicatedColumns([MarshalAs(UnmanagedType.BStr)] [In] string Columns);

		// Token: 0x06001ACD RID: 6861
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _TransArticle2_RemoveReplicatedColumns([MarshalAs(UnmanagedType.BStr)] [In] string Columns);

		// Token: 0x06001ACE RID: 6862
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _TransArticle2_BeginAlter();

		// Token: 0x06001ACF RID: 6863
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _TransArticle2_DoAlter();

		// Token: 0x06001AD0 RID: 6864
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _TransArticle2_CancelAlter();

		// Token: 0x06001AD1 RID: 6865
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _TransArticle2_ScriptDestinationObject([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Script2Type);

		// Token: 0x17000D4E RID: 3406
		// (get) Token: 0x06001AD2 RID: 6866
		// (set) Token: 0x06001AD3 RID: 6867
		public virtual extern bool AutoIdentityRange { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D4F RID: 3407
		// (get) Token: 0x06001AD4 RID: 6868
		// (set) Token: 0x06001AD5 RID: 6869
		public virtual extern string PublisherIdentityRangeSize { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D50 RID: 3408
		// (get) Token: 0x06001AD6 RID: 6870
		// (set) Token: 0x06001AD7 RID: 6871
		public virtual extern string SubscriberIdentityRangeSize { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D51 RID: 3409
		// (get) Token: 0x06001AD8 RID: 6872
		// (set) Token: 0x06001AD9 RID: 6873
		public virtual extern int IdentityRangeThreshold { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
