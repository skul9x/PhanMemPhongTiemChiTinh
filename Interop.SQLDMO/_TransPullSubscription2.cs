using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001A1 RID: 417
	[TypeLibType(4288)]
	[Guid("10030B16-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface _TransPullSubscription2 : _TransPullSubscription
	{
		// Token: 0x17000FD6 RID: 4054
		// (get) Token: 0x06001FDE RID: 8158
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FD7 RID: 4055
		// (get) Token: 0x06001FDF RID: 8159
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FD8 RID: 4056
		// (get) Token: 0x06001FE0 RID: 8160
		// (set) Token: 0x06001FE1 RID: 8161
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FD9 RID: 4057
		// (get) Token: 0x06001FE2 RID: 8162
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000FDA RID: 4058
		// (get) Token: 0x06001FE3 RID: 8163
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FDB RID: 4059
		// (get) Token: 0x06001FE4 RID: 8164
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000FDC RID: 4060
		// (get) Token: 0x06001FE5 RID: 8165
		// (set) Token: 0x06001FE6 RID: 8166
		[DispId(10)]
		string Publisher { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000FDD RID: 4061
		// (get) Token: 0x06001FE7 RID: 8167
		// (set) Token: 0x06001FE8 RID: 8168
		[DispId(11)]
		string PublicationDB { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000FDE RID: 4062
		// (get) Token: 0x06001FE9 RID: 8169
		// (set) Token: 0x06001FEA RID: 8170
		[DispId(12)]
		string Publication { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000FDF RID: 4063
		// (get) Token: 0x06001FEB RID: 8171
		// (set) Token: 0x06001FEC RID: 8172
		[DispId(13)]
		string Description { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000FE0 RID: 4064
		// (get) Token: 0x06001FED RID: 8173
		// (set) Token: 0x06001FEE RID: 8174
		[DispId(14)]
		SQLDMO_SUBSCRIPTION_TYPE SubscriptionType { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FE1 RID: 4065
		// (get) Token: 0x06001FEF RID: 8175
		// (set) Token: 0x06001FF0 RID: 8176
		[DispId(15)]
		SQLDMO_TRANSUBSCRIBER_TYPE SubscriberType { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FE2 RID: 4066
		// (get) Token: 0x06001FF1 RID: 8177
		// (set) Token: 0x06001FF2 RID: 8178
		[DispId(16)]
		string Distributor { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000FE3 RID: 4067
		// (get) Token: 0x06001FF3 RID: 8179
		[DispId(17)]
		ReplicationSecurity PublisherSecurity { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FE4 RID: 4068
		// (get) Token: 0x06001FF4 RID: 8180
		[DispId(18)]
		ReplicationSecurity DistributorSecurity { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FE5 RID: 4069
		// (set) Token: 0x06001FF5 RID: 8181
		[DispId(19)]
		SQLDMO_SECURITY_TYPE SubscriberSecurityMode { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FE6 RID: 4070
		// (set) Token: 0x06001FF6 RID: 8182
		[DispId(20)]
		string SubscriberLogin { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000FE7 RID: 4071
		// (set) Token: 0x06001FF7 RID: 8183
		[DispId(21)]
		string SubscriberPassword { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000FE8 RID: 4072
		// (get) Token: 0x06001FF8 RID: 8184
		// (set) Token: 0x06001FF9 RID: 8185
		[DispId(22)]
		bool EnabledForSyncMgr { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FE9 RID: 4073
		// (get) Token: 0x06001FFA RID: 8186
		// (set) Token: 0x06001FFB RID: 8187
		[DispId(23)]
		string FTPAddress { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000FEA RID: 4074
		// (get) Token: 0x06001FFC RID: 8188
		// (set) Token: 0x06001FFD RID: 8189
		[DispId(24)]
		uint FTPPort { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FEB RID: 4075
		// (get) Token: 0x06001FFE RID: 8190
		// (set) Token: 0x06001FFF RID: 8191
		[DispId(25)]
		string FTPLogin { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000FEC RID: 4076
		// (set) Token: 0x06002000 RID: 8192
		[DispId(26)]
		string FTPPassword { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000FED RID: 4077
		// (get) Token: 0x06002001 RID: 8193
		[DispId(30)]
		Schedule DistributionSchedule { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FEE RID: 4078
		// (get) Token: 0x06002002 RID: 8194
		[DispId(31)]
		string DistributionJobID { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000FEF RID: 4079
		// (get) Token: 0x06002003 RID: 8195
		[DispId(32)]
		string LastDistributionDate { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000FF0 RID: 4080
		// (get) Token: 0x06002004 RID: 8196
		// (set) Token: 0x06002005 RID: 8197
		[DispId(33)]
		SQLDMO_PUBATTRIB_TYPE PublicationAttributes { [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002006 RID: 8198
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();

		// Token: 0x06002007 RID: 8199
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeginAlter();

		// Token: 0x06002008 RID: 8200
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DoAlter();

		// Token: 0x06002009 RID: 8201
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CancelAlter();

		// Token: 0x0600200A RID: 8202
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x0600200B RID: 8203
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumJobInfo();

		// Token: 0x0600200C RID: 8204
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReInitialize();

		// Token: 0x17000FF1 RID: 4081
		// (get) Token: 0x0600200D RID: 8205
		// (set) Token: 0x0600200E RID: 8206
		[DispId(27)]
		string AltSnapshotFolder { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000FF2 RID: 4082
		// (get) Token: 0x0600200F RID: 8207
		// (set) Token: 0x06002010 RID: 8208
		[DispId(28)]
		string WorkingDirectory { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000FF3 RID: 4083
		// (get) Token: 0x06002011 RID: 8209
		// (set) Token: 0x06002012 RID: 8210
		[DispId(29)]
		bool UseFTP { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FF4 RID: 4084
		// (get) Token: 0x06002013 RID: 8211
		// (set) Token: 0x06002014 RID: 8212
		[DispId(34)]
		SQLDMO_PUBLICATION_TYPE PublicationType { [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FF5 RID: 4085
		// (get) Token: 0x06002015 RID: 8213
		// (set) Token: 0x06002016 RID: 8214
		[DispId(35)]
		string DTSPackageName { [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000FF6 RID: 4086
		// (set) Token: 0x06002017 RID: 8215
		[DispId(36)]
		string DTSPackagePassword { [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000FF7 RID: 4087
		// (get) Token: 0x06002018 RID: 8216
		// (set) Token: 0x06002019 RID: 8217
		[DispId(37)]
		SQLDMO_REPLDTSLOC_TYPE DTSPackageLocation { [DispId(37)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(37)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FF8 RID: 4088
		// (get) Token: 0x0600201A RID: 8218
		// (set) Token: 0x0600201B RID: 8219
		[DispId(38)]
		bool AgentOffload { [DispId(38)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(38)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FF9 RID: 4089
		// (get) Token: 0x0600201C RID: 8220
		// (set) Token: 0x0600201D RID: 8221
		[DispId(39)]
		string AgentOffloadServer { [DispId(39)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(39)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000FFA RID: 4090
		// (get) Token: 0x0600201E RID: 8222
		[DispId(40)]
		string SubscriptionID { [DispId(40)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000FFB RID: 4091
		// (get) Token: 0x0600201F RID: 8223
		[DispId(41)]
		SQLDMO_TASKSTATUS_TYPE LastDistributionStatus { [DispId(41)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000FFC RID: 4092
		// (get) Token: 0x06002020 RID: 8224
		[DispId(42)]
		string LastDistributionSummary { [DispId(42)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000FFD RID: 4093
		// (get) Token: 0x06002021 RID: 8225
		[DispId(43)]
		string LastDistributionSummaryTime { [DispId(43)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
