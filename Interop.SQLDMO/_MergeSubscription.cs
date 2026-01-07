using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000196 RID: 406
	[Guid("10030606-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(4288)]
	[ComImport]
	public interface _MergeSubscription : _IVSQLDMOStdObject
	{
		// Token: 0x17000F0D RID: 3853
		// (get) Token: 0x06001E5D RID: 7773
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F0E RID: 3854
		// (get) Token: 0x06001E5E RID: 7774
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F0F RID: 3855
		// (get) Token: 0x06001E5F RID: 7775
		// (set) Token: 0x06001E60 RID: 7776
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F10 RID: 3856
		// (get) Token: 0x06001E61 RID: 7777
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F11 RID: 3857
		// (get) Token: 0x06001E62 RID: 7778
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F12 RID: 3858
		// (get) Token: 0x06001E63 RID: 7779
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000F13 RID: 3859
		// (get) Token: 0x06001E64 RID: 7780
		// (set) Token: 0x06001E65 RID: 7781
		[DispId(10)]
		string Subscriber { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000F14 RID: 3860
		// (get) Token: 0x06001E66 RID: 7782
		// (set) Token: 0x06001E67 RID: 7783
		[DispId(11)]
		string SubscriptionDB { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000F15 RID: 3861
		// (get) Token: 0x06001E68 RID: 7784
		// (set) Token: 0x06001E69 RID: 7785
		[DispId(12)]
		SQLDMO_SUBSTATUS_TYPE Status { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F16 RID: 3862
		// (get) Token: 0x06001E6A RID: 7786
		// (set) Token: 0x06001E6B RID: 7787
		[DispId(13)]
		SQLDMO_MERGESUBSCRIBER_TYPE SubscriberType { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F17 RID: 3863
		// (get) Token: 0x06001E6C RID: 7788
		// (set) Token: 0x06001E6D RID: 7789
		[DispId(14)]
		float Priority { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F18 RID: 3864
		// (get) Token: 0x06001E6E RID: 7790
		[DispId(15)]
		Schedule MergeSchedule { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F19 RID: 3865
		// (get) Token: 0x06001E6F RID: 7791
		// (set) Token: 0x06001E70 RID: 7792
		[DispId(16)]
		SQLDMO_SUBSYNC_TYPE SyncType { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F1A RID: 3866
		// (get) Token: 0x06001E71 RID: 7793
		[DispId(17)]
		SQLDMO_SUBSCRIPTION_TYPE SubscriptionType { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F1B RID: 3867
		// (get) Token: 0x06001E72 RID: 7794
		[DispId(18)]
		string MergeJobID { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000F1C RID: 3868
		// (get) Token: 0x06001E73 RID: 7795
		// (set) Token: 0x06001E74 RID: 7796
		[DispId(19)]
		string Description { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000F1D RID: 3869
		// (set) Token: 0x06001E75 RID: 7797
		[DispId(20)]
		bool EnabledForSyncMgr { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001E76 RID: 7798
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();

		// Token: 0x06001E77 RID: 7799
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeginAlter();

		// Token: 0x06001E78 RID: 7800
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DoAlter();

		// Token: 0x06001E79 RID: 7801
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CancelAlter();

		// Token: 0x06001E7A RID: 7802
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x06001E7B RID: 7803
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReInitialize();
	}
}
