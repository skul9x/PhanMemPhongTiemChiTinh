using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001A5 RID: 421
	[TypeLibType(4288)]
	[Guid("10031106-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface _MergePullSubscription : _IVSQLDMOStdObject
	{
		// Token: 0x17001044 RID: 4164
		// (get) Token: 0x060020A3 RID: 8355
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001045 RID: 4165
		// (get) Token: 0x060020A4 RID: 8356
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001046 RID: 4166
		// (get) Token: 0x060020A5 RID: 8357
		// (set) Token: 0x060020A6 RID: 8358
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001047 RID: 4167
		// (get) Token: 0x060020A7 RID: 8359
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001048 RID: 4168
		// (get) Token: 0x060020A8 RID: 8360
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001049 RID: 4169
		// (get) Token: 0x060020A9 RID: 8361
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700104A RID: 4170
		// (get) Token: 0x060020AA RID: 8362
		// (set) Token: 0x060020AB RID: 8363
		[DispId(10)]
		string Publisher { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700104B RID: 4171
		// (get) Token: 0x060020AC RID: 8364
		// (set) Token: 0x060020AD RID: 8365
		[DispId(11)]
		string PublicationDB { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700104C RID: 4172
		// (get) Token: 0x060020AE RID: 8366
		// (set) Token: 0x060020AF RID: 8367
		[DispId(12)]
		string Publication { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700104D RID: 4173
		// (get) Token: 0x060020B0 RID: 8368
		// (set) Token: 0x060020B1 RID: 8369
		[DispId(13)]
		string Description { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700104E RID: 4174
		// (get) Token: 0x060020B2 RID: 8370
		// (set) Token: 0x060020B3 RID: 8371
		[DispId(14)]
		SQLDMO_SUBSCRIPTION_TYPE SubscriptionType { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700104F RID: 4175
		// (get) Token: 0x060020B4 RID: 8372
		// (set) Token: 0x060020B5 RID: 8373
		[DispId(15)]
		SQLDMO_MERGESUBSCRIBER_TYPE SubscriberType { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001050 RID: 4176
		// (get) Token: 0x060020B6 RID: 8374
		// (set) Token: 0x060020B7 RID: 8375
		[DispId(16)]
		string Distributor { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001051 RID: 4177
		// (get) Token: 0x060020B8 RID: 8376
		[DispId(17)]
		ReplicationSecurity PublisherSecurity { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001052 RID: 4178
		// (get) Token: 0x060020B9 RID: 8377
		[DispId(18)]
		ReplicationSecurity DistributorSecurity { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001053 RID: 4179
		// (set) Token: 0x060020BA RID: 8378
		[DispId(19)]
		SQLDMO_SECURITY_TYPE SubscriberSecurityMode { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001054 RID: 4180
		// (set) Token: 0x060020BB RID: 8379
		[DispId(20)]
		string SubscriberLogin { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001055 RID: 4181
		// (set) Token: 0x060020BC RID: 8380
		[DispId(21)]
		string SubscriberPassword { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001056 RID: 4182
		// (get) Token: 0x060020BD RID: 8381
		// (set) Token: 0x060020BE RID: 8382
		[DispId(22)]
		bool EnabledForSyncMgr { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001057 RID: 4183
		// (get) Token: 0x060020BF RID: 8383
		// (set) Token: 0x060020C0 RID: 8384
		[DispId(23)]
		string FTPAddress { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001058 RID: 4184
		// (get) Token: 0x060020C1 RID: 8385
		// (set) Token: 0x060020C2 RID: 8386
		[DispId(24)]
		uint FTPPort { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001059 RID: 4185
		// (get) Token: 0x060020C3 RID: 8387
		// (set) Token: 0x060020C4 RID: 8388
		[DispId(25)]
		string FTPLogin { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700105A RID: 4186
		// (set) Token: 0x060020C5 RID: 8389
		[DispId(26)]
		string FTPPassword { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700105B RID: 4187
		// (get) Token: 0x060020C6 RID: 8390
		[DispId(30)]
		Schedule MergeSchedule { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700105C RID: 4188
		// (get) Token: 0x060020C7 RID: 8391
		[DispId(31)]
		string MergeJobID { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700105D RID: 4189
		// (get) Token: 0x060020C8 RID: 8392
		// (set) Token: 0x060020C9 RID: 8393
		[DispId(32)]
		SQLDMO_SUBSYNC_TYPE SyncType { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700105E RID: 4190
		// (get) Token: 0x060020CA RID: 8394
		// (set) Token: 0x060020CB RID: 8395
		[DispId(33)]
		float Priority { [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060020CC RID: 8396
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();

		// Token: 0x060020CD RID: 8397
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeginAlter();

		// Token: 0x060020CE RID: 8398
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DoAlter();

		// Token: 0x060020CF RID: 8399
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CancelAlter();

		// Token: 0x060020D0 RID: 8400
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x060020D1 RID: 8401
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumJobInfo();

		// Token: 0x060020D2 RID: 8402
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReInitialize();
	}
}
