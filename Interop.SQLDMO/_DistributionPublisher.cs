using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x0200015B RID: 347
	[TypeLibType(4288)]
	[Guid("10030706-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface _DistributionPublisher : _IVSQLDMOStdObject
	{
		// Token: 0x17000B65 RID: 2917
		// (get) Token: 0x060016F1 RID: 5873
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B66 RID: 2918
		// (get) Token: 0x060016F2 RID: 5874
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B67 RID: 2919
		// (get) Token: 0x060016F3 RID: 5875
		// (set) Token: 0x060016F4 RID: 5876
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B68 RID: 2920
		// (get) Token: 0x060016F5 RID: 5877
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B69 RID: 2921
		// (get) Token: 0x060016F6 RID: 5878
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B6A RID: 2922
		// (get) Token: 0x060016F7 RID: 5879
		// (set) Token: 0x060016F8 RID: 5880
		[DispId(10)]
		string Name { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B6B RID: 2923
		// (get) Token: 0x060016F9 RID: 5881
		// (set) Token: 0x060016FA RID: 5882
		[DispId(11)]
		string DistributionDatabase { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B6C RID: 2924
		// (get) Token: 0x060016FB RID: 5883
		[DispId(12)]
		ReplicationSecurity PublisherSecurity { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B6D RID: 2925
		// (get) Token: 0x060016FC RID: 5884
		[DispId(14)]
		bool Enabled { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B6E RID: 2926
		// (get) Token: 0x060016FD RID: 5885
		// (set) Token: 0x060016FE RID: 5886
		[DispId(15)]
		string DistributionWorkingDirectory { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B6F RID: 2927
		// (get) Token: 0x060016FF RID: 5887
		// (set) Token: 0x06001700 RID: 5888
		[DispId(16)]
		bool TrustedDistributorConnection { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B70 RID: 2928
		// (get) Token: 0x06001701 RID: 5889
		// (set) Token: 0x06001702 RID: 5890
		[DispId(17)]
		bool ThirdParty { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B71 RID: 2929
		// (get) Token: 0x06001703 RID: 5891
		[DispId(50)]
		DistributionPublications DistributionPublications { [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B72 RID: 2930
		// (get) Token: 0x06001704 RID: 5892
		[DispId(51)]
		RegisteredSubscribers RegisteredSubscribers { [DispId(51)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001705 RID: 5893
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();

		// Token: 0x06001706 RID: 5894
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Refresh();

		// Token: 0x06001707 RID: 5895
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeginAlter();

		// Token: 0x06001708 RID: 5896
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DoAlter();

		// Token: 0x06001709 RID: 5897
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CancelAlter();

		// Token: 0x0600170A RID: 5898
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x0600170B RID: 5899
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumSnapshotAgentSessions([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [In] SQLDMO_SESSION_TYPE SessionType, [In] int SessionDuration);

		// Token: 0x0600170C RID: 5900
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumLogReaderAgentSessions([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [In] SQLDMO_SESSION_TYPE SessionType, [In] int SessionDuration);

		// Token: 0x0600170D RID: 5901
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumDistributionAgentSessions([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [In] SQLDMO_SESSION_TYPE SessionType, [In] int SessionDuration);

		// Token: 0x0600170E RID: 5902
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumMergeAgentSessions([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [In] SQLDMO_SESSION_TYPE SessionType, [In] int SessionDuration);

		// Token: 0x0600170F RID: 5903
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumSnapshotAgentSessionDetails([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [MarshalAs(UnmanagedType.BStr)] [In] string SessionID);

		// Token: 0x06001710 RID: 5904
		[DispId(111)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumLogReaderAgentSessionDetails([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [MarshalAs(UnmanagedType.BStr)] [In] string SessionID);

		// Token: 0x06001711 RID: 5905
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumDistributionAgentSessionDetails([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [MarshalAs(UnmanagedType.BStr)] [In] string SessionID);

		// Token: 0x06001712 RID: 5906
		[DispId(113)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumMergeAgentSessionDetails([MarshalAs(UnmanagedType.BStr)] [In] string AgentName, [MarshalAs(UnmanagedType.BStr)] [In] string SessionID);

		// Token: 0x06001713 RID: 5907
		[DispId(114)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumAgentErrorRecords([In] int ErrorID);

		// Token: 0x06001714 RID: 5908
		[DispId(115)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void GetAgentsStatus(out SQLDMO_TASKSTATUS_TYPE pRetValStatus, [MarshalAs(UnmanagedType.BStr)] out string pRetValTimeStamp);
	}
}
