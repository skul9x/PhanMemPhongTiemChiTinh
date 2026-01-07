using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000159 RID: 345
	[TypeLibType(2)]
	[ClassInterface(0)]
	[Guid("10030700-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public class DistributionPublisherClass : _DistributionPublisher, DistributionPublisher, _DistributionPublisher2
	{
		// Token: 0x0600169C RID: 5788
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern DistributionPublisherClass();

		// Token: 0x17000B49 RID: 2889
		// (get) Token: 0x0600169D RID: 5789
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B4A RID: 2890
		// (get) Token: 0x0600169E RID: 5790
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B4B RID: 2891
		// (get) Token: 0x0600169F RID: 5791
		// (set) Token: 0x060016A0 RID: 5792
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B4C RID: 2892
		// (get) Token: 0x060016A1 RID: 5793
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B4D RID: 2893
		// (get) Token: 0x060016A2 RID: 5794
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B4E RID: 2894
		// (get) Token: 0x060016A3 RID: 5795
		// (set) Token: 0x060016A4 RID: 5796
		[DispId(10)]
		public virtual extern string Name { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B4F RID: 2895
		// (get) Token: 0x060016A5 RID: 5797
		// (set) Token: 0x060016A6 RID: 5798
		[DispId(11)]
		public virtual extern string DistributionDatabase { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B50 RID: 2896
		// (get) Token: 0x060016A7 RID: 5799
		[DispId(12)]
		public virtual extern ReplicationSecurity PublisherSecurity { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B51 RID: 2897
		// (get) Token: 0x060016A8 RID: 5800
		[DispId(14)]
		public virtual extern bool Enabled { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B52 RID: 2898
		// (get) Token: 0x060016A9 RID: 5801
		// (set) Token: 0x060016AA RID: 5802
		[DispId(15)]
		public virtual extern string DistributionWorkingDirectory { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B53 RID: 2899
		// (get) Token: 0x060016AB RID: 5803
		// (set) Token: 0x060016AC RID: 5804
		[DispId(16)]
		public virtual extern bool TrustedDistributorConnection { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B54 RID: 2900
		// (get) Token: 0x060016AD RID: 5805
		// (set) Token: 0x060016AE RID: 5806
		[DispId(17)]
		public virtual extern bool ThirdParty { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B55 RID: 2901
		// (get) Token: 0x060016AF RID: 5807
		[DispId(50)]
		public virtual extern DistributionPublications DistributionPublications { [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B56 RID: 2902
		// (get) Token: 0x060016B0 RID: 5808
		[DispId(51)]
		public virtual extern RegisteredSubscribers RegisteredSubscribers { [DispId(51)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060016B1 RID: 5809
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x060016B2 RID: 5810
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Refresh();

		// Token: 0x060016B3 RID: 5811
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void BeginAlter();

		// Token: 0x060016B4 RID: 5812
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DoAlter();

		// Token: 0x060016B5 RID: 5813
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CancelAlter();

		// Token: 0x060016B6 RID: 5814
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x060016B7 RID: 5815
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumSnapshotAgentSessions([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [In] SQLDMO_SESSION_TYPE SessionType, [In] int SessionDuration);

		// Token: 0x060016B8 RID: 5816
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumLogReaderAgentSessions([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [In] SQLDMO_SESSION_TYPE SessionType, [In] int SessionDuration);

		// Token: 0x060016B9 RID: 5817
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumDistributionAgentSessions([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [In] SQLDMO_SESSION_TYPE SessionType, [In] int SessionDuration);

		// Token: 0x060016BA RID: 5818
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumMergeAgentSessions([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [In] SQLDMO_SESSION_TYPE SessionType, [In] int SessionDuration);

		// Token: 0x060016BB RID: 5819
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumSnapshotAgentSessionDetails([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [MarshalAs(UnmanagedType.BStr)] [In] string SessionID);

		// Token: 0x060016BC RID: 5820
		[DispId(111)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumLogReaderAgentSessionDetails([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [MarshalAs(UnmanagedType.BStr)] [In] string SessionID);

		// Token: 0x060016BD RID: 5821
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumDistributionAgentSessionDetails([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [MarshalAs(UnmanagedType.BStr)] [In] string SessionID);

		// Token: 0x060016BE RID: 5822
		[DispId(113)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumMergeAgentSessionDetails([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [MarshalAs(UnmanagedType.BStr)] [In] string SessionID);

		// Token: 0x060016BF RID: 5823
		[DispId(114)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumAgentErrorRecords([In] int ErrorID);

		// Token: 0x060016C0 RID: 5824
		[DispId(115)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void GetAgentsStatus(out SQLDMO_TASKSTATUS_TYPE pRetValStatus, [MarshalAs(UnmanagedType.BStr)] out string pRetValTimeStamp);

		// Token: 0x17000B57 RID: 2903
		// (get) Token: 0x060016C1 RID: 5825
		public virtual extern Application _DistributionPublisher2_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B58 RID: 2904
		// (get) Token: 0x060016C2 RID: 5826
		public virtual extern _IVSQLDMOStdObject _DistributionPublisher2_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B59 RID: 2905
		// (get) Token: 0x060016C3 RID: 5827
		// (set) Token: 0x060016C4 RID: 5828
		public virtual extern int _DistributionPublisher2_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B5A RID: 2906
		// (get) Token: 0x060016C5 RID: 5829
		public virtual extern SQLDMO_OBJECT_TYPE _DistributionPublisher2_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B5B RID: 2907
		// (get) Token: 0x060016C6 RID: 5830
		public virtual extern Properties _DistributionPublisher2_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B5C RID: 2908
		// (get) Token: 0x060016C7 RID: 5831
		// (set) Token: 0x060016C8 RID: 5832
		public virtual extern string _DistributionPublisher2_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B5D RID: 2909
		// (get) Token: 0x060016C9 RID: 5833
		// (set) Token: 0x060016CA RID: 5834
		public virtual extern string _DistributionPublisher2_DistributionDatabase { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B5E RID: 2910
		// (get) Token: 0x060016CB RID: 5835
		public virtual extern ReplicationSecurity _DistributionPublisher2_PublisherSecurity { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B5F RID: 2911
		// (get) Token: 0x060016CC RID: 5836
		public virtual extern bool _DistributionPublisher2_Enabled { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B60 RID: 2912
		// (get) Token: 0x060016CD RID: 5837
		// (set) Token: 0x060016CE RID: 5838
		public virtual extern string _DistributionPublisher2_DistributionWorkingDirectory { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B61 RID: 2913
		// (get) Token: 0x060016CF RID: 5839
		// (set) Token: 0x060016D0 RID: 5840
		public virtual extern bool _DistributionPublisher2_TrustedDistributorConnection { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B62 RID: 2914
		// (get) Token: 0x060016D1 RID: 5841
		// (set) Token: 0x060016D2 RID: 5842
		public virtual extern bool _DistributionPublisher2_ThirdParty { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B63 RID: 2915
		// (get) Token: 0x060016D3 RID: 5843
		public virtual extern DistributionPublications _DistributionPublisher2_DistributionPublications { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B64 RID: 2916
		// (get) Token: 0x060016D4 RID: 5844
		public virtual extern RegisteredSubscribers _DistributionPublisher2_RegisteredSubscribers { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060016D5 RID: 5845
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _DistributionPublisher2_Remove();

		// Token: 0x060016D6 RID: 5846
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _DistributionPublisher2_Refresh();

		// Token: 0x060016D7 RID: 5847
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _DistributionPublisher2_BeginAlter();

		// Token: 0x060016D8 RID: 5848
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _DistributionPublisher2_DoAlter();

		// Token: 0x060016D9 RID: 5849
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _DistributionPublisher2_CancelAlter();

		// Token: 0x060016DA RID: 5850
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _DistributionPublisher2_Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x060016DB RID: 5851
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _DistributionPublisher2_EnumSnapshotAgentSessions([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [In] SQLDMO_SESSION_TYPE SessionType, [In] int SessionDuration);

		// Token: 0x060016DC RID: 5852
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _DistributionPublisher2_EnumLogReaderAgentSessions([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [In] SQLDMO_SESSION_TYPE SessionType, [In] int SessionDuration);

		// Token: 0x060016DD RID: 5853
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _DistributionPublisher2_EnumDistributionAgentSessions([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [In] SQLDMO_SESSION_TYPE SessionType, [In] int SessionDuration);

		// Token: 0x060016DE RID: 5854
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _DistributionPublisher2_EnumMergeAgentSessions([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [In] SQLDMO_SESSION_TYPE SessionType, [In] int SessionDuration);

		// Token: 0x060016DF RID: 5855
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _DistributionPublisher2_EnumSnapshotAgentSessionDetails([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [MarshalAs(UnmanagedType.BStr)] [In] string SessionID);

		// Token: 0x060016E0 RID: 5856
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _DistributionPublisher2_EnumLogReaderAgentSessionDetails([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [MarshalAs(UnmanagedType.BStr)] [In] string SessionID);

		// Token: 0x060016E1 RID: 5857
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _DistributionPublisher2_EnumDistributionAgentSessionDetails([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [MarshalAs(UnmanagedType.BStr)] [In] string SessionID);

		// Token: 0x060016E2 RID: 5858
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _DistributionPublisher2_EnumMergeAgentSessionDetails([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [MarshalAs(UnmanagedType.BStr)] [In] string SessionID);

		// Token: 0x060016E3 RID: 5859
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _DistributionPublisher2_EnumAgentErrorRecords([In] int ErrorID);

		// Token: 0x060016E4 RID: 5860
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _DistributionPublisher2_GetAgentsStatus(out SQLDMO_TASKSTATUS_TYPE pRetValStatus, [MarshalAs(UnmanagedType.BStr)] out string pRetValTimeStamp);

		// Token: 0x060016E5 RID: 5861
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ReadAgentOffloadInfo([MarshalAs(UnmanagedType.BStr)] [In] string bstrJobID, out bool pbAgentOffload, [MarshalAs(UnmanagedType.BStr)] out string pszServerNetworkName, out bool pbIndependentAgent);

		// Token: 0x060016E6 RID: 5862
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void EnableAgentOffload([MarshalAs(UnmanagedType.BStr)] [In] string bstrJobID, [MarshalAs(UnmanagedType.BStr)] [In] [Optional] string szServerNetworkName);

		// Token: 0x060016E7 RID: 5863
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DisableAgentOffload([MarshalAs(UnmanagedType.BStr)] [In] string bstrJobID);

		// Token: 0x060016E8 RID: 5864
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void GetAgentsStatus2([In] bool fExcludeAnonymous, out SQLDMO_TASKSTATUS_TYPE pRetValStatus, [MarshalAs(UnmanagedType.BStr)] out string pRetValTimeStamp);

		// Token: 0x060016E9 RID: 5865
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumSnapshotAgentSessions2([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [In] SQLDMO_SESSION_TYPE SessionType, [In] int SessionDuration, [In] int lEstimatedNumRecords);

		// Token: 0x060016EA RID: 5866
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumLogReaderAgentSessions2([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [In] SQLDMO_SESSION_TYPE SessionType, [In] int SessionDuration, [In] int lEstimatedNumRecords);

		// Token: 0x060016EB RID: 5867
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumDistributionAgentSessions2([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [In] SQLDMO_SESSION_TYPE SessionType, [In] int SessionDuration, [In] int lEstimatedNumRecords);

		// Token: 0x060016EC RID: 5868
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumMergeAgentSessions2([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [In] SQLDMO_SESSION_TYPE SessionType, [In] int SessionDuration, [In] int lEstimatedNumRecords);

		// Token: 0x060016ED RID: 5869
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumSnapshotAgentSessionDetails2([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [MarshalAs(UnmanagedType.BStr)] [In] string SessionID, [In] int lEstimatedNumRecords);

		// Token: 0x060016EE RID: 5870
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumLogReaderAgentSessionDetails2([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [MarshalAs(UnmanagedType.BStr)] [In] string SessionID, [In] int lEstimatedNumRecords);

		// Token: 0x060016EF RID: 5871
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumDistributionAgentSessionDetails2([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [MarshalAs(UnmanagedType.BStr)] [In] string SessionID, [In] int lEstimatedNumRecords);

		// Token: 0x060016F0 RID: 5872
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumMergeAgentSessionDetails2([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [MarshalAs(UnmanagedType.BStr)] [In] string SessionID, [In] int lEstimatedNumRecords);
	}
}
