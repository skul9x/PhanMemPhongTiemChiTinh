using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001A3 RID: 419
	[ClassInterface(0)]
	[Guid("10031100-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(2)]
	[ComImport]
	public class MergePullSubscriptionClass : _MergePullSubscription, MergePullSubscription, _MergePullSubscription2
	{
		// Token: 0x0600202E RID: 8238
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern MergePullSubscriptionClass();

		// Token: 0x17001003 RID: 4099
		// (get) Token: 0x0600202F RID: 8239
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001004 RID: 4100
		// (get) Token: 0x06002030 RID: 8240
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001005 RID: 4101
		// (get) Token: 0x06002031 RID: 8241
		// (set) Token: 0x06002032 RID: 8242
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001006 RID: 4102
		// (get) Token: 0x06002033 RID: 8243
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001007 RID: 4103
		// (get) Token: 0x06002034 RID: 8244
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001008 RID: 4104
		// (get) Token: 0x06002035 RID: 8245
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001009 RID: 4105
		// (get) Token: 0x06002036 RID: 8246
		// (set) Token: 0x06002037 RID: 8247
		[DispId(10)]
		public virtual extern string Publisher { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700100A RID: 4106
		// (get) Token: 0x06002038 RID: 8248
		// (set) Token: 0x06002039 RID: 8249
		[DispId(11)]
		public virtual extern string PublicationDB { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700100B RID: 4107
		// (get) Token: 0x0600203A RID: 8250
		// (set) Token: 0x0600203B RID: 8251
		[DispId(12)]
		public virtual extern string Publication { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700100C RID: 4108
		// (get) Token: 0x0600203C RID: 8252
		// (set) Token: 0x0600203D RID: 8253
		[DispId(13)]
		public virtual extern string Description { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700100D RID: 4109
		// (get) Token: 0x0600203E RID: 8254
		// (set) Token: 0x0600203F RID: 8255
		[DispId(14)]
		public virtual extern SQLDMO_SUBSCRIPTION_TYPE SubscriptionType { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700100E RID: 4110
		// (get) Token: 0x06002040 RID: 8256
		// (set) Token: 0x06002041 RID: 8257
		[DispId(15)]
		public virtual extern SQLDMO_MERGESUBSCRIBER_TYPE SubscriberType { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700100F RID: 4111
		// (get) Token: 0x06002042 RID: 8258
		// (set) Token: 0x06002043 RID: 8259
		[DispId(16)]
		public virtual extern string Distributor { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001010 RID: 4112
		// (get) Token: 0x06002044 RID: 8260
		[DispId(17)]
		public virtual extern ReplicationSecurity PublisherSecurity { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001011 RID: 4113
		// (get) Token: 0x06002045 RID: 8261
		[DispId(18)]
		public virtual extern ReplicationSecurity DistributorSecurity { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001012 RID: 4114
		// (set) Token: 0x06002046 RID: 8262
		[DispId(19)]
		public virtual extern SQLDMO_SECURITY_TYPE SubscriberSecurityMode { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001013 RID: 4115
		// (set) Token: 0x06002047 RID: 8263
		[DispId(20)]
		public virtual extern string SubscriberLogin { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001014 RID: 4116
		// (set) Token: 0x06002048 RID: 8264
		[DispId(21)]
		public virtual extern string SubscriberPassword { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001015 RID: 4117
		// (get) Token: 0x06002049 RID: 8265
		// (set) Token: 0x0600204A RID: 8266
		[DispId(22)]
		public virtual extern bool EnabledForSyncMgr { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001016 RID: 4118
		// (get) Token: 0x0600204B RID: 8267
		// (set) Token: 0x0600204C RID: 8268
		[DispId(23)]
		public virtual extern string FTPAddress { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001017 RID: 4119
		// (get) Token: 0x0600204D RID: 8269
		// (set) Token: 0x0600204E RID: 8270
		[DispId(24)]
		public virtual extern uint FTPPort { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001018 RID: 4120
		// (get) Token: 0x0600204F RID: 8271
		// (set) Token: 0x06002050 RID: 8272
		[DispId(25)]
		public virtual extern string FTPLogin { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001019 RID: 4121
		// (set) Token: 0x06002051 RID: 8273
		[DispId(26)]
		public virtual extern string FTPPassword { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700101A RID: 4122
		// (get) Token: 0x06002052 RID: 8274
		[DispId(30)]
		public virtual extern Schedule MergeSchedule { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700101B RID: 4123
		// (get) Token: 0x06002053 RID: 8275
		[DispId(31)]
		public virtual extern string MergeJobID { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700101C RID: 4124
		// (get) Token: 0x06002054 RID: 8276
		// (set) Token: 0x06002055 RID: 8277
		[DispId(32)]
		public virtual extern SQLDMO_SUBSYNC_TYPE SyncType { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700101D RID: 4125
		// (get) Token: 0x06002056 RID: 8278
		// (set) Token: 0x06002057 RID: 8279
		[DispId(33)]
		public virtual extern float Priority { [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002058 RID: 8280
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x06002059 RID: 8281
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void BeginAlter();

		// Token: 0x0600205A RID: 8282
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DoAlter();

		// Token: 0x0600205B RID: 8283
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CancelAlter();

		// Token: 0x0600205C RID: 8284
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x0600205D RID: 8285
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumJobInfo();

		// Token: 0x0600205E RID: 8286
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ReInitialize();

		// Token: 0x1700101E RID: 4126
		// (get) Token: 0x0600205F RID: 8287
		public virtual extern Application _MergePullSubscription2_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700101F RID: 4127
		// (get) Token: 0x06002060 RID: 8288
		public virtual extern _IVSQLDMOStdObject _MergePullSubscription2_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001020 RID: 4128
		// (get) Token: 0x06002061 RID: 8289
		// (set) Token: 0x06002062 RID: 8290
		public virtual extern int _MergePullSubscription2_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001021 RID: 4129
		// (get) Token: 0x06002063 RID: 8291
		public virtual extern SQLDMO_OBJECT_TYPE _MergePullSubscription2_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001022 RID: 4130
		// (get) Token: 0x06002064 RID: 8292
		public virtual extern Properties _MergePullSubscription2_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001023 RID: 4131
		// (get) Token: 0x06002065 RID: 8293
		public virtual extern string _MergePullSubscription2_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001024 RID: 4132
		// (get) Token: 0x06002066 RID: 8294
		// (set) Token: 0x06002067 RID: 8295
		public virtual extern string _MergePullSubscription2_Publisher { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001025 RID: 4133
		// (get) Token: 0x06002068 RID: 8296
		// (set) Token: 0x06002069 RID: 8297
		public virtual extern string _MergePullSubscription2_PublicationDB { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001026 RID: 4134
		// (get) Token: 0x0600206A RID: 8298
		// (set) Token: 0x0600206B RID: 8299
		public virtual extern string _MergePullSubscription2_Publication { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001027 RID: 4135
		// (get) Token: 0x0600206C RID: 8300
		// (set) Token: 0x0600206D RID: 8301
		public virtual extern string _MergePullSubscription2_Description { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001028 RID: 4136
		// (get) Token: 0x0600206E RID: 8302
		// (set) Token: 0x0600206F RID: 8303
		public virtual extern SQLDMO_SUBSCRIPTION_TYPE _MergePullSubscription2_SubscriptionType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001029 RID: 4137
		// (get) Token: 0x06002070 RID: 8304
		// (set) Token: 0x06002071 RID: 8305
		public virtual extern SQLDMO_MERGESUBSCRIBER_TYPE _MergePullSubscription2_SubscriberType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700102A RID: 4138
		// (get) Token: 0x06002072 RID: 8306
		// (set) Token: 0x06002073 RID: 8307
		public virtual extern string _MergePullSubscription2_Distributor { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700102B RID: 4139
		// (get) Token: 0x06002074 RID: 8308
		public virtual extern ReplicationSecurity _MergePullSubscription2_PublisherSecurity { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700102C RID: 4140
		// (get) Token: 0x06002075 RID: 8309
		public virtual extern ReplicationSecurity _MergePullSubscription2_DistributorSecurity { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700102D RID: 4141
		// (set) Token: 0x06002076 RID: 8310
		public virtual extern SQLDMO_SECURITY_TYPE _MergePullSubscription2_SubscriberSecurityMode { [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700102E RID: 4142
		// (set) Token: 0x06002077 RID: 8311
		public virtual extern string _MergePullSubscription2_SubscriberLogin { [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700102F RID: 4143
		// (set) Token: 0x06002078 RID: 8312
		public virtual extern string _MergePullSubscription2_SubscriberPassword { [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001030 RID: 4144
		// (get) Token: 0x06002079 RID: 8313
		// (set) Token: 0x0600207A RID: 8314
		public virtual extern bool _MergePullSubscription2_EnabledForSyncMgr { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001031 RID: 4145
		// (get) Token: 0x0600207B RID: 8315
		// (set) Token: 0x0600207C RID: 8316
		public virtual extern string _MergePullSubscription2_FTPAddress { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001032 RID: 4146
		// (get) Token: 0x0600207D RID: 8317
		// (set) Token: 0x0600207E RID: 8318
		public virtual extern uint _MergePullSubscription2_FTPPort { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001033 RID: 4147
		// (get) Token: 0x0600207F RID: 8319
		// (set) Token: 0x06002080 RID: 8320
		public virtual extern string _MergePullSubscription2_FTPLogin { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001034 RID: 4148
		// (set) Token: 0x06002081 RID: 8321
		public virtual extern string _MergePullSubscription2_FTPPassword { [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001035 RID: 4149
		// (get) Token: 0x06002082 RID: 8322
		public virtual extern Schedule _MergePullSubscription2_MergeSchedule { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001036 RID: 4150
		// (get) Token: 0x06002083 RID: 8323
		public virtual extern string _MergePullSubscription2_MergeJobID { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001037 RID: 4151
		// (get) Token: 0x06002084 RID: 8324
		// (set) Token: 0x06002085 RID: 8325
		public virtual extern SQLDMO_SUBSYNC_TYPE _MergePullSubscription2_SyncType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001038 RID: 4152
		// (get) Token: 0x06002086 RID: 8326
		// (set) Token: 0x06002087 RID: 8327
		public virtual extern float _MergePullSubscription2_Priority { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002088 RID: 8328
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _MergePullSubscription2_Remove();

		// Token: 0x06002089 RID: 8329
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _MergePullSubscription2_BeginAlter();

		// Token: 0x0600208A RID: 8330
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _MergePullSubscription2_DoAlter();

		// Token: 0x0600208B RID: 8331
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _MergePullSubscription2_CancelAlter();

		// Token: 0x0600208C RID: 8332
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _MergePullSubscription2_Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x0600208D RID: 8333
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _MergePullSubscription2_EnumJobInfo();

		// Token: 0x0600208E RID: 8334
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _MergePullSubscription2_ReInitialize();

		// Token: 0x17001039 RID: 4153
		// (get) Token: 0x0600208F RID: 8335
		public virtual extern string LastMergedTime { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700103A RID: 4154
		// (get) Token: 0x06002090 RID: 8336
		// (set) Token: 0x06002091 RID: 8337
		public virtual extern string AltSnapshotFolder { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700103B RID: 4155
		// (get) Token: 0x06002092 RID: 8338
		// (set) Token: 0x06002093 RID: 8339
		public virtual extern string WorkingDirectory { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700103C RID: 4156
		// (get) Token: 0x06002094 RID: 8340
		// (set) Token: 0x06002095 RID: 8341
		public virtual extern bool UseFTP { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700103D RID: 4157
		// (get) Token: 0x06002096 RID: 8342
		// (set) Token: 0x06002097 RID: 8343
		public virtual extern bool AgentOffload { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700103E RID: 4158
		// (get) Token: 0x06002098 RID: 8344
		// (set) Token: 0x06002099 RID: 8345
		public virtual extern string AgentOffloadServer { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700103F RID: 4159
		// (get) Token: 0x0600209A RID: 8346
		// (set) Token: 0x0600209B RID: 8347
		public virtual extern bool UseInteractiveResolver { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001040 RID: 4160
		// (get) Token: 0x0600209C RID: 8348
		public virtual extern string SubscriptionID { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001041 RID: 4161
		// (get) Token: 0x0600209D RID: 8349
		// (set) Token: 0x0600209E RID: 8350
		public virtual extern string DynamicSnapshotLocation { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001042 RID: 4162
		// (get) Token: 0x0600209F RID: 8351
		public virtual extern SQLDMO_TASKSTATUS_TYPE LastMergedStatus { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001043 RID: 4163
		// (get) Token: 0x060020A0 RID: 8352
		public virtual extern string LastMergedSummary { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x060020A1 RID: 8353
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ReInitialize2([In] [Optional] bool bUploadFirst);

		// Token: 0x060020A2 RID: 8354
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumAlternatePublishers();
	}
}
