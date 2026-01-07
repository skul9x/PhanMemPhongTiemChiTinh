using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001A6 RID: 422
	[Guid("10031116-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(4288)]
	[ComImport]
	public interface _MergePullSubscription2 : _MergePullSubscription
	{
		// Token: 0x1700105F RID: 4191
		// (get) Token: 0x060020D3 RID: 8403
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001060 RID: 4192
		// (get) Token: 0x060020D4 RID: 8404
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001061 RID: 4193
		// (get) Token: 0x060020D5 RID: 8405
		// (set) Token: 0x060020D6 RID: 8406
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001062 RID: 4194
		// (get) Token: 0x060020D7 RID: 8407
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001063 RID: 4195
		// (get) Token: 0x060020D8 RID: 8408
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001064 RID: 4196
		// (get) Token: 0x060020D9 RID: 8409
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001065 RID: 4197
		// (get) Token: 0x060020DA RID: 8410
		// (set) Token: 0x060020DB RID: 8411
		[DispId(10)]
		string Publisher { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001066 RID: 4198
		// (get) Token: 0x060020DC RID: 8412
		// (set) Token: 0x060020DD RID: 8413
		[DispId(11)]
		string PublicationDB { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001067 RID: 4199
		// (get) Token: 0x060020DE RID: 8414
		// (set) Token: 0x060020DF RID: 8415
		[DispId(12)]
		string Publication { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001068 RID: 4200
		// (get) Token: 0x060020E0 RID: 8416
		// (set) Token: 0x060020E1 RID: 8417
		[DispId(13)]
		string Description { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001069 RID: 4201
		// (get) Token: 0x060020E2 RID: 8418
		// (set) Token: 0x060020E3 RID: 8419
		[DispId(14)]
		SQLDMO_SUBSCRIPTION_TYPE SubscriptionType { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700106A RID: 4202
		// (get) Token: 0x060020E4 RID: 8420
		// (set) Token: 0x060020E5 RID: 8421
		[DispId(15)]
		SQLDMO_MERGESUBSCRIBER_TYPE SubscriberType { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700106B RID: 4203
		// (get) Token: 0x060020E6 RID: 8422
		// (set) Token: 0x060020E7 RID: 8423
		[DispId(16)]
		string Distributor { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700106C RID: 4204
		// (get) Token: 0x060020E8 RID: 8424
		[DispId(17)]
		ReplicationSecurity PublisherSecurity { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700106D RID: 4205
		// (get) Token: 0x060020E9 RID: 8425
		[DispId(18)]
		ReplicationSecurity DistributorSecurity { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700106E RID: 4206
		// (set) Token: 0x060020EA RID: 8426
		[DispId(19)]
		SQLDMO_SECURITY_TYPE SubscriberSecurityMode { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700106F RID: 4207
		// (set) Token: 0x060020EB RID: 8427
		[DispId(20)]
		string SubscriberLogin { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001070 RID: 4208
		// (set) Token: 0x060020EC RID: 8428
		[DispId(21)]
		string SubscriberPassword { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001071 RID: 4209
		// (get) Token: 0x060020ED RID: 8429
		// (set) Token: 0x060020EE RID: 8430
		[DispId(22)]
		bool EnabledForSyncMgr { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001072 RID: 4210
		// (get) Token: 0x060020EF RID: 8431
		// (set) Token: 0x060020F0 RID: 8432
		[DispId(23)]
		string FTPAddress { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001073 RID: 4211
		// (get) Token: 0x060020F1 RID: 8433
		// (set) Token: 0x060020F2 RID: 8434
		[DispId(24)]
		uint FTPPort { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001074 RID: 4212
		// (get) Token: 0x060020F3 RID: 8435
		// (set) Token: 0x060020F4 RID: 8436
		[DispId(25)]
		string FTPLogin { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001075 RID: 4213
		// (set) Token: 0x060020F5 RID: 8437
		[DispId(26)]
		string FTPPassword { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001076 RID: 4214
		// (get) Token: 0x060020F6 RID: 8438
		[DispId(30)]
		Schedule MergeSchedule { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001077 RID: 4215
		// (get) Token: 0x060020F7 RID: 8439
		[DispId(31)]
		string MergeJobID { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001078 RID: 4216
		// (get) Token: 0x060020F8 RID: 8440
		// (set) Token: 0x060020F9 RID: 8441
		[DispId(32)]
		SQLDMO_SUBSYNC_TYPE SyncType { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001079 RID: 4217
		// (get) Token: 0x060020FA RID: 8442
		// (set) Token: 0x060020FB RID: 8443
		[DispId(33)]
		float Priority { [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060020FC RID: 8444
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();

		// Token: 0x060020FD RID: 8445
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeginAlter();

		// Token: 0x060020FE RID: 8446
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DoAlter();

		// Token: 0x060020FF RID: 8447
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CancelAlter();

		// Token: 0x06002100 RID: 8448
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x06002101 RID: 8449
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumJobInfo();

		// Token: 0x06002102 RID: 8450
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReInitialize();

		// Token: 0x1700107A RID: 4218
		// (get) Token: 0x06002103 RID: 8451
		[DispId(34)]
		string LastMergedTime { [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700107B RID: 4219
		// (get) Token: 0x06002104 RID: 8452
		// (set) Token: 0x06002105 RID: 8453
		[DispId(35)]
		string AltSnapshotFolder { [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700107C RID: 4220
		// (get) Token: 0x06002106 RID: 8454
		// (set) Token: 0x06002107 RID: 8455
		[DispId(36)]
		string WorkingDirectory { [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700107D RID: 4221
		// (get) Token: 0x06002108 RID: 8456
		// (set) Token: 0x06002109 RID: 8457
		[DispId(37)]
		bool UseFTP { [DispId(37)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(37)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700107E RID: 4222
		// (get) Token: 0x0600210A RID: 8458
		// (set) Token: 0x0600210B RID: 8459
		[DispId(38)]
		bool AgentOffload { [DispId(38)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(38)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700107F RID: 4223
		// (get) Token: 0x0600210C RID: 8460
		// (set) Token: 0x0600210D RID: 8461
		[DispId(39)]
		string AgentOffloadServer { [DispId(39)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(39)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001080 RID: 4224
		// (get) Token: 0x0600210E RID: 8462
		// (set) Token: 0x0600210F RID: 8463
		[DispId(40)]
		bool UseInteractiveResolver { [DispId(40)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(40)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001081 RID: 4225
		// (get) Token: 0x06002110 RID: 8464
		[DispId(41)]
		string SubscriptionID { [DispId(41)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001082 RID: 4226
		// (get) Token: 0x06002111 RID: 8465
		// (set) Token: 0x06002112 RID: 8466
		[DispId(42)]
		string DynamicSnapshotLocation { [DispId(42)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(42)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001083 RID: 4227
		// (get) Token: 0x06002113 RID: 8467
		[DispId(43)]
		SQLDMO_TASKSTATUS_TYPE LastMergedStatus { [DispId(43)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001084 RID: 4228
		// (get) Token: 0x06002114 RID: 8468
		[DispId(44)]
		string LastMergedSummary { [DispId(44)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06002115 RID: 8469
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReInitialize2([In] [Optional] bool bUploadFirst);

		// Token: 0x06002116 RID: 8470
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumAlternatePublishers();
	}
}
