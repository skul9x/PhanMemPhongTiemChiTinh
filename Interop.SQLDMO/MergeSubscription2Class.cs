using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000215 RID: 533
	[Guid("100306C1-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(2)]
	[ClassInterface(0)]
	[ComImport]
	public class MergeSubscription2Class : _MergeSubscription2, MergeSubscription2, _MergeSubscription
	{
		// Token: 0x060030F1 RID: 12529
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern MergeSubscription2Class();

		// Token: 0x17001852 RID: 6226
		// (get) Token: 0x060030F2 RID: 12530
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001853 RID: 6227
		// (get) Token: 0x060030F3 RID: 12531
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001854 RID: 6228
		// (get) Token: 0x060030F4 RID: 12532
		// (set) Token: 0x060030F5 RID: 12533
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001855 RID: 6229
		// (get) Token: 0x060030F6 RID: 12534
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001856 RID: 6230
		// (get) Token: 0x060030F7 RID: 12535
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001857 RID: 6231
		// (get) Token: 0x060030F8 RID: 12536
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001858 RID: 6232
		// (get) Token: 0x060030F9 RID: 12537
		// (set) Token: 0x060030FA RID: 12538
		[DispId(10)]
		public virtual extern string Subscriber { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001859 RID: 6233
		// (get) Token: 0x060030FB RID: 12539
		// (set) Token: 0x060030FC RID: 12540
		[DispId(11)]
		public virtual extern string SubscriptionDB { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700185A RID: 6234
		// (get) Token: 0x060030FD RID: 12541
		// (set) Token: 0x060030FE RID: 12542
		[DispId(12)]
		public virtual extern SQLDMO_SUBSTATUS_TYPE Status { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700185B RID: 6235
		// (get) Token: 0x060030FF RID: 12543
		// (set) Token: 0x06003100 RID: 12544
		[DispId(13)]
		public virtual extern SQLDMO_MERGESUBSCRIBER_TYPE SubscriberType { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700185C RID: 6236
		// (get) Token: 0x06003101 RID: 12545
		// (set) Token: 0x06003102 RID: 12546
		[DispId(14)]
		public virtual extern float Priority { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700185D RID: 6237
		// (get) Token: 0x06003103 RID: 12547
		[DispId(15)]
		public virtual extern Schedule MergeSchedule { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700185E RID: 6238
		// (get) Token: 0x06003104 RID: 12548
		// (set) Token: 0x06003105 RID: 12549
		[DispId(16)]
		public virtual extern SQLDMO_SUBSYNC_TYPE SyncType { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700185F RID: 6239
		// (get) Token: 0x06003106 RID: 12550
		[DispId(17)]
		public virtual extern SQLDMO_SUBSCRIPTION_TYPE SubscriptionType { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001860 RID: 6240
		// (get) Token: 0x06003107 RID: 12551
		[DispId(18)]
		public virtual extern string MergeJobID { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001861 RID: 6241
		// (get) Token: 0x06003108 RID: 12552
		// (set) Token: 0x06003109 RID: 12553
		[DispId(19)]
		public virtual extern string Description { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001862 RID: 6242
		// (set) Token: 0x0600310A RID: 12554
		[DispId(20)]
		public virtual extern bool EnabledForSyncMgr { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600310B RID: 12555
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x0600310C RID: 12556
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void BeginAlter();

		// Token: 0x0600310D RID: 12557
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DoAlter();

		// Token: 0x0600310E RID: 12558
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CancelAlter();

		// Token: 0x0600310F RID: 12559
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x06003110 RID: 12560
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ReInitialize();

		// Token: 0x17001863 RID: 6243
		// (get) Token: 0x06003111 RID: 12561
		// (set) Token: 0x06003112 RID: 12562
		[DispId(21)]
		public virtual extern bool AgentOffload { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001864 RID: 6244
		// (get) Token: 0x06003113 RID: 12563
		// (set) Token: 0x06003114 RID: 12564
		[DispId(22)]
		public virtual extern string AgentOffloadServer { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001865 RID: 6245
		// (get) Token: 0x06003115 RID: 12565
		// (set) Token: 0x06003116 RID: 12566
		[DispId(23)]
		public virtual extern bool UseInteractiveResolver { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003117 RID: 12567
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ReInitialize2([In] [Optional] bool bUploadFirst);

		// Token: 0x17001866 RID: 6246
		// (get) Token: 0x06003118 RID: 12568
		public virtual extern Application _MergeSubscription_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001867 RID: 6247
		// (get) Token: 0x06003119 RID: 12569
		public virtual extern _IVSQLDMOStdObject _MergeSubscription_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001868 RID: 6248
		// (get) Token: 0x0600311A RID: 12570
		// (set) Token: 0x0600311B RID: 12571
		public virtual extern int _MergeSubscription_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001869 RID: 6249
		// (get) Token: 0x0600311C RID: 12572
		public virtual extern SQLDMO_OBJECT_TYPE _MergeSubscription_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700186A RID: 6250
		// (get) Token: 0x0600311D RID: 12573
		public virtual extern Properties _MergeSubscription_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700186B RID: 6251
		// (get) Token: 0x0600311E RID: 12574
		public virtual extern string _MergeSubscription_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700186C RID: 6252
		// (get) Token: 0x0600311F RID: 12575
		// (set) Token: 0x06003120 RID: 12576
		public virtual extern string _MergeSubscription_Subscriber { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700186D RID: 6253
		// (get) Token: 0x06003121 RID: 12577
		// (set) Token: 0x06003122 RID: 12578
		public virtual extern string _MergeSubscription_SubscriptionDB { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700186E RID: 6254
		// (get) Token: 0x06003123 RID: 12579
		// (set) Token: 0x06003124 RID: 12580
		public virtual extern SQLDMO_SUBSTATUS_TYPE _MergeSubscription_Status { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700186F RID: 6255
		// (get) Token: 0x06003125 RID: 12581
		// (set) Token: 0x06003126 RID: 12582
		public virtual extern SQLDMO_MERGESUBSCRIBER_TYPE _MergeSubscription_SubscriberType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001870 RID: 6256
		// (get) Token: 0x06003127 RID: 12583
		// (set) Token: 0x06003128 RID: 12584
		public virtual extern float _MergeSubscription_Priority { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001871 RID: 6257
		// (get) Token: 0x06003129 RID: 12585
		public virtual extern Schedule _MergeSubscription_MergeSchedule { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001872 RID: 6258
		// (get) Token: 0x0600312A RID: 12586
		// (set) Token: 0x0600312B RID: 12587
		public virtual extern SQLDMO_SUBSYNC_TYPE _MergeSubscription_SyncType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001873 RID: 6259
		// (get) Token: 0x0600312C RID: 12588
		public virtual extern SQLDMO_SUBSCRIPTION_TYPE _MergeSubscription_SubscriptionType { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001874 RID: 6260
		// (get) Token: 0x0600312D RID: 12589
		public virtual extern string _MergeSubscription_MergeJobID { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001875 RID: 6261
		// (get) Token: 0x0600312E RID: 12590
		// (set) Token: 0x0600312F RID: 12591
		public virtual extern string _MergeSubscription_Description { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001876 RID: 6262
		// (set) Token: 0x06003130 RID: 12592
		public virtual extern bool _MergeSubscription_EnabledForSyncMgr { [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003131 RID: 12593
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _MergeSubscription_Remove();

		// Token: 0x06003132 RID: 12594
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _MergeSubscription_BeginAlter();

		// Token: 0x06003133 RID: 12595
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _MergeSubscription_DoAlter();

		// Token: 0x06003134 RID: 12596
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _MergeSubscription_CancelAlter();

		// Token: 0x06003135 RID: 12597
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _MergeSubscription_Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x06003136 RID: 12598
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _MergeSubscription_ReInitialize();
	}
}
