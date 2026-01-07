using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000183 RID: 387
	[TypeLibType(4288)]
	[Guid("10030316-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface _TransSubscription2 : _TransSubscription
	{
		// Token: 0x17000DA7 RID: 3495
		// (get) Token: 0x06001B7B RID: 7035
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DA8 RID: 3496
		// (get) Token: 0x06001B7C RID: 7036
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DA9 RID: 3497
		// (get) Token: 0x06001B7D RID: 7037
		// (set) Token: 0x06001B7E RID: 7038
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DAA RID: 3498
		// (get) Token: 0x06001B7F RID: 7039
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DAB RID: 3499
		// (get) Token: 0x06001B80 RID: 7040
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DAC RID: 3500
		// (get) Token: 0x06001B81 RID: 7041
		// (set) Token: 0x06001B82 RID: 7042
		[DispId(9)]
		string Subscriber { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000DAD RID: 3501
		// (get) Token: 0x06001B83 RID: 7043
		// (set) Token: 0x06001B84 RID: 7044
		[DispId(10)]
		string SubscriptionDB { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000DAE RID: 3502
		// (get) Token: 0x06001B85 RID: 7045
		// (set) Token: 0x06001B86 RID: 7046
		[DispId(11)]
		SQLDMO_SUBSYNC_TYPE SyncType { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DAF RID: 3503
		// (get) Token: 0x06001B87 RID: 7047
		// (set) Token: 0x06001B88 RID: 7048
		[DispId(12)]
		SQLDMO_SUBSTATUS_TYPE Status { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DB0 RID: 3504
		// (get) Token: 0x06001B89 RID: 7049
		[DispId(13)]
		bool FullSubscription { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DB1 RID: 3505
		// (get) Token: 0x06001B8A RID: 7050
		[DispId(14)]
		Schedule DistributionSchedule { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DB2 RID: 3506
		// (get) Token: 0x06001B8B RID: 7051
		[DispId(15)]
		string Name { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000DB3 RID: 3507
		// (get) Token: 0x06001B8C RID: 7052
		[DispId(16)]
		SQLDMO_SUBSCRIPTION_TYPE SubscriptionType { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DB4 RID: 3508
		// (get) Token: 0x06001B8D RID: 7053
		// (set) Token: 0x06001B8E RID: 7054
		[DispId(17)]
		SQLDMO_TRANSUBSCRIBER_TYPE SubscriberType { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DB5 RID: 3509
		// (get) Token: 0x06001B8F RID: 7055
		[DispId(19)]
		string DistributionJobID { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000DB6 RID: 3510
		// (set) Token: 0x06001B90 RID: 7056
		[DispId(20)]
		bool EnabledForSyncMgr { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001B91 RID: 7057
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();

		// Token: 0x06001B92 RID: 7058
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeginAlter();

		// Token: 0x06001B93 RID: 7059
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DoAlter();

		// Token: 0x06001B94 RID: 7060
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CancelAlter();

		// Token: 0x06001B95 RID: 7061
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x06001B96 RID: 7062
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReInitialize();

		// Token: 0x17000DB7 RID: 3511
		// (get) Token: 0x06001B97 RID: 7063
		// (set) Token: 0x06001B98 RID: 7064
		[DispId(21)]
		bool AgentOffload { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DB8 RID: 3512
		// (get) Token: 0x06001B99 RID: 7065
		// (set) Token: 0x06001B9A RID: 7066
		[DispId(22)]
		string AgentOffloadServer { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000DB9 RID: 3513
		// (get) Token: 0x06001B9B RID: 7067
		// (set) Token: 0x06001B9C RID: 7068
		[DispId(23)]
		string DTSPackageName { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000DBA RID: 3514
		// (set) Token: 0x06001B9D RID: 7069
		[DispId(24)]
		string DTSPackagePassword { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000DBB RID: 3515
		// (get) Token: 0x06001B9E RID: 7070
		// (set) Token: 0x06001B9F RID: 7071
		[DispId(25)]
		SQLDMO_REPLDTSLOC_TYPE DTSPackageLocation { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
