using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x0200016B RID: 363
	[Guid("10030716-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(4288)]
	[ComImport]
	public interface _DistributionPublisher2 : _DistributionPublisher
	{
		// Token: 0x17000C26 RID: 3110
		// (get) Token: 0x06001877 RID: 6263
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C27 RID: 3111
		// (get) Token: 0x06001878 RID: 6264
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C28 RID: 3112
		// (get) Token: 0x06001879 RID: 6265
		// (set) Token: 0x0600187A RID: 6266
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C29 RID: 3113
		// (get) Token: 0x0600187B RID: 6267
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C2A RID: 3114
		// (get) Token: 0x0600187C RID: 6268
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C2B RID: 3115
		// (get) Token: 0x0600187D RID: 6269
		// (set) Token: 0x0600187E RID: 6270
		[DispId(10)]
		string Name { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C2C RID: 3116
		// (get) Token: 0x0600187F RID: 6271
		// (set) Token: 0x06001880 RID: 6272
		[DispId(11)]
		string DistributionDatabase { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C2D RID: 3117
		// (get) Token: 0x06001881 RID: 6273
		[DispId(12)]
		ReplicationSecurity PublisherSecurity { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C2E RID: 3118
		// (get) Token: 0x06001882 RID: 6274
		[DispId(14)]
		bool Enabled { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C2F RID: 3119
		// (get) Token: 0x06001883 RID: 6275
		// (set) Token: 0x06001884 RID: 6276
		[DispId(15)]
		string DistributionWorkingDirectory { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C30 RID: 3120
		// (get) Token: 0x06001885 RID: 6277
		// (set) Token: 0x06001886 RID: 6278
		[DispId(16)]
		bool TrustedDistributorConnection { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C31 RID: 3121
		// (get) Token: 0x06001887 RID: 6279
		// (set) Token: 0x06001888 RID: 6280
		[DispId(17)]
		bool ThirdParty { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C32 RID: 3122
		// (get) Token: 0x06001889 RID: 6281
		[DispId(50)]
		DistributionPublications DistributionPublications { [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C33 RID: 3123
		// (get) Token: 0x0600188A RID: 6282
		[DispId(51)]
		RegisteredSubscribers RegisteredSubscribers { [DispId(51)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600188B RID: 6283
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();

		// Token: 0x0600188C RID: 6284
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Refresh();

		// Token: 0x0600188D RID: 6285
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeginAlter();

		// Token: 0x0600188E RID: 6286
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DoAlter();

		// Token: 0x0600188F RID: 6287
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CancelAlter();

		// Token: 0x06001890 RID: 6288
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x06001891 RID: 6289
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumSnapshotAgentSessions([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [In] SQLDMO_SESSION_TYPE SessionType, [In] int SessionDuration);

		// Token: 0x06001892 RID: 6290
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumLogReaderAgentSessions([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [In] SQLDMO_SESSION_TYPE SessionType, [In] int SessionDuration);

		// Token: 0x06001893 RID: 6291
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumDistributionAgentSessions([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [In] SQLDMO_SESSION_TYPE SessionType, [In] int SessionDuration);

		// Token: 0x06001894 RID: 6292
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumMergeAgentSessions([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [In] SQLDMO_SESSION_TYPE SessionType, [In] int SessionDuration);

		// Token: 0x06001895 RID: 6293
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumSnapshotAgentSessionDetails([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [MarshalAs(UnmanagedType.BStr)] [In] string SessionID);

		// Token: 0x06001896 RID: 6294
		[DispId(111)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumLogReaderAgentSessionDetails([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [MarshalAs(UnmanagedType.BStr)] [In] string SessionID);

		// Token: 0x06001897 RID: 6295
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumDistributionAgentSessionDetails([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [MarshalAs(UnmanagedType.BStr)] [In] string SessionID);

		// Token: 0x06001898 RID: 6296
		[DispId(113)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumMergeAgentSessionDetails([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [MarshalAs(UnmanagedType.BStr)] [In] string SessionID);

		// Token: 0x06001899 RID: 6297
		[DispId(114)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumAgentErrorRecords([In] int ErrorID);

		// Token: 0x0600189A RID: 6298
		[DispId(115)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void GetAgentsStatus(out SQLDMO_TASKSTATUS_TYPE pRetValStatus, [MarshalAs(UnmanagedType.BStr)] out string pRetValTimeStamp);

		// Token: 0x0600189B RID: 6299
		[DispId(116)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReadAgentOffloadInfo([MarshalAs(UnmanagedType.BStr)] [In] string bstrJobID, out bool pbAgentOffload, [MarshalAs(UnmanagedType.BStr)] out string pszServerNetworkName, out bool pbIndependentAgent);

		// Token: 0x0600189C RID: 6300
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EnableAgentOffload([MarshalAs(UnmanagedType.BStr)] [In] string bstrJobID, [MarshalAs(UnmanagedType.BStr)] [In] [Optional] string szServerNetworkName);

		// Token: 0x0600189D RID: 6301
		[DispId(118)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DisableAgentOffload([MarshalAs(UnmanagedType.BStr)] [In] string bstrJobID);

		// Token: 0x0600189E RID: 6302
		[DispId(119)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void GetAgentsStatus2([In] bool fExcludeAnonymous, out SQLDMO_TASKSTATUS_TYPE pRetValStatus, [MarshalAs(UnmanagedType.BStr)] out string pRetValTimeStamp);

		// Token: 0x0600189F RID: 6303
		[DispId(120)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumSnapshotAgentSessions2([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [In] SQLDMO_SESSION_TYPE SessionType, [In] int SessionDuration, [In] int lEstimatedNumRecords);

		// Token: 0x060018A0 RID: 6304
		[DispId(121)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumLogReaderAgentSessions2([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [In] SQLDMO_SESSION_TYPE SessionType, [In] int SessionDuration, [In] int lEstimatedNumRecords);

		// Token: 0x060018A1 RID: 6305
		[DispId(122)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumDistributionAgentSessions2([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [In] SQLDMO_SESSION_TYPE SessionType, [In] int SessionDuration, [In] int lEstimatedNumRecords);

		// Token: 0x060018A2 RID: 6306
		[DispId(123)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumMergeAgentSessions2([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [In] SQLDMO_SESSION_TYPE SessionType, [In] int SessionDuration, [In] int lEstimatedNumRecords);

		// Token: 0x060018A3 RID: 6307
		[DispId(124)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumSnapshotAgentSessionDetails2([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [MarshalAs(UnmanagedType.BStr)] [In] string SessionID, [In] int lEstimatedNumRecords);

		// Token: 0x060018A4 RID: 6308
		[DispId(125)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumLogReaderAgentSessionDetails2([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [MarshalAs(UnmanagedType.BStr)] [In] string SessionID, [In] int lEstimatedNumRecords);

		// Token: 0x060018A5 RID: 6309
		[DispId(126)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumDistributionAgentSessionDetails2([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [MarshalAs(UnmanagedType.BStr)] [In] string SessionID, [In] int lEstimatedNumRecords);

		// Token: 0x060018A6 RID: 6310
		[DispId(127)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumMergeAgentSessionDetails2([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [MarshalAs(UnmanagedType.BStr)] [In] string SessionID, [In] int lEstimatedNumRecords);
	}
}
