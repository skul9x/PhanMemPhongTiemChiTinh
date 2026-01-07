using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000166 RID: 358
	[ClassInterface(0)]
	[Guid("10034100-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(2)]
	[ComImport]
	public class DistributionSubscriptionClass : _DistributionSubscription, DistributionSubscription, _DistributionSubscription2
	{
		// Token: 0x060017F1 RID: 6129
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern DistributionSubscriptionClass();

		// Token: 0x17000BDE RID: 3038
		// (get) Token: 0x060017F2 RID: 6130
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BDF RID: 3039
		// (get) Token: 0x060017F3 RID: 6131
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BE0 RID: 3040
		// (get) Token: 0x060017F4 RID: 6132
		// (set) Token: 0x060017F5 RID: 6133
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BE1 RID: 3041
		// (get) Token: 0x060017F6 RID: 6134
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000BE2 RID: 3042
		// (get) Token: 0x060017F7 RID: 6135
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BE3 RID: 3043
		// (get) Token: 0x060017F8 RID: 6136
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000BE4 RID: 3044
		// (get) Token: 0x060017F9 RID: 6137
		// (set) Token: 0x060017FA RID: 6138
		[DispId(10)]
		public virtual extern string Subscriber { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000BE5 RID: 3045
		// (get) Token: 0x060017FB RID: 6139
		// (set) Token: 0x060017FC RID: 6140
		[DispId(11)]
		public virtual extern string SubscriptionDB { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000BE6 RID: 3046
		// (get) Token: 0x060017FD RID: 6141
		// (set) Token: 0x060017FE RID: 6142
		[DispId(12)]
		public virtual extern SQLDMO_SUBSTATUS_TYPE Status { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BE7 RID: 3047
		// (get) Token: 0x060017FF RID: 6143
		// (set) Token: 0x06001800 RID: 6144
		[DispId(13)]
		public virtual extern SQLDMO_SUBSYNC_TYPE SyncType { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BE8 RID: 3048
		// (get) Token: 0x06001801 RID: 6145
		// (set) Token: 0x06001802 RID: 6146
		[DispId(14)]
		public virtual extern SQLDMO_SUBSCRIPTION_TYPE SubscriptionType { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BE9 RID: 3049
		// (get) Token: 0x06001803 RID: 6147
		[DispId(15)]
		public virtual extern Schedule DistributionSchedule { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BEA RID: 3050
		// (get) Token: 0x06001804 RID: 6148
		[DispId(16)]
		public virtual extern string DistributionAgent { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06001805 RID: 6149
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x06001806 RID: 6150
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void BeginAlter();

		// Token: 0x06001807 RID: 6151
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DoAlter();

		// Token: 0x06001808 RID: 6152
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CancelAlter();

		// Token: 0x17000BEB RID: 3051
		// (get) Token: 0x06001809 RID: 6153
		public virtual extern Application _DistributionSubscription2_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BEC RID: 3052
		// (get) Token: 0x0600180A RID: 6154
		public virtual extern _IVSQLDMOStdObject _DistributionSubscription2_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BED RID: 3053
		// (get) Token: 0x0600180B RID: 6155
		// (set) Token: 0x0600180C RID: 6156
		public virtual extern int _DistributionSubscription2_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BEE RID: 3054
		// (get) Token: 0x0600180D RID: 6157
		public virtual extern SQLDMO_OBJECT_TYPE _DistributionSubscription2_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000BEF RID: 3055
		// (get) Token: 0x0600180E RID: 6158
		public virtual extern Properties _DistributionSubscription2_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BF0 RID: 3056
		// (get) Token: 0x0600180F RID: 6159
		public virtual extern string _DistributionSubscription2_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000BF1 RID: 3057
		// (get) Token: 0x06001810 RID: 6160
		// (set) Token: 0x06001811 RID: 6161
		public virtual extern string _DistributionSubscription2_Subscriber { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000BF2 RID: 3058
		// (get) Token: 0x06001812 RID: 6162
		// (set) Token: 0x06001813 RID: 6163
		public virtual extern string _DistributionSubscription2_SubscriptionDB { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000BF3 RID: 3059
		// (get) Token: 0x06001814 RID: 6164
		// (set) Token: 0x06001815 RID: 6165
		public virtual extern SQLDMO_SUBSTATUS_TYPE _DistributionSubscription2_Status { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BF4 RID: 3060
		// (get) Token: 0x06001816 RID: 6166
		// (set) Token: 0x06001817 RID: 6167
		public virtual extern SQLDMO_SUBSYNC_TYPE _DistributionSubscription2_SyncType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BF5 RID: 3061
		// (get) Token: 0x06001818 RID: 6168
		// (set) Token: 0x06001819 RID: 6169
		public virtual extern SQLDMO_SUBSCRIPTION_TYPE _DistributionSubscription2_SubscriptionType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BF6 RID: 3062
		// (get) Token: 0x0600181A RID: 6170
		public virtual extern Schedule _DistributionSubscription2_DistributionSchedule { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BF7 RID: 3063
		// (get) Token: 0x0600181B RID: 6171
		public virtual extern string _DistributionSubscription2_DistributionAgent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x0600181C RID: 6172
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _DistributionSubscription2_Remove();

		// Token: 0x0600181D RID: 6173
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _DistributionSubscription2_BeginAlter();

		// Token: 0x0600181E RID: 6174
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _DistributionSubscription2_DoAlter();

		// Token: 0x0600181F RID: 6175
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _DistributionSubscription2_CancelAlter();

		// Token: 0x17000BF8 RID: 3064
		// (get) Token: 0x06001820 RID: 6176
		public virtual extern string DistributionJobID { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
