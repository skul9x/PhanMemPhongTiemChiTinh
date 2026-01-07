using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x0200019E RID: 414
	[Guid("10030B00-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(2)]
	[ClassInterface(0)]
	[ComImport]
	public class TransPullSubscriptionClass : _TransPullSubscription, TransPullSubscription, _TransPullSubscription2
	{
		// Token: 0x06001F3B RID: 7995
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern TransPullSubscriptionClass();

		// Token: 0x17000F78 RID: 3960
		// (get) Token: 0x06001F3C RID: 7996
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F79 RID: 3961
		// (get) Token: 0x06001F3D RID: 7997
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F7A RID: 3962
		// (get) Token: 0x06001F3E RID: 7998
		// (set) Token: 0x06001F3F RID: 7999
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F7B RID: 3963
		// (get) Token: 0x06001F40 RID: 8000
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F7C RID: 3964
		// (get) Token: 0x06001F41 RID: 8001
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F7D RID: 3965
		// (get) Token: 0x06001F42 RID: 8002
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000F7E RID: 3966
		// (get) Token: 0x06001F43 RID: 8003
		// (set) Token: 0x06001F44 RID: 8004
		[DispId(10)]
		public virtual extern string Publisher { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000F7F RID: 3967
		// (get) Token: 0x06001F45 RID: 8005
		// (set) Token: 0x06001F46 RID: 8006
		[DispId(11)]
		public virtual extern string PublicationDB { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000F80 RID: 3968
		// (get) Token: 0x06001F47 RID: 8007
		// (set) Token: 0x06001F48 RID: 8008
		[DispId(12)]
		public virtual extern string Publication { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000F81 RID: 3969
		// (get) Token: 0x06001F49 RID: 8009
		// (set) Token: 0x06001F4A RID: 8010
		[DispId(13)]
		public virtual extern string Description { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000F82 RID: 3970
		// (get) Token: 0x06001F4B RID: 8011
		// (set) Token: 0x06001F4C RID: 8012
		[DispId(14)]
		public virtual extern SQLDMO_SUBSCRIPTION_TYPE SubscriptionType { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F83 RID: 3971
		// (get) Token: 0x06001F4D RID: 8013
		// (set) Token: 0x06001F4E RID: 8014
		[DispId(15)]
		public virtual extern SQLDMO_TRANSUBSCRIBER_TYPE SubscriberType { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F84 RID: 3972
		// (get) Token: 0x06001F4F RID: 8015
		// (set) Token: 0x06001F50 RID: 8016
		[DispId(16)]
		public virtual extern string Distributor { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000F85 RID: 3973
		// (get) Token: 0x06001F51 RID: 8017
		[DispId(17)]
		public virtual extern ReplicationSecurity PublisherSecurity { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F86 RID: 3974
		// (get) Token: 0x06001F52 RID: 8018
		[DispId(18)]
		public virtual extern ReplicationSecurity DistributorSecurity { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F87 RID: 3975
		// (set) Token: 0x06001F53 RID: 8019
		[DispId(19)]
		public virtual extern SQLDMO_SECURITY_TYPE SubscriberSecurityMode { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F88 RID: 3976
		// (set) Token: 0x06001F54 RID: 8020
		[DispId(20)]
		public virtual extern string SubscriberLogin { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000F89 RID: 3977
		// (set) Token: 0x06001F55 RID: 8021
		[DispId(21)]
		public virtual extern string SubscriberPassword { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000F8A RID: 3978
		// (get) Token: 0x06001F56 RID: 8022
		// (set) Token: 0x06001F57 RID: 8023
		[DispId(22)]
		public virtual extern bool EnabledForSyncMgr { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F8B RID: 3979
		// (get) Token: 0x06001F58 RID: 8024
		// (set) Token: 0x06001F59 RID: 8025
		[DispId(23)]
		public virtual extern string FTPAddress { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000F8C RID: 3980
		// (get) Token: 0x06001F5A RID: 8026
		// (set) Token: 0x06001F5B RID: 8027
		[DispId(24)]
		public virtual extern uint FTPPort { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F8D RID: 3981
		// (get) Token: 0x06001F5C RID: 8028
		// (set) Token: 0x06001F5D RID: 8029
		[DispId(25)]
		public virtual extern string FTPLogin { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000F8E RID: 3982
		// (set) Token: 0x06001F5E RID: 8030
		[DispId(26)]
		public virtual extern string FTPPassword { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000F8F RID: 3983
		// (get) Token: 0x06001F5F RID: 8031
		[DispId(30)]
		public virtual extern Schedule DistributionSchedule { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F90 RID: 3984
		// (get) Token: 0x06001F60 RID: 8032
		[DispId(31)]
		public virtual extern string DistributionJobID { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000F91 RID: 3985
		// (get) Token: 0x06001F61 RID: 8033
		[DispId(32)]
		public virtual extern string LastDistributionDate { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000F92 RID: 3986
		// (get) Token: 0x06001F62 RID: 8034
		// (set) Token: 0x06001F63 RID: 8035
		[DispId(33)]
		public virtual extern SQLDMO_PUBATTRIB_TYPE PublicationAttributes { [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001F64 RID: 8036
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x06001F65 RID: 8037
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void BeginAlter();

		// Token: 0x06001F66 RID: 8038
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DoAlter();

		// Token: 0x06001F67 RID: 8039
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CancelAlter();

		// Token: 0x06001F68 RID: 8040
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x06001F69 RID: 8041
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumJobInfo();

		// Token: 0x06001F6A RID: 8042
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ReInitialize();

		// Token: 0x17000F93 RID: 3987
		// (get) Token: 0x06001F6B RID: 8043
		public virtual extern Application _TransPullSubscription2_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F94 RID: 3988
		// (get) Token: 0x06001F6C RID: 8044
		public virtual extern _IVSQLDMOStdObject _TransPullSubscription2_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F95 RID: 3989
		// (get) Token: 0x06001F6D RID: 8045
		// (set) Token: 0x06001F6E RID: 8046
		public virtual extern int _TransPullSubscription2_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F96 RID: 3990
		// (get) Token: 0x06001F6F RID: 8047
		public virtual extern SQLDMO_OBJECT_TYPE _TransPullSubscription2_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F97 RID: 3991
		// (get) Token: 0x06001F70 RID: 8048
		public virtual extern Properties _TransPullSubscription2_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F98 RID: 3992
		// (get) Token: 0x06001F71 RID: 8049
		public virtual extern string _TransPullSubscription2_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000F99 RID: 3993
		// (get) Token: 0x06001F72 RID: 8050
		// (set) Token: 0x06001F73 RID: 8051
		public virtual extern string _TransPullSubscription2_Publisher { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000F9A RID: 3994
		// (get) Token: 0x06001F74 RID: 8052
		// (set) Token: 0x06001F75 RID: 8053
		public virtual extern string _TransPullSubscription2_PublicationDB { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000F9B RID: 3995
		// (get) Token: 0x06001F76 RID: 8054
		// (set) Token: 0x06001F77 RID: 8055
		public virtual extern string _TransPullSubscription2_Publication { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000F9C RID: 3996
		// (get) Token: 0x06001F78 RID: 8056
		// (set) Token: 0x06001F79 RID: 8057
		public virtual extern string _TransPullSubscription2_Description { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000F9D RID: 3997
		// (get) Token: 0x06001F7A RID: 8058
		// (set) Token: 0x06001F7B RID: 8059
		public virtual extern SQLDMO_SUBSCRIPTION_TYPE _TransPullSubscription2_SubscriptionType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F9E RID: 3998
		// (get) Token: 0x06001F7C RID: 8060
		// (set) Token: 0x06001F7D RID: 8061
		public virtual extern SQLDMO_TRANSUBSCRIBER_TYPE _TransPullSubscription2_SubscriberType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F9F RID: 3999
		// (get) Token: 0x06001F7E RID: 8062
		// (set) Token: 0x06001F7F RID: 8063
		public virtual extern string _TransPullSubscription2_Distributor { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000FA0 RID: 4000
		// (get) Token: 0x06001F80 RID: 8064
		public virtual extern ReplicationSecurity _TransPullSubscription2_PublisherSecurity { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FA1 RID: 4001
		// (get) Token: 0x06001F81 RID: 8065
		public virtual extern ReplicationSecurity _TransPullSubscription2_DistributorSecurity { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FA2 RID: 4002
		// (set) Token: 0x06001F82 RID: 8066
		public virtual extern SQLDMO_SECURITY_TYPE _TransPullSubscription2_SubscriberSecurityMode { [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FA3 RID: 4003
		// (set) Token: 0x06001F83 RID: 8067
		public virtual extern string _TransPullSubscription2_SubscriberLogin { [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000FA4 RID: 4004
		// (set) Token: 0x06001F84 RID: 8068
		public virtual extern string _TransPullSubscription2_SubscriberPassword { [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000FA5 RID: 4005
		// (get) Token: 0x06001F85 RID: 8069
		// (set) Token: 0x06001F86 RID: 8070
		public virtual extern bool _TransPullSubscription2_EnabledForSyncMgr { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FA6 RID: 4006
		// (get) Token: 0x06001F87 RID: 8071
		// (set) Token: 0x06001F88 RID: 8072
		public virtual extern string _TransPullSubscription2_FTPAddress { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000FA7 RID: 4007
		// (get) Token: 0x06001F89 RID: 8073
		// (set) Token: 0x06001F8A RID: 8074
		public virtual extern uint _TransPullSubscription2_FTPPort { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FA8 RID: 4008
		// (get) Token: 0x06001F8B RID: 8075
		// (set) Token: 0x06001F8C RID: 8076
		public virtual extern string _TransPullSubscription2_FTPLogin { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000FA9 RID: 4009
		// (set) Token: 0x06001F8D RID: 8077
		public virtual extern string _TransPullSubscription2_FTPPassword { [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000FAA RID: 4010
		// (get) Token: 0x06001F8E RID: 8078
		public virtual extern Schedule _TransPullSubscription2_DistributionSchedule { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FAB RID: 4011
		// (get) Token: 0x06001F8F RID: 8079
		public virtual extern string _TransPullSubscription2_DistributionJobID { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000FAC RID: 4012
		// (get) Token: 0x06001F90 RID: 8080
		public virtual extern string _TransPullSubscription2_LastDistributionDate { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000FAD RID: 4013
		// (get) Token: 0x06001F91 RID: 8081
		// (set) Token: 0x06001F92 RID: 8082
		public virtual extern SQLDMO_PUBATTRIB_TYPE _TransPullSubscription2_PublicationAttributes { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001F93 RID: 8083
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _TransPullSubscription2_Remove();

		// Token: 0x06001F94 RID: 8084
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _TransPullSubscription2_BeginAlter();

		// Token: 0x06001F95 RID: 8085
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _TransPullSubscription2_DoAlter();

		// Token: 0x06001F96 RID: 8086
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _TransPullSubscription2_CancelAlter();

		// Token: 0x06001F97 RID: 8087
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _TransPullSubscription2_Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x06001F98 RID: 8088
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _TransPullSubscription2_EnumJobInfo();

		// Token: 0x06001F99 RID: 8089
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _TransPullSubscription2_ReInitialize();

		// Token: 0x17000FAE RID: 4014
		// (get) Token: 0x06001F9A RID: 8090
		// (set) Token: 0x06001F9B RID: 8091
		public virtual extern string AltSnapshotFolder { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000FAF RID: 4015
		// (get) Token: 0x06001F9C RID: 8092
		// (set) Token: 0x06001F9D RID: 8093
		public virtual extern string WorkingDirectory { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000FB0 RID: 4016
		// (get) Token: 0x06001F9E RID: 8094
		// (set) Token: 0x06001F9F RID: 8095
		public virtual extern bool UseFTP { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FB1 RID: 4017
		// (get) Token: 0x06001FA0 RID: 8096
		// (set) Token: 0x06001FA1 RID: 8097
		public virtual extern SQLDMO_PUBLICATION_TYPE PublicationType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FB2 RID: 4018
		// (get) Token: 0x06001FA2 RID: 8098
		// (set) Token: 0x06001FA3 RID: 8099
		public virtual extern string DTSPackageName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000FB3 RID: 4019
		// (set) Token: 0x06001FA4 RID: 8100
		public virtual extern string DTSPackagePassword { [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000FB4 RID: 4020
		// (get) Token: 0x06001FA5 RID: 8101
		// (set) Token: 0x06001FA6 RID: 8102
		public virtual extern SQLDMO_REPLDTSLOC_TYPE DTSPackageLocation { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FB5 RID: 4021
		// (get) Token: 0x06001FA7 RID: 8103
		// (set) Token: 0x06001FA8 RID: 8104
		public virtual extern bool AgentOffload { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FB6 RID: 4022
		// (get) Token: 0x06001FA9 RID: 8105
		// (set) Token: 0x06001FAA RID: 8106
		public virtual extern string AgentOffloadServer { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000FB7 RID: 4023
		// (get) Token: 0x06001FAB RID: 8107
		public virtual extern string SubscriptionID { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000FB8 RID: 4024
		// (get) Token: 0x06001FAC RID: 8108
		public virtual extern SQLDMO_TASKSTATUS_TYPE LastDistributionStatus { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000FB9 RID: 4025
		// (get) Token: 0x06001FAD RID: 8109
		public virtual extern string LastDistributionSummary { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000FBA RID: 4026
		// (get) Token: 0x06001FAE RID: 8110
		public virtual extern string LastDistributionSummaryTime { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
