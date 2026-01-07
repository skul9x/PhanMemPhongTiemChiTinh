using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000180 RID: 384
	[TypeLibType(2)]
	[ClassInterface(0)]
	[Guid("10030300-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public class TransSubscriptionClass : _TransSubscription, TransSubscription, _TransSubscription2
	{
		// Token: 0x06001B1D RID: 6941
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern TransSubscriptionClass();

		// Token: 0x17000D72 RID: 3442
		// (get) Token: 0x06001B1E RID: 6942
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D73 RID: 3443
		// (get) Token: 0x06001B1F RID: 6943
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D74 RID: 3444
		// (get) Token: 0x06001B20 RID: 6944
		// (set) Token: 0x06001B21 RID: 6945
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D75 RID: 3445
		// (get) Token: 0x06001B22 RID: 6946
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D76 RID: 3446
		// (get) Token: 0x06001B23 RID: 6947
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D77 RID: 3447
		// (get) Token: 0x06001B24 RID: 6948
		// (set) Token: 0x06001B25 RID: 6949
		[DispId(9)]
		public virtual extern string Subscriber { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D78 RID: 3448
		// (get) Token: 0x06001B26 RID: 6950
		// (set) Token: 0x06001B27 RID: 6951
		[DispId(10)]
		public virtual extern string SubscriptionDB { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D79 RID: 3449
		// (get) Token: 0x06001B28 RID: 6952
		// (set) Token: 0x06001B29 RID: 6953
		[DispId(11)]
		public virtual extern SQLDMO_SUBSYNC_TYPE SyncType { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D7A RID: 3450
		// (get) Token: 0x06001B2A RID: 6954
		// (set) Token: 0x06001B2B RID: 6955
		[DispId(12)]
		public virtual extern SQLDMO_SUBSTATUS_TYPE Status { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D7B RID: 3451
		// (get) Token: 0x06001B2C RID: 6956
		[DispId(13)]
		public virtual extern bool FullSubscription { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D7C RID: 3452
		// (get) Token: 0x06001B2D RID: 6957
		[DispId(14)]
		public virtual extern Schedule DistributionSchedule { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D7D RID: 3453
		// (get) Token: 0x06001B2E RID: 6958
		[DispId(15)]
		public virtual extern string Name { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000D7E RID: 3454
		// (get) Token: 0x06001B2F RID: 6959
		[DispId(16)]
		public virtual extern SQLDMO_SUBSCRIPTION_TYPE SubscriptionType { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D7F RID: 3455
		// (get) Token: 0x06001B30 RID: 6960
		// (set) Token: 0x06001B31 RID: 6961
		[DispId(17)]
		public virtual extern SQLDMO_TRANSUBSCRIBER_TYPE SubscriberType { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D80 RID: 3456
		// (get) Token: 0x06001B32 RID: 6962
		[DispId(19)]
		public virtual extern string DistributionJobID { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000D81 RID: 3457
		// (set) Token: 0x06001B33 RID: 6963
		[DispId(20)]
		public virtual extern bool EnabledForSyncMgr { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001B34 RID: 6964
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x06001B35 RID: 6965
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void BeginAlter();

		// Token: 0x06001B36 RID: 6966
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DoAlter();

		// Token: 0x06001B37 RID: 6967
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CancelAlter();

		// Token: 0x06001B38 RID: 6968
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x06001B39 RID: 6969
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ReInitialize();

		// Token: 0x17000D82 RID: 3458
		// (get) Token: 0x06001B3A RID: 6970
		public virtual extern Application _TransSubscription2_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D83 RID: 3459
		// (get) Token: 0x06001B3B RID: 6971
		public virtual extern _IVSQLDMOStdObject _TransSubscription2_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D84 RID: 3460
		// (get) Token: 0x06001B3C RID: 6972
		// (set) Token: 0x06001B3D RID: 6973
		public virtual extern int _TransSubscription2_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D85 RID: 3461
		// (get) Token: 0x06001B3E RID: 6974
		public virtual extern SQLDMO_OBJECT_TYPE _TransSubscription2_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D86 RID: 3462
		// (get) Token: 0x06001B3F RID: 6975
		public virtual extern Properties _TransSubscription2_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D87 RID: 3463
		// (get) Token: 0x06001B40 RID: 6976
		// (set) Token: 0x06001B41 RID: 6977
		public virtual extern string _TransSubscription2_Subscriber { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D88 RID: 3464
		// (get) Token: 0x06001B42 RID: 6978
		// (set) Token: 0x06001B43 RID: 6979
		public virtual extern string _TransSubscription2_SubscriptionDB { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D89 RID: 3465
		// (get) Token: 0x06001B44 RID: 6980
		// (set) Token: 0x06001B45 RID: 6981
		public virtual extern SQLDMO_SUBSYNC_TYPE _TransSubscription2_SyncType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D8A RID: 3466
		// (get) Token: 0x06001B46 RID: 6982
		// (set) Token: 0x06001B47 RID: 6983
		public virtual extern SQLDMO_SUBSTATUS_TYPE _TransSubscription2_Status { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D8B RID: 3467
		// (get) Token: 0x06001B48 RID: 6984
		public virtual extern bool _TransSubscription2_FullSubscription { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D8C RID: 3468
		// (get) Token: 0x06001B49 RID: 6985
		public virtual extern Schedule _TransSubscription2_DistributionSchedule { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D8D RID: 3469
		// (get) Token: 0x06001B4A RID: 6986
		public virtual extern string _TransSubscription2_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000D8E RID: 3470
		// (get) Token: 0x06001B4B RID: 6987
		public virtual extern SQLDMO_SUBSCRIPTION_TYPE _TransSubscription2_SubscriptionType { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D8F RID: 3471
		// (get) Token: 0x06001B4C RID: 6988
		// (set) Token: 0x06001B4D RID: 6989
		public virtual extern SQLDMO_TRANSUBSCRIBER_TYPE _TransSubscription2_SubscriberType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D90 RID: 3472
		// (get) Token: 0x06001B4E RID: 6990
		public virtual extern string _TransSubscription2_DistributionJobID { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000D91 RID: 3473
		// (set) Token: 0x06001B4F RID: 6991
		public virtual extern bool _TransSubscription2_EnabledForSyncMgr { [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001B50 RID: 6992
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _TransSubscription2_Remove();

		// Token: 0x06001B51 RID: 6993
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _TransSubscription2_BeginAlter();

		// Token: 0x06001B52 RID: 6994
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _TransSubscription2_DoAlter();

		// Token: 0x06001B53 RID: 6995
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _TransSubscription2_CancelAlter();

		// Token: 0x06001B54 RID: 6996
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _TransSubscription2_Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x06001B55 RID: 6997
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _TransSubscription2_ReInitialize();

		// Token: 0x17000D92 RID: 3474
		// (get) Token: 0x06001B56 RID: 6998
		// (set) Token: 0x06001B57 RID: 6999
		public virtual extern bool AgentOffload { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D93 RID: 3475
		// (get) Token: 0x06001B58 RID: 7000
		// (set) Token: 0x06001B59 RID: 7001
		public virtual extern string AgentOffloadServer { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D94 RID: 3476
		// (get) Token: 0x06001B5A RID: 7002
		// (set) Token: 0x06001B5B RID: 7003
		public virtual extern string DTSPackageName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D95 RID: 3477
		// (set) Token: 0x06001B5C RID: 7004
		public virtual extern string DTSPackagePassword { [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D96 RID: 3478
		// (get) Token: 0x06001B5D RID: 7005
		// (set) Token: 0x06001B5E RID: 7006
		public virtual extern SQLDMO_REPLDTSLOC_TYPE DTSPackageLocation { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
