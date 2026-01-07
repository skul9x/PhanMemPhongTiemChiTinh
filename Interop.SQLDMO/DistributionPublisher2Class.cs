using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000204 RID: 516
	[ClassInterface(0)]
	[Guid("100307C1-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(2)]
	[ComImport]
	public class DistributionPublisher2Class : _DistributionPublisher2, DistributionPublisher2, _DistributionPublisher
	{
		// Token: 0x06002D8E RID: 11662
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern DistributionPublisher2Class();

		// Token: 0x170016AC RID: 5804
		// (get) Token: 0x06002D8F RID: 11663
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170016AD RID: 5805
		// (get) Token: 0x06002D90 RID: 11664
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170016AE RID: 5806
		// (get) Token: 0x06002D91 RID: 11665
		// (set) Token: 0x06002D92 RID: 11666
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170016AF RID: 5807
		// (get) Token: 0x06002D93 RID: 11667
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170016B0 RID: 5808
		// (get) Token: 0x06002D94 RID: 11668
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170016B1 RID: 5809
		// (get) Token: 0x06002D95 RID: 11669
		// (set) Token: 0x06002D96 RID: 11670
		[DispId(10)]
		public virtual extern string Name { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170016B2 RID: 5810
		// (get) Token: 0x06002D97 RID: 11671
		// (set) Token: 0x06002D98 RID: 11672
		[DispId(11)]
		public virtual extern string DistributionDatabase { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170016B3 RID: 5811
		// (get) Token: 0x06002D99 RID: 11673
		[DispId(12)]
		public virtual extern ReplicationSecurity PublisherSecurity { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170016B4 RID: 5812
		// (get) Token: 0x06002D9A RID: 11674
		[DispId(14)]
		public virtual extern bool Enabled { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170016B5 RID: 5813
		// (get) Token: 0x06002D9B RID: 11675
		// (set) Token: 0x06002D9C RID: 11676
		[DispId(15)]
		public virtual extern string DistributionWorkingDirectory { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170016B6 RID: 5814
		// (get) Token: 0x06002D9D RID: 11677
		// (set) Token: 0x06002D9E RID: 11678
		[DispId(16)]
		public virtual extern bool TrustedDistributorConnection { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170016B7 RID: 5815
		// (get) Token: 0x06002D9F RID: 11679
		// (set) Token: 0x06002DA0 RID: 11680
		[DispId(17)]
		public virtual extern bool ThirdParty { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170016B8 RID: 5816
		// (get) Token: 0x06002DA1 RID: 11681
		[DispId(50)]
		public virtual extern DistributionPublications DistributionPublications { [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170016B9 RID: 5817
		// (get) Token: 0x06002DA2 RID: 11682
		[DispId(51)]
		public virtual extern RegisteredSubscribers RegisteredSubscribers { [DispId(51)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002DA3 RID: 11683
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x06002DA4 RID: 11684
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Refresh();

		// Token: 0x06002DA5 RID: 11685
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void BeginAlter();

		// Token: 0x06002DA6 RID: 11686
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DoAlter();

		// Token: 0x06002DA7 RID: 11687
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CancelAlter();

		// Token: 0x06002DA8 RID: 11688
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x06002DA9 RID: 11689
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumSnapshotAgentSessions([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [In] SQLDMO_SESSION_TYPE SessionType, [In] int SessionDuration);

		// Token: 0x06002DAA RID: 11690
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumLogReaderAgentSessions([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [In] SQLDMO_SESSION_TYPE SessionType, [In] int SessionDuration);

		// Token: 0x06002DAB RID: 11691
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumDistributionAgentSessions([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [In] SQLDMO_SESSION_TYPE SessionType, [In] int SessionDuration);

		// Token: 0x06002DAC RID: 11692
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumMergeAgentSessions([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [In] SQLDMO_SESSION_TYPE SessionType, [In] int SessionDuration);

		// Token: 0x06002DAD RID: 11693
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumSnapshotAgentSessionDetails([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [MarshalAs(UnmanagedType.BStr)] [In] string SessionID);

		// Token: 0x06002DAE RID: 11694
		[DispId(111)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumLogReaderAgentSessionDetails([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [MarshalAs(UnmanagedType.BStr)] [In] string SessionID);

		// Token: 0x06002DAF RID: 11695
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumDistributionAgentSessionDetails([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [MarshalAs(UnmanagedType.BStr)] [In] string SessionID);

		// Token: 0x06002DB0 RID: 11696
		[DispId(113)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumMergeAgentSessionDetails([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [MarshalAs(UnmanagedType.BStr)] [In] string SessionID);

		// Token: 0x06002DB1 RID: 11697
		[DispId(114)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumAgentErrorRecords([In] int ErrorID);

		// Token: 0x06002DB2 RID: 11698
		[DispId(115)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void GetAgentsStatus(out SQLDMO_TASKSTATUS_TYPE pRetValStatus, [MarshalAs(UnmanagedType.BStr)] out string pRetValTimeStamp);

		// Token: 0x06002DB3 RID: 11699
		[DispId(116)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ReadAgentOffloadInfo([MarshalAs(UnmanagedType.BStr)] [In] string bstrJobID, out bool pbAgentOffload, [MarshalAs(UnmanagedType.BStr)] out string pszServerNetworkName, out bool pbIndependentAgent);

		// Token: 0x06002DB4 RID: 11700
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void EnableAgentOffload([MarshalAs(UnmanagedType.BStr)] [In] string bstrJobID, [MarshalAs(UnmanagedType.BStr)] [In] [Optional] string szServerNetworkName);

		// Token: 0x06002DB5 RID: 11701
		[DispId(118)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DisableAgentOffload([MarshalAs(UnmanagedType.BStr)] [In] string bstrJobID);

		// Token: 0x06002DB6 RID: 11702
		[DispId(119)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void GetAgentsStatus2([In] bool fExcludeAnonymous, out SQLDMO_TASKSTATUS_TYPE pRetValStatus, [MarshalAs(UnmanagedType.BStr)] out string pRetValTimeStamp);

		// Token: 0x06002DB7 RID: 11703
		[DispId(120)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumSnapshotAgentSessions2([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [In] SQLDMO_SESSION_TYPE SessionType, [In] int SessionDuration, [In] int lEstimatedNumRecords);

		// Token: 0x06002DB8 RID: 11704
		[DispId(121)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumLogReaderAgentSessions2([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [In] SQLDMO_SESSION_TYPE SessionType, [In] int SessionDuration, [In] int lEstimatedNumRecords);

		// Token: 0x06002DB9 RID: 11705
		[DispId(122)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumDistributionAgentSessions2([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [In] SQLDMO_SESSION_TYPE SessionType, [In] int SessionDuration, [In] int lEstimatedNumRecords);

		// Token: 0x06002DBA RID: 11706
		[DispId(123)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumMergeAgentSessions2([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [In] SQLDMO_SESSION_TYPE SessionType, [In] int SessionDuration, [In] int lEstimatedNumRecords);

		// Token: 0x06002DBB RID: 11707
		[DispId(124)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumSnapshotAgentSessionDetails2([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [MarshalAs(UnmanagedType.BStr)] [In] string SessionID, [In] int lEstimatedNumRecords);

		// Token: 0x06002DBC RID: 11708
		[DispId(125)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumLogReaderAgentSessionDetails2([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [MarshalAs(UnmanagedType.BStr)] [In] string SessionID, [In] int lEstimatedNumRecords);

		// Token: 0x06002DBD RID: 11709
		[DispId(126)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumDistributionAgentSessionDetails2([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [MarshalAs(UnmanagedType.BStr)] [In] string SessionID, [In] int lEstimatedNumRecords);

		// Token: 0x06002DBE RID: 11710
		[DispId(127)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumMergeAgentSessionDetails2([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [MarshalAs(UnmanagedType.BStr)] [In] string SessionID, [In] int lEstimatedNumRecords);

		// Token: 0x170016BA RID: 5818
		// (get) Token: 0x06002DBF RID: 11711
		public virtual extern Application _DistributionPublisher_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170016BB RID: 5819
		// (get) Token: 0x06002DC0 RID: 11712
		public virtual extern _IVSQLDMOStdObject _DistributionPublisher_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170016BC RID: 5820
		// (get) Token: 0x06002DC1 RID: 11713
		// (set) Token: 0x06002DC2 RID: 11714
		public virtual extern int _DistributionPublisher_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170016BD RID: 5821
		// (get) Token: 0x06002DC3 RID: 11715
		public virtual extern SQLDMO_OBJECT_TYPE _DistributionPublisher_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170016BE RID: 5822
		// (get) Token: 0x06002DC4 RID: 11716
		public virtual extern Properties _DistributionPublisher_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170016BF RID: 5823
		// (get) Token: 0x06002DC5 RID: 11717
		// (set) Token: 0x06002DC6 RID: 11718
		public virtual extern string _DistributionPublisher_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170016C0 RID: 5824
		// (get) Token: 0x06002DC7 RID: 11719
		// (set) Token: 0x06002DC8 RID: 11720
		public virtual extern string _DistributionPublisher_DistributionDatabase { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170016C1 RID: 5825
		// (get) Token: 0x06002DC9 RID: 11721
		public virtual extern ReplicationSecurity _DistributionPublisher_PublisherSecurity { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170016C2 RID: 5826
		// (get) Token: 0x06002DCA RID: 11722
		public virtual extern bool _DistributionPublisher_Enabled { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170016C3 RID: 5827
		// (get) Token: 0x06002DCB RID: 11723
		// (set) Token: 0x06002DCC RID: 11724
		public virtual extern string _DistributionPublisher_DistributionWorkingDirectory { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170016C4 RID: 5828
		// (get) Token: 0x06002DCD RID: 11725
		// (set) Token: 0x06002DCE RID: 11726
		public virtual extern bool _DistributionPublisher_TrustedDistributorConnection { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170016C5 RID: 5829
		// (get) Token: 0x06002DCF RID: 11727
		// (set) Token: 0x06002DD0 RID: 11728
		public virtual extern bool _DistributionPublisher_ThirdParty { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170016C6 RID: 5830
		// (get) Token: 0x06002DD1 RID: 11729
		public virtual extern DistributionPublications _DistributionPublisher_DistributionPublications { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170016C7 RID: 5831
		// (get) Token: 0x06002DD2 RID: 11730
		public virtual extern RegisteredSubscribers _DistributionPublisher_RegisteredSubscribers { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002DD3 RID: 11731
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _DistributionPublisher_Remove();

		// Token: 0x06002DD4 RID: 11732
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _DistributionPublisher_Refresh();

		// Token: 0x06002DD5 RID: 11733
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _DistributionPublisher_BeginAlter();

		// Token: 0x06002DD6 RID: 11734
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _DistributionPublisher_DoAlter();

		// Token: 0x06002DD7 RID: 11735
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _DistributionPublisher_CancelAlter();

		// Token: 0x06002DD8 RID: 11736
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _DistributionPublisher_Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x06002DD9 RID: 11737
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _DistributionPublisher_EnumSnapshotAgentSessions([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [In] SQLDMO_SESSION_TYPE SessionType, [In] int SessionDuration);

		// Token: 0x06002DDA RID: 11738
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _DistributionPublisher_EnumLogReaderAgentSessions([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [In] SQLDMO_SESSION_TYPE SessionType, [In] int SessionDuration);

		// Token: 0x06002DDB RID: 11739
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _DistributionPublisher_EnumDistributionAgentSessions([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [In] SQLDMO_SESSION_TYPE SessionType, [In] int SessionDuration);

		// Token: 0x06002DDC RID: 11740
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _DistributionPublisher_EnumMergeAgentSessions([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [In] SQLDMO_SESSION_TYPE SessionType, [In] int SessionDuration);

		// Token: 0x06002DDD RID: 11741
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _DistributionPublisher_EnumSnapshotAgentSessionDetails([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [MarshalAs(UnmanagedType.BStr)] [In] string SessionID);

		// Token: 0x06002DDE RID: 11742
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _DistributionPublisher_EnumLogReaderAgentSessionDetails([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [MarshalAs(UnmanagedType.BStr)] [In] string SessionID);

		// Token: 0x06002DDF RID: 11743
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _DistributionPublisher_EnumDistributionAgentSessionDetails([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [MarshalAs(UnmanagedType.BStr)] [In] string SessionID);

		// Token: 0x06002DE0 RID: 11744
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _DistributionPublisher_EnumMergeAgentSessionDetails([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [MarshalAs(UnmanagedType.BStr)] [In] string SessionID);

		// Token: 0x06002DE1 RID: 11745
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _DistributionPublisher_EnumAgentErrorRecords([In] int ErrorID);

		// Token: 0x06002DE2 RID: 11746
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _DistributionPublisher_GetAgentsStatus(out SQLDMO_TASKSTATUS_TYPE pRetValStatus, [MarshalAs(UnmanagedType.BStr)] out string pRetValTimeStamp);
	}
}
