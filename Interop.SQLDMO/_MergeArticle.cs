using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x0200018D RID: 397
	[TypeLibType(4288)]
	[Guid("10030506-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface _MergeArticle : _IVSQLDMOStdObject
	{
		// Token: 0x17000E92 RID: 3730
		// (get) Token: 0x06001D6B RID: 7531
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E93 RID: 3731
		// (get) Token: 0x06001D6C RID: 7532
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E94 RID: 3732
		// (get) Token: 0x06001D6D RID: 7533
		// (set) Token: 0x06001D6E RID: 7534
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E95 RID: 3733
		// (get) Token: 0x06001D6F RID: 7535
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E96 RID: 3734
		// (get) Token: 0x06001D70 RID: 7536
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E97 RID: 3735
		// (get) Token: 0x06001D71 RID: 7537
		// (set) Token: 0x06001D72 RID: 7538
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000E98 RID: 3736
		// (get) Token: 0x06001D73 RID: 7539
		[DispId(10)]
		int ID { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E99 RID: 3737
		// (get) Token: 0x06001D74 RID: 7540
		// (set) Token: 0x06001D75 RID: 7541
		[DispId(11)]
		string SourceObjectOwner { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000E9A RID: 3738
		// (get) Token: 0x06001D76 RID: 7542
		// (set) Token: 0x06001D77 RID: 7543
		[DispId(12)]
		string SourceObjectName { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000E9B RID: 3739
		// (get) Token: 0x06001D78 RID: 7544
		// (set) Token: 0x06001D79 RID: 7545
		[DispId(13)]
		SQLDMO_ARTSTATUS_TYPE Status { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E9C RID: 3740
		// (get) Token: 0x06001D7A RID: 7546
		// (set) Token: 0x06001D7B RID: 7547
		[DispId(14)]
		string Description { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000E9D RID: 3741
		// (get) Token: 0x06001D7C RID: 7548
		[DispId(15)]
		string ConflictTable { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000E9E RID: 3742
		// (get) Token: 0x06001D7D RID: 7549
		// (set) Token: 0x06001D7E RID: 7550
		[DispId(16)]
		string ArticleResolver { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000E9F RID: 3743
		// (get) Token: 0x06001D7F RID: 7551
		// (set) Token: 0x06001D80 RID: 7552
		[DispId(17)]
		string SubsetFilterClause { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000EA0 RID: 3744
		// (get) Token: 0x06001D81 RID: 7553
		// (set) Token: 0x06001D82 RID: 7554
		[DispId(18)]
		SQLDMO_PREARTICLE_TYPE PreCreationMethod { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EA1 RID: 3745
		// (get) Token: 0x06001D83 RID: 7555
		// (set) Token: 0x06001D84 RID: 7556
		[DispId(19)]
		SQLDMO_CREATIONSCRIPT_TYPE CreationScriptOptions { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EA2 RID: 3746
		// (get) Token: 0x06001D85 RID: 7557
		// (set) Token: 0x06001D86 RID: 7558
		[DispId(20)]
		SQLDMO_ARTICLE_TYPE ArticleType { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EA3 RID: 3747
		// (get) Token: 0x06001D87 RID: 7559
		// (set) Token: 0x06001D88 RID: 7560
		[DispId(21)]
		bool ColumnTracking { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EA4 RID: 3748
		// (get) Token: 0x06001D89 RID: 7561
		// (set) Token: 0x06001D8A RID: 7562
		[DispId(23)]
		string CreationScriptPath { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000EA5 RID: 3749
		// (get) Token: 0x06001D8B RID: 7563
		[DispId(24)]
		string SnapshotObjectOwner { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000EA6 RID: 3750
		// (get) Token: 0x06001D8C RID: 7564
		[DispId(25)]
		string SnapshotObjectName { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000EA7 RID: 3751
		// (get) Token: 0x06001D8D RID: 7565
		// (set) Token: 0x06001D8E RID: 7566
		[DispId(26)]
		string ResolverInfo { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000EA8 RID: 3752
		// (get) Token: 0x06001D8F RID: 7567
		[DispId(50)]
		MergeSubsetFilters MergeSubsetFilters { [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001D90 RID: 7568
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();

		// Token: 0x06001D91 RID: 7569
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeginAlter();

		// Token: 0x06001D92 RID: 7570
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DoAlter();

		// Token: 0x06001D93 RID: 7571
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CancelAlter();

		// Token: 0x06001D94 RID: 7572
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x06001D95 RID: 7573
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string ScriptDestinationObject([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Script2Type);
	}
}
