using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x0200020D RID: 525
	[Guid("100303C1-E260-11CF-AE68-00AA004A34D5")]
	[ClassInterface(0)]
	[TypeLibType(2)]
	[ComImport]
	public class TransSubscription2Class : _TransSubscription2, TransSubscription2, _TransSubscription
	{
		// Token: 0x06002F45 RID: 12101
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern TransSubscription2Class();

		// Token: 0x17001777 RID: 6007
		// (get) Token: 0x06002F46 RID: 12102
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001778 RID: 6008
		// (get) Token: 0x06002F47 RID: 12103
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001779 RID: 6009
		// (get) Token: 0x06002F48 RID: 12104
		// (set) Token: 0x06002F49 RID: 12105
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700177A RID: 6010
		// (get) Token: 0x06002F4A RID: 12106
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700177B RID: 6011
		// (get) Token: 0x06002F4B RID: 12107
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700177C RID: 6012
		// (get) Token: 0x06002F4C RID: 12108
		// (set) Token: 0x06002F4D RID: 12109
		[DispId(9)]
		public virtual extern string Subscriber { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700177D RID: 6013
		// (get) Token: 0x06002F4E RID: 12110
		// (set) Token: 0x06002F4F RID: 12111
		[DispId(10)]
		public virtual extern string SubscriptionDB { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700177E RID: 6014
		// (get) Token: 0x06002F50 RID: 12112
		// (set) Token: 0x06002F51 RID: 12113
		[DispId(11)]
		public virtual extern SQLDMO_SUBSYNC_TYPE SyncType { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700177F RID: 6015
		// (get) Token: 0x06002F52 RID: 12114
		// (set) Token: 0x06002F53 RID: 12115
		[DispId(12)]
		public virtual extern SQLDMO_SUBSTATUS_TYPE Status { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001780 RID: 6016
		// (get) Token: 0x06002F54 RID: 12116
		[DispId(13)]
		public virtual extern bool FullSubscription { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001781 RID: 6017
		// (get) Token: 0x06002F55 RID: 12117
		[DispId(14)]
		public virtual extern Schedule DistributionSchedule { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001782 RID: 6018
		// (get) Token: 0x06002F56 RID: 12118
		[DispId(15)]
		public virtual extern string Name { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001783 RID: 6019
		// (get) Token: 0x06002F57 RID: 12119
		[DispId(16)]
		public virtual extern SQLDMO_SUBSCRIPTION_TYPE SubscriptionType { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001784 RID: 6020
		// (get) Token: 0x06002F58 RID: 12120
		// (set) Token: 0x06002F59 RID: 12121
		[DispId(17)]
		public virtual extern SQLDMO_TRANSUBSCRIBER_TYPE SubscriberType { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001785 RID: 6021
		// (get) Token: 0x06002F5A RID: 12122
		[DispId(19)]
		public virtual extern string DistributionJobID { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001786 RID: 6022
		// (set) Token: 0x06002F5B RID: 12123
		[DispId(20)]
		public virtual extern bool EnabledForSyncMgr { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002F5C RID: 12124
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x06002F5D RID: 12125
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void BeginAlter();

		// Token: 0x06002F5E RID: 12126
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DoAlter();

		// Token: 0x06002F5F RID: 12127
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CancelAlter();

		// Token: 0x06002F60 RID: 12128
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x06002F61 RID: 12129
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ReInitialize();

		// Token: 0x17001787 RID: 6023
		// (get) Token: 0x06002F62 RID: 12130
		// (set) Token: 0x06002F63 RID: 12131
		[DispId(21)]
		public virtual extern bool AgentOffload { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001788 RID: 6024
		// (get) Token: 0x06002F64 RID: 12132
		// (set) Token: 0x06002F65 RID: 12133
		[DispId(22)]
		public virtual extern string AgentOffloadServer { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001789 RID: 6025
		// (get) Token: 0x06002F66 RID: 12134
		// (set) Token: 0x06002F67 RID: 12135
		[DispId(23)]
		public virtual extern string DTSPackageName { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700178A RID: 6026
		// (set) Token: 0x06002F68 RID: 12136
		[DispId(24)]
		public virtual extern string DTSPackagePassword { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700178B RID: 6027
		// (get) Token: 0x06002F69 RID: 12137
		// (set) Token: 0x06002F6A RID: 12138
		[DispId(25)]
		public virtual extern SQLDMO_REPLDTSLOC_TYPE DTSPackageLocation { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700178C RID: 6028
		// (get) Token: 0x06002F6B RID: 12139
		public virtual extern Application _TransSubscription_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700178D RID: 6029
		// (get) Token: 0x06002F6C RID: 12140
		public virtual extern _IVSQLDMOStdObject _TransSubscription_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700178E RID: 6030
		// (get) Token: 0x06002F6D RID: 12141
		// (set) Token: 0x06002F6E RID: 12142
		public virtual extern int _TransSubscription_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700178F RID: 6031
		// (get) Token: 0x06002F6F RID: 12143
		public virtual extern SQLDMO_OBJECT_TYPE _TransSubscription_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001790 RID: 6032
		// (get) Token: 0x06002F70 RID: 12144
		public virtual extern Properties _TransSubscription_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001791 RID: 6033
		// (get) Token: 0x06002F71 RID: 12145
		// (set) Token: 0x06002F72 RID: 12146
		public virtual extern string _TransSubscription_Subscriber { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001792 RID: 6034
		// (get) Token: 0x06002F73 RID: 12147
		// (set) Token: 0x06002F74 RID: 12148
		public virtual extern string _TransSubscription_SubscriptionDB { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001793 RID: 6035
		// (get) Token: 0x06002F75 RID: 12149
		// (set) Token: 0x06002F76 RID: 12150
		public virtual extern SQLDMO_SUBSYNC_TYPE _TransSubscription_SyncType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001794 RID: 6036
		// (get) Token: 0x06002F77 RID: 12151
		// (set) Token: 0x06002F78 RID: 12152
		public virtual extern SQLDMO_SUBSTATUS_TYPE _TransSubscription_Status { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001795 RID: 6037
		// (get) Token: 0x06002F79 RID: 12153
		public virtual extern bool _TransSubscription_FullSubscription { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001796 RID: 6038
		// (get) Token: 0x06002F7A RID: 12154
		public virtual extern Schedule _TransSubscription_DistributionSchedule { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001797 RID: 6039
		// (get) Token: 0x06002F7B RID: 12155
		public virtual extern string _TransSubscription_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001798 RID: 6040
		// (get) Token: 0x06002F7C RID: 12156
		public virtual extern SQLDMO_SUBSCRIPTION_TYPE _TransSubscription_SubscriptionType { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001799 RID: 6041
		// (get) Token: 0x06002F7D RID: 12157
		// (set) Token: 0x06002F7E RID: 12158
		public virtual extern SQLDMO_TRANSUBSCRIBER_TYPE _TransSubscription_SubscriberType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700179A RID: 6042
		// (get) Token: 0x06002F7F RID: 12159
		public virtual extern string _TransSubscription_DistributionJobID { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700179B RID: 6043
		// (set) Token: 0x06002F80 RID: 12160
		public virtual extern bool _TransSubscription_EnabledForSyncMgr { [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002F81 RID: 12161
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _TransSubscription_Remove();

		// Token: 0x06002F82 RID: 12162
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _TransSubscription_BeginAlter();

		// Token: 0x06002F83 RID: 12163
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _TransSubscription_DoAlter();

		// Token: 0x06002F84 RID: 12164
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _TransSubscription_CancelAlter();

		// Token: 0x06002F85 RID: 12165
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _TransSubscription_Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x06002F86 RID: 12166
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _TransSubscription_ReInitialize();
	}
}
