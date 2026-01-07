using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001A0 RID: 416
	[TypeLibType(4288)]
	[Guid("10030B06-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface _TransPullSubscription : _IVSQLDMOStdObject
	{
		// Token: 0x17000FBB RID: 4027
		// (get) Token: 0x06001FAF RID: 8111
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FBC RID: 4028
		// (get) Token: 0x06001FB0 RID: 8112
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FBD RID: 4029
		// (get) Token: 0x06001FB1 RID: 8113
		// (set) Token: 0x06001FB2 RID: 8114
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FBE RID: 4030
		// (get) Token: 0x06001FB3 RID: 8115
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000FBF RID: 4031
		// (get) Token: 0x06001FB4 RID: 8116
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FC0 RID: 4032
		// (get) Token: 0x06001FB5 RID: 8117
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000FC1 RID: 4033
		// (get) Token: 0x06001FB6 RID: 8118
		// (set) Token: 0x06001FB7 RID: 8119
		[DispId(10)]
		string Publisher { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000FC2 RID: 4034
		// (get) Token: 0x06001FB8 RID: 8120
		// (set) Token: 0x06001FB9 RID: 8121
		[DispId(11)]
		string PublicationDB { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000FC3 RID: 4035
		// (get) Token: 0x06001FBA RID: 8122
		// (set) Token: 0x06001FBB RID: 8123
		[DispId(12)]
		string Publication { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000FC4 RID: 4036
		// (get) Token: 0x06001FBC RID: 8124
		// (set) Token: 0x06001FBD RID: 8125
		[DispId(13)]
		string Description { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000FC5 RID: 4037
		// (get) Token: 0x06001FBE RID: 8126
		// (set) Token: 0x06001FBF RID: 8127
		[DispId(14)]
		SQLDMO_SUBSCRIPTION_TYPE SubscriptionType { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FC6 RID: 4038
		// (get) Token: 0x06001FC0 RID: 8128
		// (set) Token: 0x06001FC1 RID: 8129
		[DispId(15)]
		SQLDMO_TRANSUBSCRIBER_TYPE SubscriberType { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FC7 RID: 4039
		// (get) Token: 0x06001FC2 RID: 8130
		// (set) Token: 0x06001FC3 RID: 8131
		[DispId(16)]
		string Distributor { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000FC8 RID: 4040
		// (get) Token: 0x06001FC4 RID: 8132
		[DispId(17)]
		ReplicationSecurity PublisherSecurity { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FC9 RID: 4041
		// (get) Token: 0x06001FC5 RID: 8133
		[DispId(18)]
		ReplicationSecurity DistributorSecurity { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FCA RID: 4042
		// (set) Token: 0x06001FC6 RID: 8134
		[DispId(19)]
		SQLDMO_SECURITY_TYPE SubscriberSecurityMode { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FCB RID: 4043
		// (set) Token: 0x06001FC7 RID: 8135
		[DispId(20)]
		string SubscriberLogin { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000FCC RID: 4044
		// (set) Token: 0x06001FC8 RID: 8136
		[DispId(21)]
		string SubscriberPassword { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000FCD RID: 4045
		// (get) Token: 0x06001FC9 RID: 8137
		// (set) Token: 0x06001FCA RID: 8138
		[DispId(22)]
		bool EnabledForSyncMgr { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FCE RID: 4046
		// (get) Token: 0x06001FCB RID: 8139
		// (set) Token: 0x06001FCC RID: 8140
		[DispId(23)]
		string FTPAddress { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000FCF RID: 4047
		// (get) Token: 0x06001FCD RID: 8141
		// (set) Token: 0x06001FCE RID: 8142
		[DispId(24)]
		uint FTPPort { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FD0 RID: 4048
		// (get) Token: 0x06001FCF RID: 8143
		// (set) Token: 0x06001FD0 RID: 8144
		[DispId(25)]
		string FTPLogin { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000FD1 RID: 4049
		// (set) Token: 0x06001FD1 RID: 8145
		[DispId(26)]
		string FTPPassword { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000FD2 RID: 4050
		// (get) Token: 0x06001FD2 RID: 8146
		[DispId(30)]
		Schedule DistributionSchedule { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FD3 RID: 4051
		// (get) Token: 0x06001FD3 RID: 8147
		[DispId(31)]
		string DistributionJobID { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000FD4 RID: 4052
		// (get) Token: 0x06001FD4 RID: 8148
		[DispId(32)]
		string LastDistributionDate { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000FD5 RID: 4053
		// (get) Token: 0x06001FD5 RID: 8149
		// (set) Token: 0x06001FD6 RID: 8150
		[DispId(33)]
		SQLDMO_PUBATTRIB_TYPE PublicationAttributes { [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001FD7 RID: 8151
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();

		// Token: 0x06001FD8 RID: 8152
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeginAlter();

		// Token: 0x06001FD9 RID: 8153
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DoAlter();

		// Token: 0x06001FDA RID: 8154
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CancelAlter();

		// Token: 0x06001FDB RID: 8155
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x06001FDC RID: 8156
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumJobInfo();

		// Token: 0x06001FDD RID: 8157
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReInitialize();
	}
}
