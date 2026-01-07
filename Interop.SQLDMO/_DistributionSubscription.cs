using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000168 RID: 360
	[Guid("10034106-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(4288)]
	[ComImport]
	public interface _DistributionSubscription : _IVSQLDMOStdObject
	{
		// Token: 0x17000BF9 RID: 3065
		// (get) Token: 0x06001821 RID: 6177
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BFA RID: 3066
		// (get) Token: 0x06001822 RID: 6178
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BFB RID: 3067
		// (get) Token: 0x06001823 RID: 6179
		// (set) Token: 0x06001824 RID: 6180
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BFC RID: 3068
		// (get) Token: 0x06001825 RID: 6181
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000BFD RID: 3069
		// (get) Token: 0x06001826 RID: 6182
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BFE RID: 3070
		// (get) Token: 0x06001827 RID: 6183
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000BFF RID: 3071
		// (get) Token: 0x06001828 RID: 6184
		// (set) Token: 0x06001829 RID: 6185
		[DispId(10)]
		string Subscriber { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C00 RID: 3072
		// (get) Token: 0x0600182A RID: 6186
		// (set) Token: 0x0600182B RID: 6187
		[DispId(11)]
		string SubscriptionDB { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C01 RID: 3073
		// (get) Token: 0x0600182C RID: 6188
		// (set) Token: 0x0600182D RID: 6189
		[DispId(12)]
		SQLDMO_SUBSTATUS_TYPE Status { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C02 RID: 3074
		// (get) Token: 0x0600182E RID: 6190
		// (set) Token: 0x0600182F RID: 6191
		[DispId(13)]
		SQLDMO_SUBSYNC_TYPE SyncType { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C03 RID: 3075
		// (get) Token: 0x06001830 RID: 6192
		// (set) Token: 0x06001831 RID: 6193
		[DispId(14)]
		SQLDMO_SUBSCRIPTION_TYPE SubscriptionType { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C04 RID: 3076
		// (get) Token: 0x06001832 RID: 6194
		[DispId(15)]
		Schedule DistributionSchedule { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C05 RID: 3077
		// (get) Token: 0x06001833 RID: 6195
		[DispId(16)]
		string DistributionAgent { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06001834 RID: 6196
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();

		// Token: 0x06001835 RID: 6197
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeginAlter();

		// Token: 0x06001836 RID: 6198
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DoAlter();

		// Token: 0x06001837 RID: 6199
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CancelAlter();
	}
}
