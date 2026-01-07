using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000182 RID: 386
	[TypeLibType(4288)]
	[Guid("10030306-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface _TransSubscription : _IVSQLDMOStdObject
	{
		// Token: 0x17000D97 RID: 3479
		// (get) Token: 0x06001B5F RID: 7007
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D98 RID: 3480
		// (get) Token: 0x06001B60 RID: 7008
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D99 RID: 3481
		// (get) Token: 0x06001B61 RID: 7009
		// (set) Token: 0x06001B62 RID: 7010
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D9A RID: 3482
		// (get) Token: 0x06001B63 RID: 7011
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D9B RID: 3483
		// (get) Token: 0x06001B64 RID: 7012
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D9C RID: 3484
		// (get) Token: 0x06001B65 RID: 7013
		// (set) Token: 0x06001B66 RID: 7014
		[DispId(9)]
		string Subscriber { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D9D RID: 3485
		// (get) Token: 0x06001B67 RID: 7015
		// (set) Token: 0x06001B68 RID: 7016
		[DispId(10)]
		string SubscriptionDB { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D9E RID: 3486
		// (get) Token: 0x06001B69 RID: 7017
		// (set) Token: 0x06001B6A RID: 7018
		[DispId(11)]
		SQLDMO_SUBSYNC_TYPE SyncType { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D9F RID: 3487
		// (get) Token: 0x06001B6B RID: 7019
		// (set) Token: 0x06001B6C RID: 7020
		[DispId(12)]
		SQLDMO_SUBSTATUS_TYPE Status { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DA0 RID: 3488
		// (get) Token: 0x06001B6D RID: 7021
		[DispId(13)]
		bool FullSubscription { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DA1 RID: 3489
		// (get) Token: 0x06001B6E RID: 7022
		[DispId(14)]
		Schedule DistributionSchedule { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DA2 RID: 3490
		// (get) Token: 0x06001B6F RID: 7023
		[DispId(15)]
		string Name { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000DA3 RID: 3491
		// (get) Token: 0x06001B70 RID: 7024
		[DispId(16)]
		SQLDMO_SUBSCRIPTION_TYPE SubscriptionType { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DA4 RID: 3492
		// (get) Token: 0x06001B71 RID: 7025
		// (set) Token: 0x06001B72 RID: 7026
		[DispId(17)]
		SQLDMO_TRANSUBSCRIBER_TYPE SubscriberType { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DA5 RID: 3493
		// (get) Token: 0x06001B73 RID: 7027
		[DispId(19)]
		string DistributionJobID { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000DA6 RID: 3494
		// (set) Token: 0x06001B74 RID: 7028
		[DispId(20)]
		bool EnabledForSyncMgr { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001B75 RID: 7029
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();

		// Token: 0x06001B76 RID: 7030
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeginAlter();

		// Token: 0x06001B77 RID: 7031
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DoAlter();

		// Token: 0x06001B78 RID: 7032
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CancelAlter();

		// Token: 0x06001B79 RID: 7033
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x06001B7A RID: 7034
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReInitialize();
	}
}
