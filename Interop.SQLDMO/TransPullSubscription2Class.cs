using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x0200020F RID: 527
	[Guid("10030BC1-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(2)]
	[ClassInterface(0)]
	[ComImport]
	public class TransPullSubscription2Class : _TransPullSubscription2, TransPullSubscription2, _TransPullSubscription
	{
		// Token: 0x06002F87 RID: 12167
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern TransPullSubscription2Class();

		// Token: 0x1700179C RID: 6044
		// (get) Token: 0x06002F88 RID: 12168
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700179D RID: 6045
		// (get) Token: 0x06002F89 RID: 12169
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700179E RID: 6046
		// (get) Token: 0x06002F8A RID: 12170
		// (set) Token: 0x06002F8B RID: 12171
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700179F RID: 6047
		// (get) Token: 0x06002F8C RID: 12172
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170017A0 RID: 6048
		// (get) Token: 0x06002F8D RID: 12173
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170017A1 RID: 6049
		// (get) Token: 0x06002F8E RID: 12174
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170017A2 RID: 6050
		// (get) Token: 0x06002F8F RID: 12175
		// (set) Token: 0x06002F90 RID: 12176
		[DispId(10)]
		public virtual extern string Publisher { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170017A3 RID: 6051
		// (get) Token: 0x06002F91 RID: 12177
		// (set) Token: 0x06002F92 RID: 12178
		[DispId(11)]
		public virtual extern string PublicationDB { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170017A4 RID: 6052
		// (get) Token: 0x06002F93 RID: 12179
		// (set) Token: 0x06002F94 RID: 12180
		[DispId(12)]
		public virtual extern string Publication { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170017A5 RID: 6053
		// (get) Token: 0x06002F95 RID: 12181
		// (set) Token: 0x06002F96 RID: 12182
		[DispId(13)]
		public virtual extern string Description { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170017A6 RID: 6054
		// (get) Token: 0x06002F97 RID: 12183
		// (set) Token: 0x06002F98 RID: 12184
		[DispId(14)]
		public virtual extern SQLDMO_SUBSCRIPTION_TYPE SubscriptionType { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017A7 RID: 6055
		// (get) Token: 0x06002F99 RID: 12185
		// (set) Token: 0x06002F9A RID: 12186
		[DispId(15)]
		public virtual extern SQLDMO_TRANSUBSCRIBER_TYPE SubscriberType { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017A8 RID: 6056
		// (get) Token: 0x06002F9B RID: 12187
		// (set) Token: 0x06002F9C RID: 12188
		[DispId(16)]
		public virtual extern string Distributor { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170017A9 RID: 6057
		// (get) Token: 0x06002F9D RID: 12189
		[DispId(17)]
		public virtual extern ReplicationSecurity PublisherSecurity { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170017AA RID: 6058
		// (get) Token: 0x06002F9E RID: 12190
		[DispId(18)]
		public virtual extern ReplicationSecurity DistributorSecurity { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170017AB RID: 6059
		// (set) Token: 0x06002F9F RID: 12191
		[DispId(19)]
		public virtual extern SQLDMO_SECURITY_TYPE SubscriberSecurityMode { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017AC RID: 6060
		// (set) Token: 0x06002FA0 RID: 12192
		[DispId(20)]
		public virtual extern string SubscriberLogin { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170017AD RID: 6061
		// (set) Token: 0x06002FA1 RID: 12193
		[DispId(21)]
		public virtual extern string SubscriberPassword { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170017AE RID: 6062
		// (get) Token: 0x06002FA2 RID: 12194
		// (set) Token: 0x06002FA3 RID: 12195
		[DispId(22)]
		public virtual extern bool EnabledForSyncMgr { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017AF RID: 6063
		// (get) Token: 0x06002FA4 RID: 12196
		// (set) Token: 0x06002FA5 RID: 12197
		[DispId(23)]
		public virtual extern string FTPAddress { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170017B0 RID: 6064
		// (get) Token: 0x06002FA6 RID: 12198
		// (set) Token: 0x06002FA7 RID: 12199
		[DispId(24)]
		public virtual extern uint FTPPort { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017B1 RID: 6065
		// (get) Token: 0x06002FA8 RID: 12200
		// (set) Token: 0x06002FA9 RID: 12201
		[DispId(25)]
		public virtual extern string FTPLogin { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170017B2 RID: 6066
		// (set) Token: 0x06002FAA RID: 12202
		[DispId(26)]
		public virtual extern string FTPPassword { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170017B3 RID: 6067
		// (get) Token: 0x06002FAB RID: 12203
		[DispId(30)]
		public virtual extern Schedule DistributionSchedule { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170017B4 RID: 6068
		// (get) Token: 0x06002FAC RID: 12204
		[DispId(31)]
		public virtual extern string DistributionJobID { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170017B5 RID: 6069
		// (get) Token: 0x06002FAD RID: 12205
		[DispId(32)]
		public virtual extern string LastDistributionDate { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170017B6 RID: 6070
		// (get) Token: 0x06002FAE RID: 12206
		// (set) Token: 0x06002FAF RID: 12207
		[DispId(33)]
		public virtual extern SQLDMO_PUBATTRIB_TYPE PublicationAttributes { [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002FB0 RID: 12208
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x06002FB1 RID: 12209
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void BeginAlter();

		// Token: 0x06002FB2 RID: 12210
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DoAlter();

		// Token: 0x06002FB3 RID: 12211
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CancelAlter();

		// Token: 0x06002FB4 RID: 12212
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x06002FB5 RID: 12213
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumJobInfo();

		// Token: 0x06002FB6 RID: 12214
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ReInitialize();

		// Token: 0x170017B7 RID: 6071
		// (get) Token: 0x06002FB7 RID: 12215
		// (set) Token: 0x06002FB8 RID: 12216
		[DispId(27)]
		public virtual extern string AltSnapshotFolder { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170017B8 RID: 6072
		// (get) Token: 0x06002FB9 RID: 12217
		// (set) Token: 0x06002FBA RID: 12218
		[DispId(28)]
		public virtual extern string WorkingDirectory { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170017B9 RID: 6073
		// (get) Token: 0x06002FBB RID: 12219
		// (set) Token: 0x06002FBC RID: 12220
		[DispId(29)]
		public virtual extern bool UseFTP { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017BA RID: 6074
		// (get) Token: 0x06002FBD RID: 12221
		// (set) Token: 0x06002FBE RID: 12222
		[DispId(34)]
		public virtual extern SQLDMO_PUBLICATION_TYPE PublicationType { [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017BB RID: 6075
		// (get) Token: 0x06002FBF RID: 12223
		// (set) Token: 0x06002FC0 RID: 12224
		[DispId(35)]
		public virtual extern string DTSPackageName { [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170017BC RID: 6076
		// (set) Token: 0x06002FC1 RID: 12225
		[DispId(36)]
		public virtual extern string DTSPackagePassword { [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170017BD RID: 6077
		// (get) Token: 0x06002FC2 RID: 12226
		// (set) Token: 0x06002FC3 RID: 12227
		[DispId(37)]
		public virtual extern SQLDMO_REPLDTSLOC_TYPE DTSPackageLocation { [DispId(37)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(37)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017BE RID: 6078
		// (get) Token: 0x06002FC4 RID: 12228
		// (set) Token: 0x06002FC5 RID: 12229
		[DispId(38)]
		public virtual extern bool AgentOffload { [DispId(38)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(38)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017BF RID: 6079
		// (get) Token: 0x06002FC6 RID: 12230
		// (set) Token: 0x06002FC7 RID: 12231
		[DispId(39)]
		public virtual extern string AgentOffloadServer { [DispId(39)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(39)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170017C0 RID: 6080
		// (get) Token: 0x06002FC8 RID: 12232
		[DispId(40)]
		public virtual extern string SubscriptionID { [DispId(40)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170017C1 RID: 6081
		// (get) Token: 0x06002FC9 RID: 12233
		[DispId(41)]
		public virtual extern SQLDMO_TASKSTATUS_TYPE LastDistributionStatus { [DispId(41)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170017C2 RID: 6082
		// (get) Token: 0x06002FCA RID: 12234
		[DispId(42)]
		public virtual extern string LastDistributionSummary { [DispId(42)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170017C3 RID: 6083
		// (get) Token: 0x06002FCB RID: 12235
		[DispId(43)]
		public virtual extern string LastDistributionSummaryTime { [DispId(43)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170017C4 RID: 6084
		// (get) Token: 0x06002FCC RID: 12236
		public virtual extern Application _TransPullSubscription_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170017C5 RID: 6085
		// (get) Token: 0x06002FCD RID: 12237
		public virtual extern _IVSQLDMOStdObject _TransPullSubscription_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170017C6 RID: 6086
		// (get) Token: 0x06002FCE RID: 12238
		// (set) Token: 0x06002FCF RID: 12239
		public virtual extern int _TransPullSubscription_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017C7 RID: 6087
		// (get) Token: 0x06002FD0 RID: 12240
		public virtual extern SQLDMO_OBJECT_TYPE _TransPullSubscription_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170017C8 RID: 6088
		// (get) Token: 0x06002FD1 RID: 12241
		public virtual extern Properties _TransPullSubscription_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170017C9 RID: 6089
		// (get) Token: 0x06002FD2 RID: 12242
		public virtual extern string _TransPullSubscription_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170017CA RID: 6090
		// (get) Token: 0x06002FD3 RID: 12243
		// (set) Token: 0x06002FD4 RID: 12244
		public virtual extern string _TransPullSubscription_Publisher { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170017CB RID: 6091
		// (get) Token: 0x06002FD5 RID: 12245
		// (set) Token: 0x06002FD6 RID: 12246
		public virtual extern string _TransPullSubscription_PublicationDB { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170017CC RID: 6092
		// (get) Token: 0x06002FD7 RID: 12247
		// (set) Token: 0x06002FD8 RID: 12248
		public virtual extern string _TransPullSubscription_Publication { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170017CD RID: 6093
		// (get) Token: 0x06002FD9 RID: 12249
		// (set) Token: 0x06002FDA RID: 12250
		public virtual extern string _TransPullSubscription_Description { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170017CE RID: 6094
		// (get) Token: 0x06002FDB RID: 12251
		// (set) Token: 0x06002FDC RID: 12252
		public virtual extern SQLDMO_SUBSCRIPTION_TYPE _TransPullSubscription_SubscriptionType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017CF RID: 6095
		// (get) Token: 0x06002FDD RID: 12253
		// (set) Token: 0x06002FDE RID: 12254
		public virtual extern SQLDMO_TRANSUBSCRIBER_TYPE _TransPullSubscription_SubscriberType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017D0 RID: 6096
		// (get) Token: 0x06002FDF RID: 12255
		// (set) Token: 0x06002FE0 RID: 12256
		public virtual extern string _TransPullSubscription_Distributor { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170017D1 RID: 6097
		// (get) Token: 0x06002FE1 RID: 12257
		public virtual extern ReplicationSecurity _TransPullSubscription_PublisherSecurity { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170017D2 RID: 6098
		// (get) Token: 0x06002FE2 RID: 12258
		public virtual extern ReplicationSecurity _TransPullSubscription_DistributorSecurity { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170017D3 RID: 6099
		// (set) Token: 0x06002FE3 RID: 12259
		public virtual extern SQLDMO_SECURITY_TYPE _TransPullSubscription_SubscriberSecurityMode { [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017D4 RID: 6100
		// (set) Token: 0x06002FE4 RID: 12260
		public virtual extern string _TransPullSubscription_SubscriberLogin { [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170017D5 RID: 6101
		// (set) Token: 0x06002FE5 RID: 12261
		public virtual extern string _TransPullSubscription_SubscriberPassword { [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170017D6 RID: 6102
		// (get) Token: 0x06002FE6 RID: 12262
		// (set) Token: 0x06002FE7 RID: 12263
		public virtual extern bool _TransPullSubscription_EnabledForSyncMgr { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017D7 RID: 6103
		// (get) Token: 0x06002FE8 RID: 12264
		// (set) Token: 0x06002FE9 RID: 12265
		public virtual extern string _TransPullSubscription_FTPAddress { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170017D8 RID: 6104
		// (get) Token: 0x06002FEA RID: 12266
		// (set) Token: 0x06002FEB RID: 12267
		public virtual extern uint _TransPullSubscription_FTPPort { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017D9 RID: 6105
		// (get) Token: 0x06002FEC RID: 12268
		// (set) Token: 0x06002FED RID: 12269
		public virtual extern string _TransPullSubscription_FTPLogin { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170017DA RID: 6106
		// (set) Token: 0x06002FEE RID: 12270
		public virtual extern string _TransPullSubscription_FTPPassword { [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170017DB RID: 6107
		// (get) Token: 0x06002FEF RID: 12271
		public virtual extern Schedule _TransPullSubscription_DistributionSchedule { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170017DC RID: 6108
		// (get) Token: 0x06002FF0 RID: 12272
		public virtual extern string _TransPullSubscription_DistributionJobID { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170017DD RID: 6109
		// (get) Token: 0x06002FF1 RID: 12273
		public virtual extern string _TransPullSubscription_LastDistributionDate { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170017DE RID: 6110
		// (get) Token: 0x06002FF2 RID: 12274
		// (set) Token: 0x06002FF3 RID: 12275
		public virtual extern SQLDMO_PUBATTRIB_TYPE _TransPullSubscription_PublicationAttributes { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002FF4 RID: 12276
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _TransPullSubscription_Remove();

		// Token: 0x06002FF5 RID: 12277
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _TransPullSubscription_BeginAlter();

		// Token: 0x06002FF6 RID: 12278
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _TransPullSubscription_DoAlter();

		// Token: 0x06002FF7 RID: 12279
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _TransPullSubscription_CancelAlter();

		// Token: 0x06002FF8 RID: 12280
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _TransPullSubscription_Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x06002FF9 RID: 12281
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _TransPullSubscription_EnumJobInfo();

		// Token: 0x06002FFA RID: 12282
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _TransPullSubscription_ReInitialize();
	}
}
