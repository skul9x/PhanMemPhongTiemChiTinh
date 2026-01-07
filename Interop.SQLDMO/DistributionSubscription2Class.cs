using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x0200021F RID: 543
	[TypeLibType(2)]
	[ClassInterface(0)]
	[Guid("100341C1-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public class DistributionSubscription2Class : _DistributionSubscription2, DistributionSubscription2, _DistributionSubscription
	{
		// Token: 0x06003242 RID: 12866
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern DistributionSubscription2Class();

		// Token: 0x1700190C RID: 6412
		// (get) Token: 0x06003243 RID: 12867
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700190D RID: 6413
		// (get) Token: 0x06003244 RID: 12868
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700190E RID: 6414
		// (get) Token: 0x06003245 RID: 12869
		// (set) Token: 0x06003246 RID: 12870
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700190F RID: 6415
		// (get) Token: 0x06003247 RID: 12871
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001910 RID: 6416
		// (get) Token: 0x06003248 RID: 12872
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001911 RID: 6417
		// (get) Token: 0x06003249 RID: 12873
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001912 RID: 6418
		// (get) Token: 0x0600324A RID: 12874
		// (set) Token: 0x0600324B RID: 12875
		[DispId(10)]
		public virtual extern string Subscriber { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001913 RID: 6419
		// (get) Token: 0x0600324C RID: 12876
		// (set) Token: 0x0600324D RID: 12877
		[DispId(11)]
		public virtual extern string SubscriptionDB { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001914 RID: 6420
		// (get) Token: 0x0600324E RID: 12878
		// (set) Token: 0x0600324F RID: 12879
		[DispId(12)]
		public virtual extern SQLDMO_SUBSTATUS_TYPE Status { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001915 RID: 6421
		// (get) Token: 0x06003250 RID: 12880
		// (set) Token: 0x06003251 RID: 12881
		[DispId(13)]
		public virtual extern SQLDMO_SUBSYNC_TYPE SyncType { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001916 RID: 6422
		// (get) Token: 0x06003252 RID: 12882
		// (set) Token: 0x06003253 RID: 12883
		[DispId(14)]
		public virtual extern SQLDMO_SUBSCRIPTION_TYPE SubscriptionType { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001917 RID: 6423
		// (get) Token: 0x06003254 RID: 12884
		[DispId(15)]
		public virtual extern Schedule DistributionSchedule { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001918 RID: 6424
		// (get) Token: 0x06003255 RID: 12885
		[DispId(16)]
		public virtual extern string DistributionAgent { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06003256 RID: 12886
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x06003257 RID: 12887
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void BeginAlter();

		// Token: 0x06003258 RID: 12888
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DoAlter();

		// Token: 0x06003259 RID: 12889
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CancelAlter();

		// Token: 0x17001919 RID: 6425
		// (get) Token: 0x0600325A RID: 12890
		[DispId(17)]
		public virtual extern string DistributionJobID { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700191A RID: 6426
		// (get) Token: 0x0600325B RID: 12891
		public virtual extern Application _DistributionSubscription_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700191B RID: 6427
		// (get) Token: 0x0600325C RID: 12892
		public virtual extern _IVSQLDMOStdObject _DistributionSubscription_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700191C RID: 6428
		// (get) Token: 0x0600325D RID: 12893
		// (set) Token: 0x0600325E RID: 12894
		public virtual extern int _DistributionSubscription_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700191D RID: 6429
		// (get) Token: 0x0600325F RID: 12895
		public virtual extern SQLDMO_OBJECT_TYPE _DistributionSubscription_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700191E RID: 6430
		// (get) Token: 0x06003260 RID: 12896
		public virtual extern Properties _DistributionSubscription_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700191F RID: 6431
		// (get) Token: 0x06003261 RID: 12897
		public virtual extern string _DistributionSubscription_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001920 RID: 6432
		// (get) Token: 0x06003262 RID: 12898
		// (set) Token: 0x06003263 RID: 12899
		public virtual extern string _DistributionSubscription_Subscriber { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001921 RID: 6433
		// (get) Token: 0x06003264 RID: 12900
		// (set) Token: 0x06003265 RID: 12901
		public virtual extern string _DistributionSubscription_SubscriptionDB { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001922 RID: 6434
		// (get) Token: 0x06003266 RID: 12902
		// (set) Token: 0x06003267 RID: 12903
		public virtual extern SQLDMO_SUBSTATUS_TYPE _DistributionSubscription_Status { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001923 RID: 6435
		// (get) Token: 0x06003268 RID: 12904
		// (set) Token: 0x06003269 RID: 12905
		public virtual extern SQLDMO_SUBSYNC_TYPE _DistributionSubscription_SyncType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001924 RID: 6436
		// (get) Token: 0x0600326A RID: 12906
		// (set) Token: 0x0600326B RID: 12907
		public virtual extern SQLDMO_SUBSCRIPTION_TYPE _DistributionSubscription_SubscriptionType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001925 RID: 6437
		// (get) Token: 0x0600326C RID: 12908
		public virtual extern Schedule _DistributionSubscription_DistributionSchedule { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001926 RID: 6438
		// (get) Token: 0x0600326D RID: 12909
		public virtual extern string _DistributionSubscription_DistributionAgent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x0600326E RID: 12910
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _DistributionSubscription_Remove();

		// Token: 0x0600326F RID: 12911
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _DistributionSubscription_BeginAlter();

		// Token: 0x06003270 RID: 12912
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _DistributionSubscription_DoAlter();

		// Token: 0x06003271 RID: 12913
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _DistributionSubscription_CancelAlter();
	}
}
