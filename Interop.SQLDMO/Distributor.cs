using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000157 RID: 343
	[TypeLibType(4288)]
	[Guid("10030E06-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface Distributor : _IVSQLDMOStdObject
	{
		// Token: 0x17000B35 RID: 2869
		// (get) Token: 0x06001669 RID: 5737
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B36 RID: 2870
		// (get) Token: 0x0600166A RID: 5738
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B37 RID: 2871
		// (get) Token: 0x0600166B RID: 5739
		// (set) Token: 0x0600166C RID: 5740
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B38 RID: 2872
		// (get) Token: 0x0600166D RID: 5741
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B39 RID: 2873
		// (get) Token: 0x0600166E RID: 5742
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B3A RID: 2874
		// (get) Token: 0x0600166F RID: 5743
		[DispId(10)]
		bool DistributorInstalled { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B3B RID: 2875
		// (get) Token: 0x06001670 RID: 5744
		[DispId(11)]
		bool DistributorAvailable { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B3C RID: 2876
		// (get) Token: 0x06001671 RID: 5745
		[DispId(12)]
		bool DistributorLocal { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B3D RID: 2877
		// (get) Token: 0x06001672 RID: 5746
		// (set) Token: 0x06001673 RID: 5747
		[DispId(13)]
		string DistributionServer { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B3E RID: 2878
		// (get) Token: 0x06001674 RID: 5748
		[DispId(14)]
		string DistributionDatabase { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000B3F RID: 2879
		// (get) Token: 0x06001675 RID: 5749
		// (set) Token: 0x06001676 RID: 5750
		[DispId(15)]
		int AgentCheckupInterval { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B40 RID: 2880
		// (get) Token: 0x06001677 RID: 5751
		[DispId(16)]
		bool IsDistributionPublisher { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B41 RID: 2881
		// (get) Token: 0x06001678 RID: 5752
		[DispId(17)]
		bool HasRemoteDistributionPublisher { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B42 RID: 2882
		// (get) Token: 0x06001679 RID: 5753
		[DispId(50)]
		DistributionPublishers DistributionPublishers { [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B43 RID: 2883
		// (get) Token: 0x0600167A RID: 5754
		[DispId(51)]
		DistributionDatabases DistributionDatabases { [DispId(51)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600167B RID: 5755
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Refresh();

		// Token: 0x0600167C RID: 5756
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Install();

		// Token: 0x0600167D RID: 5757
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Uninstall();

		// Token: 0x0600167E RID: 5758
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x0600167F RID: 5759
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumSnapshotAgentViews();

		// Token: 0x06001680 RID: 5760
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumLogReaderAgentViews();

		// Token: 0x06001681 RID: 5761
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumDistributionAgentViews();

		// Token: 0x06001682 RID: 5762
		[DispId(111)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumMergeAgentViews();

		// Token: 0x06001683 RID: 5763
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumMiscellaneousAgentViews();

		// Token: 0x06001684 RID: 5764
		[DispId(113)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int CreateAgentProfile([MarshalAs(UnmanagedType.BStr)] [In] string bstrName, [MarshalAs(UnmanagedType.BStr)] [In] string bstrDescription, SQLDMO_REPLAGENT_TYPE ReplAgentType);

		// Token: 0x06001685 RID: 5765
		[DispId(114)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DeleteAgentProfile([In] int lProfileID);

		// Token: 0x06001686 RID: 5766
		[DispId(115)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ChangeAgentProfile([In] int lProfileID, [MarshalAs(UnmanagedType.BStr)] [In] string bstrDescription);

		// Token: 0x06001687 RID: 5767
		[DispId(116)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumAgentProfiles([In] [Optional] SQLDMO_REPLAGENT_TYPE ReplAgentType);

		// Token: 0x06001688 RID: 5768
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ChangeAgentParameter([In] int lProfileID, [MarshalAs(UnmanagedType.BStr)] [In] string bstrParameterName, [MarshalAs(UnmanagedType.BStr)] [In] string bstrParameterValue);

		// Token: 0x06001689 RID: 5769
		[DispId(118)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumAgentParameters([In] int lProfileID);

		// Token: 0x0600168A RID: 5770
		[DispId(119)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UpdateAgentProfile([MarshalAs(UnmanagedType.BStr)] [In] string DistributionDBName, [In] SQLDMO_REPLAGENT_TYPE AgentType, [In] int lAgentID, [In] int lProfileID);

		// Token: 0x0600168B RID: 5771
		[DispId(120)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UpdateDefaultAgentProfile([In] int lProfileID);

		// Token: 0x0600168C RID: 5772
		[DispId(121)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void GetAgentsStatus([In] SQLDMO_REPLAGENT_TYPE ReplAgentType, out SQLDMO_TASKSTATUS_TYPE pRetValStatus, [MarshalAs(UnmanagedType.BStr)] out string pRetValTimeStamp);

		// Token: 0x0600168D RID: 5773
		[DispId(122)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CleanUpDistributionPublisherByName([MarshalAs(UnmanagedType.BStr)] [In] string bstrName);

		// Token: 0x0600168E RID: 5774
		[DispId(123)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetUpDistributorPassword([MarshalAs(UnmanagedType.BStr)] [In] string bstrName);

		// Token: 0x0600168F RID: 5775
		[DispId(124)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumThirdPartyPublications([MarshalAs(UnmanagedType.BStr)] [In] [Optional] string DistributionDBName);
	}
}
