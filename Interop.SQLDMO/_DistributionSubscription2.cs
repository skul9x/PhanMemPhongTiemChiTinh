using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000169 RID: 361
	[TypeLibType(4288)]
	[Guid("10034116-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface _DistributionSubscription2 : _DistributionSubscription
	{
		// Token: 0x17000C06 RID: 3078
		// (get) Token: 0x06001838 RID: 6200
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C07 RID: 3079
		// (get) Token: 0x06001839 RID: 6201
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C08 RID: 3080
		// (get) Token: 0x0600183A RID: 6202
		// (set) Token: 0x0600183B RID: 6203
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C09 RID: 3081
		// (get) Token: 0x0600183C RID: 6204
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C0A RID: 3082
		// (get) Token: 0x0600183D RID: 6205
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C0B RID: 3083
		// (get) Token: 0x0600183E RID: 6206
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000C0C RID: 3084
		// (get) Token: 0x0600183F RID: 6207
		// (set) Token: 0x06001840 RID: 6208
		[DispId(10)]
		string Subscriber { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C0D RID: 3085
		// (get) Token: 0x06001841 RID: 6209
		// (set) Token: 0x06001842 RID: 6210
		[DispId(11)]
		string SubscriptionDB { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C0E RID: 3086
		// (get) Token: 0x06001843 RID: 6211
		// (set) Token: 0x06001844 RID: 6212
		[DispId(12)]
		SQLDMO_SUBSTATUS_TYPE Status { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C0F RID: 3087
		// (get) Token: 0x06001845 RID: 6213
		// (set) Token: 0x06001846 RID: 6214
		[DispId(13)]
		SQLDMO_SUBSYNC_TYPE SyncType { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C10 RID: 3088
		// (get) Token: 0x06001847 RID: 6215
		// (set) Token: 0x06001848 RID: 6216
		[DispId(14)]
		SQLDMO_SUBSCRIPTION_TYPE SubscriptionType { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C11 RID: 3089
		// (get) Token: 0x06001849 RID: 6217
		[DispId(15)]
		Schedule DistributionSchedule { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C12 RID: 3090
		// (get) Token: 0x0600184A RID: 6218
		[DispId(16)]
		string DistributionAgent { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x0600184B RID: 6219
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();

		// Token: 0x0600184C RID: 6220
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeginAlter();

		// Token: 0x0600184D RID: 6221
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DoAlter();

		// Token: 0x0600184E RID: 6222
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CancelAlter();

		// Token: 0x17000C13 RID: 3091
		// (get) Token: 0x0600184F RID: 6223
		[DispId(17)]
		string DistributionJobID { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
