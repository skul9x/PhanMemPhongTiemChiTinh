using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000192 RID: 402
	[Guid("10030516-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(4288)]
	[ComImport]
	public interface _MergeArticle2 : _MergeArticle
	{
		// Token: 0x17000EC2 RID: 3778
		// (get) Token: 0x06001DC9 RID: 7625
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000EC3 RID: 3779
		// (get) Token: 0x06001DCA RID: 7626
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000EC4 RID: 3780
		// (get) Token: 0x06001DCB RID: 7627
		// (set) Token: 0x06001DCC RID: 7628
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EC5 RID: 3781
		// (get) Token: 0x06001DCD RID: 7629
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EC6 RID: 3782
		// (get) Token: 0x06001DCE RID: 7630
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000EC7 RID: 3783
		// (get) Token: 0x06001DCF RID: 7631
		// (set) Token: 0x06001DD0 RID: 7632
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000EC8 RID: 3784
		// (get) Token: 0x06001DD1 RID: 7633
		[DispId(10)]
		int ID { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EC9 RID: 3785
		// (get) Token: 0x06001DD2 RID: 7634
		// (set) Token: 0x06001DD3 RID: 7635
		[DispId(11)]
		string SourceObjectOwner { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000ECA RID: 3786
		// (get) Token: 0x06001DD4 RID: 7636
		// (set) Token: 0x06001DD5 RID: 7637
		[DispId(12)]
		string SourceObjectName { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000ECB RID: 3787
		// (get) Token: 0x06001DD6 RID: 7638
		// (set) Token: 0x06001DD7 RID: 7639
		[DispId(13)]
		SQLDMO_ARTSTATUS_TYPE Status { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000ECC RID: 3788
		// (get) Token: 0x06001DD8 RID: 7640
		// (set) Token: 0x06001DD9 RID: 7641
		[DispId(14)]
		string Description { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000ECD RID: 3789
		// (get) Token: 0x06001DDA RID: 7642
		[DispId(15)]
		string ConflictTable { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000ECE RID: 3790
		// (get) Token: 0x06001DDB RID: 7643
		// (set) Token: 0x06001DDC RID: 7644
		[DispId(16)]
		string ArticleResolver { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000ECF RID: 3791
		// (get) Token: 0x06001DDD RID: 7645
		// (set) Token: 0x06001DDE RID: 7646
		[DispId(17)]
		string SubsetFilterClause { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000ED0 RID: 3792
		// (get) Token: 0x06001DDF RID: 7647
		// (set) Token: 0x06001DE0 RID: 7648
		[DispId(18)]
		SQLDMO_PREARTICLE_TYPE PreCreationMethod { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000ED1 RID: 3793
		// (get) Token: 0x06001DE1 RID: 7649
		// (set) Token: 0x06001DE2 RID: 7650
		[DispId(19)]
		SQLDMO_CREATIONSCRIPT_TYPE CreationScriptOptions { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000ED2 RID: 3794
		// (get) Token: 0x06001DE3 RID: 7651
		// (set) Token: 0x06001DE4 RID: 7652
		[DispId(20)]
		SQLDMO_ARTICLE_TYPE ArticleType { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000ED3 RID: 3795
		// (get) Token: 0x06001DE5 RID: 7653
		// (set) Token: 0x06001DE6 RID: 7654
		[DispId(21)]
		bool ColumnTracking { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000ED4 RID: 3796
		// (get) Token: 0x06001DE7 RID: 7655
		// (set) Token: 0x06001DE8 RID: 7656
		[DispId(23)]
		string CreationScriptPath { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000ED5 RID: 3797
		// (get) Token: 0x06001DE9 RID: 7657
		[DispId(24)]
		string SnapshotObjectOwner { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000ED6 RID: 3798
		// (get) Token: 0x06001DEA RID: 7658
		[DispId(25)]
		string SnapshotObjectName { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000ED7 RID: 3799
		// (get) Token: 0x06001DEB RID: 7659
		// (set) Token: 0x06001DEC RID: 7660
		[DispId(26)]
		string ResolverInfo { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000ED8 RID: 3800
		// (get) Token: 0x06001DED RID: 7661
		[DispId(50)]
		MergeSubsetFilters MergeSubsetFilters { [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001DEE RID: 7662
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();

		// Token: 0x06001DEF RID: 7663
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeginAlter();

		// Token: 0x06001DF0 RID: 7664
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DoAlter();

		// Token: 0x06001DF1 RID: 7665
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CancelAlter();

		// Token: 0x06001DF2 RID: 7666
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x06001DF3 RID: 7667
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string ScriptDestinationObject([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Script2Type);

		// Token: 0x17000ED9 RID: 3801
		// (get) Token: 0x06001DF4 RID: 7668
		// (set) Token: 0x06001DF5 RID: 7669
		[DispId(27)]
		string DestinationOwnerName { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000EDA RID: 3802
		// (get) Token: 0x06001DF6 RID: 7670
		// (set) Token: 0x06001DF7 RID: 7671
		[DispId(28)]
		bool AutoIdentityRange { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EDB RID: 3803
		// (get) Token: 0x06001DF8 RID: 7672
		// (set) Token: 0x06001DF9 RID: 7673
		[DispId(29)]
		string PublisherIdentityRangeSize { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000EDC RID: 3804
		// (get) Token: 0x06001DFA RID: 7674
		// (set) Token: 0x06001DFB RID: 7675
		[DispId(30)]
		string SubscriberIdentityRangeSize { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000EDD RID: 3805
		// (get) Token: 0x06001DFC RID: 7676
		// (set) Token: 0x06001DFD RID: 7677
		[DispId(31)]
		int IdentityRangeThreshold { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EDE RID: 3806
		// (get) Token: 0x06001DFE RID: 7678
		// (set) Token: 0x06001DFF RID: 7679
		[DispId(32)]
		SQLDMO_VERIFYSIGNATURE_TYPE VerifyResolverSignature { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EDF RID: 3807
		// (get) Token: 0x06001E00 RID: 7680
		// (set) Token: 0x06001E01 RID: 7681
		[DispId(33)]
		string DestinationObjectName { [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000EE0 RID: 3808
		// (get) Token: 0x06001E02 RID: 7682
		// (set) Token: 0x06001E03 RID: 7683
		[DispId(34)]
		bool AllowInteractiveResolver { [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EE1 RID: 3809
		// (get) Token: 0x06001E04 RID: 7684
		// (set) Token: 0x06001E05 RID: 7685
		[DispId(35)]
		bool MultipleColumnUpdate { [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EE2 RID: 3810
		// (get) Token: 0x06001E06 RID: 7686
		// (set) Token: 0x06001E07 RID: 7687
		[DispId(36)]
		SQLDMO_CHECKPERMISSIONS_TYPE CheckPermissions { [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001E08 RID: 7688
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SQLObjectList ListReplicatedColumns();

		// Token: 0x06001E09 RID: 7689
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddReplicatedColumns([MarshalAs(UnmanagedType.BStr)] [In] string Columns);

		// Token: 0x06001E0A RID: 7690
		[DispId(111)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RemoveReplicatedColumns([MarshalAs(UnmanagedType.BStr)] [In] string Columns);

		// Token: 0x06001E0B RID: 7691
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string ScriptDestinationObject2([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Script2Type, [MarshalAs(UnmanagedType.BStr)] [In] [Optional] string bstrDestinationObject);
	}
}
