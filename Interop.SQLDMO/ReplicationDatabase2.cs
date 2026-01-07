using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000208 RID: 520
	[TypeLibType(4288)]
	[Guid("10030A16-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface ReplicationDatabase2 : ReplicationDatabase
	{
		// Token: 0x170016F2 RID: 5874
		// (get) Token: 0x06002E33 RID: 11827
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170016F3 RID: 5875
		// (get) Token: 0x06002E34 RID: 11828
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170016F4 RID: 5876
		// (get) Token: 0x06002E35 RID: 11829
		// (set) Token: 0x06002E36 RID: 11830
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170016F5 RID: 5877
		// (get) Token: 0x06002E37 RID: 11831
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170016F6 RID: 5878
		// (get) Token: 0x06002E38 RID: 11832
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170016F7 RID: 5879
		// (get) Token: 0x06002E39 RID: 11833
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170016F8 RID: 5880
		// (get) Token: 0x06002E3A RID: 11834
		// (set) Token: 0x06002E3B RID: 11835
		[DispId(10)]
		bool EnableTransPublishing { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170016F9 RID: 5881
		// (get) Token: 0x06002E3C RID: 11836
		// (set) Token: 0x06002E3D RID: 11837
		[DispId(11)]
		bool EnableMergePublishing { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170016FA RID: 5882
		// (get) Token: 0x06002E3E RID: 11838
		[DispId(12)]
		bool DBOwner { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170016FB RID: 5883
		// (get) Token: 0x06002E3F RID: 11839
		[DispId(13)]
		bool AllowMergePublication { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170016FC RID: 5884
		// (get) Token: 0x06002E40 RID: 11840
		[DispId(50)]
		ReplicationTables ReplicationTables { [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170016FD RID: 5885
		// (get) Token: 0x06002E41 RID: 11841
		[DispId(51)]
		ReplicationStoredProcedures ReplicationStoredProcedures { [DispId(51)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170016FE RID: 5886
		// (get) Token: 0x06002E42 RID: 11842
		[DispId(52)]
		TransPublications TransPublications { [DispId(52)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170016FF RID: 5887
		// (get) Token: 0x06002E43 RID: 11843
		[DispId(53)]
		MergePublications MergePublications { [DispId(53)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001700 RID: 5888
		// (get) Token: 0x06002E44 RID: 11844
		[DispId(54)]
		TransPullSubscriptions TransPullSubscriptions { [DispId(54)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001701 RID: 5889
		// (get) Token: 0x06002E45 RID: 11845
		[DispId(55)]
		MergePullSubscriptions MergePullSubscriptions { [DispId(55)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002E46 RID: 11846
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EnableTransSubscription([MarshalAs(UnmanagedType.BStr)] [In] string Subscriber, [MarshalAs(UnmanagedType.BStr)] [In] string SubscriptionDatabase, [MarshalAs(UnmanagedType.BStr)] [In] string PublicationName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SubscriptionType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SyncType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SubscriberType);

		// Token: 0x06002E47 RID: 11847
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DisableTransSubscription([MarshalAs(UnmanagedType.BStr)] [In] string Subscriber, [MarshalAs(UnmanagedType.BStr)] [In] string SubscriptionDatabase, [MarshalAs(UnmanagedType.BStr)] [In] string PublicationName);

		// Token: 0x06002E48 RID: 11848
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EnableMergeSubscription([MarshalAs(UnmanagedType.BStr)] [In] string Subscriber, [MarshalAs(UnmanagedType.BStr)] [In] string SubscriptionDatabase, [MarshalAs(UnmanagedType.BStr)] [In] string PublicationName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SubscriptionType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SyncType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SubscriberType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SubscriptionPriority);

		// Token: 0x06002E49 RID: 11849
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DisableMergeSubscription([MarshalAs(UnmanagedType.BStr)] [In] string Subscriber, [MarshalAs(UnmanagedType.BStr)] [In] string SubscriptionDatabase, [MarshalAs(UnmanagedType.BStr)] [In] string PublicationName);

		// Token: 0x06002E4A RID: 11850
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x06002E4B RID: 11851
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RefreshChildren();

		// Token: 0x06002E4C RID: 11852
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumConflictTables([MarshalAs(UnmanagedType.BStr)] [In] [Optional] string Publication);

		// Token: 0x06002E4D RID: 11853
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumInitialAccesses();

		// Token: 0x17001702 RID: 5890
		// (get) Token: 0x06002E4E RID: 11854
		[DispId(14)]
		bool DBReadOnly { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06002E4F RID: 11855
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CopySubscriptionDatabase([MarshalAs(UnmanagedType.BStr)] [In] string szFileName, [In] [Optional] bool fOverWriteExistingFile);

		// Token: 0x06002E50 RID: 11856
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		SQLDMO_REPLFAILOVER_TYPE ReadReplicationFailOverMode([MarshalAs(UnmanagedType.BStr)] [In] string szPublisher, [MarshalAs(UnmanagedType.BStr)] [In] string szPublicationDB, [MarshalAs(UnmanagedType.BStr)] [In] string szPublication);

		// Token: 0x06002E51 RID: 11857
		[DispId(111)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void WriteReplicationFailOverMode([MarshalAs(UnmanagedType.BStr)] [In] string szPublisher, [MarshalAs(UnmanagedType.BStr)] [In] string szPublicationDB, [MarshalAs(UnmanagedType.BStr)] [In] string szPublication, [In] SQLDMO_REPLFAILOVER_TYPE FailOverMode);
	}
}
