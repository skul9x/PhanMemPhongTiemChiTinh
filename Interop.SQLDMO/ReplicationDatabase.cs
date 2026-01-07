using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000172 RID: 370
	[Guid("10030A06-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(4288)]
	[ComImport]
	public interface ReplicationDatabase : _IVSQLDMOStdObject
	{
		// Token: 0x17000C92 RID: 3218
		// (get) Token: 0x0600195D RID: 6493
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C93 RID: 3219
		// (get) Token: 0x0600195E RID: 6494
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C94 RID: 3220
		// (get) Token: 0x0600195F RID: 6495
		// (set) Token: 0x06001960 RID: 6496
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C95 RID: 3221
		// (get) Token: 0x06001961 RID: 6497
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C96 RID: 3222
		// (get) Token: 0x06001962 RID: 6498
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C97 RID: 3223
		// (get) Token: 0x06001963 RID: 6499
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000C98 RID: 3224
		// (get) Token: 0x06001964 RID: 6500
		// (set) Token: 0x06001965 RID: 6501
		[DispId(10)]
		bool EnableTransPublishing { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C99 RID: 3225
		// (get) Token: 0x06001966 RID: 6502
		// (set) Token: 0x06001967 RID: 6503
		[DispId(11)]
		bool EnableMergePublishing { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C9A RID: 3226
		// (get) Token: 0x06001968 RID: 6504
		[DispId(12)]
		bool DBOwner { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C9B RID: 3227
		// (get) Token: 0x06001969 RID: 6505
		[DispId(13)]
		bool AllowMergePublication { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C9C RID: 3228
		// (get) Token: 0x0600196A RID: 6506
		[DispId(50)]
		ReplicationTables ReplicationTables { [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C9D RID: 3229
		// (get) Token: 0x0600196B RID: 6507
		[DispId(51)]
		ReplicationStoredProcedures ReplicationStoredProcedures { [DispId(51)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C9E RID: 3230
		// (get) Token: 0x0600196C RID: 6508
		[DispId(52)]
		TransPublications TransPublications { [DispId(52)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C9F RID: 3231
		// (get) Token: 0x0600196D RID: 6509
		[DispId(53)]
		MergePublications MergePublications { [DispId(53)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CA0 RID: 3232
		// (get) Token: 0x0600196E RID: 6510
		[DispId(54)]
		TransPullSubscriptions TransPullSubscriptions { [DispId(54)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CA1 RID: 3233
		// (get) Token: 0x0600196F RID: 6511
		[DispId(55)]
		MergePullSubscriptions MergePullSubscriptions { [DispId(55)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001970 RID: 6512
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EnableTransSubscription([MarshalAs(UnmanagedType.BStr)] [In] string Subscriber, [MarshalAs(UnmanagedType.BStr)] [In] string SubscriptionDatabase, [MarshalAs(UnmanagedType.BStr)] [In] string PublicationName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SubscriptionType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SyncType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SubscriberType);

		// Token: 0x06001971 RID: 6513
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DisableTransSubscription([MarshalAs(UnmanagedType.BStr)] [In] string Subscriber, [MarshalAs(UnmanagedType.BStr)] [In] string SubscriptionDatabase, [MarshalAs(UnmanagedType.BStr)] [In] string PublicationName);

		// Token: 0x06001972 RID: 6514
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EnableMergeSubscription([MarshalAs(UnmanagedType.BStr)] [In] string Subscriber, [MarshalAs(UnmanagedType.BStr)] [In] string SubscriptionDatabase, [MarshalAs(UnmanagedType.BStr)] [In] string PublicationName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SubscriptionType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SyncType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SubscriberType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SubscriptionPriority);

		// Token: 0x06001973 RID: 6515
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DisableMergeSubscription([MarshalAs(UnmanagedType.BStr)] [In] string Subscriber, [MarshalAs(UnmanagedType.BStr)] [In] string SubscriptionDatabase, [MarshalAs(UnmanagedType.BStr)] [In] string PublicationName);

		// Token: 0x06001974 RID: 6516
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x06001975 RID: 6517
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RefreshChildren();

		// Token: 0x06001976 RID: 6518
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumConflictTables([MarshalAs(UnmanagedType.BStr)] [In] [Optional] string Publication);

		// Token: 0x06001977 RID: 6519
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumInitialAccesses();
	}
}
