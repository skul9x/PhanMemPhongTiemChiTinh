using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000197 RID: 407
	[TypeLibType(4288)]
	[Guid("10030616-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface _MergeSubscription2 : _MergeSubscription
	{
		// Token: 0x17000F1E RID: 3870
		// (get) Token: 0x06001E7C RID: 7804
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F1F RID: 3871
		// (get) Token: 0x06001E7D RID: 7805
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F20 RID: 3872
		// (get) Token: 0x06001E7E RID: 7806
		// (set) Token: 0x06001E7F RID: 7807
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F21 RID: 3873
		// (get) Token: 0x06001E80 RID: 7808
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F22 RID: 3874
		// (get) Token: 0x06001E81 RID: 7809
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F23 RID: 3875
		// (get) Token: 0x06001E82 RID: 7810
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000F24 RID: 3876
		// (get) Token: 0x06001E83 RID: 7811
		// (set) Token: 0x06001E84 RID: 7812
		[DispId(10)]
		string Subscriber { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000F25 RID: 3877
		// (get) Token: 0x06001E85 RID: 7813
		// (set) Token: 0x06001E86 RID: 7814
		[DispId(11)]
		string SubscriptionDB { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000F26 RID: 3878
		// (get) Token: 0x06001E87 RID: 7815
		// (set) Token: 0x06001E88 RID: 7816
		[DispId(12)]
		SQLDMO_SUBSTATUS_TYPE Status { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F27 RID: 3879
		// (get) Token: 0x06001E89 RID: 7817
		// (set) Token: 0x06001E8A RID: 7818
		[DispId(13)]
		SQLDMO_MERGESUBSCRIBER_TYPE SubscriberType { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F28 RID: 3880
		// (get) Token: 0x06001E8B RID: 7819
		// (set) Token: 0x06001E8C RID: 7820
		[DispId(14)]
		float Priority { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F29 RID: 3881
		// (get) Token: 0x06001E8D RID: 7821
		[DispId(15)]
		Schedule MergeSchedule { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F2A RID: 3882
		// (get) Token: 0x06001E8E RID: 7822
		// (set) Token: 0x06001E8F RID: 7823
		[DispId(16)]
		SQLDMO_SUBSYNC_TYPE SyncType { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F2B RID: 3883
		// (get) Token: 0x06001E90 RID: 7824
		[DispId(17)]
		SQLDMO_SUBSCRIPTION_TYPE SubscriptionType { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F2C RID: 3884
		// (get) Token: 0x06001E91 RID: 7825
		[DispId(18)]
		string MergeJobID { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000F2D RID: 3885
		// (get) Token: 0x06001E92 RID: 7826
		// (set) Token: 0x06001E93 RID: 7827
		[DispId(19)]
		string Description { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000F2E RID: 3886
		// (set) Token: 0x06001E94 RID: 7828
		[DispId(20)]
		bool EnabledForSyncMgr { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001E95 RID: 7829
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();

		// Token: 0x06001E96 RID: 7830
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeginAlter();

		// Token: 0x06001E97 RID: 7831
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DoAlter();

		// Token: 0x06001E98 RID: 7832
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CancelAlter();

		// Token: 0x06001E99 RID: 7833
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x06001E9A RID: 7834
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReInitialize();

		// Token: 0x17000F2F RID: 3887
		// (get) Token: 0x06001E9B RID: 7835
		// (set) Token: 0x06001E9C RID: 7836
		[DispId(21)]
		bool AgentOffload { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F30 RID: 3888
		// (get) Token: 0x06001E9D RID: 7837
		// (set) Token: 0x06001E9E RID: 7838
		[DispId(22)]
		string AgentOffloadServer { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000F31 RID: 3889
		// (get) Token: 0x06001E9F RID: 7839
		// (set) Token: 0x06001EA0 RID: 7840
		[DispId(23)]
		bool UseInteractiveResolver { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001EA1 RID: 7841
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReInitialize2([In] [Optional] bool bUploadFirst);
	}
}
