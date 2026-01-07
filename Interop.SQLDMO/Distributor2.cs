using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000203 RID: 515
	[Guid("10030E16-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Distributor2 : Distributor
	{
		// Token: 0x1700169D RID: 5789
		// (get) Token: 0x06002D60 RID: 11616
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700169E RID: 5790
		// (get) Token: 0x06002D61 RID: 11617
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700169F RID: 5791
		// (get) Token: 0x06002D62 RID: 11618
		// (set) Token: 0x06002D63 RID: 11619
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170016A0 RID: 5792
		// (get) Token: 0x06002D64 RID: 11620
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170016A1 RID: 5793
		// (get) Token: 0x06002D65 RID: 11621
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170016A2 RID: 5794
		// (get) Token: 0x06002D66 RID: 11622
		[DispId(10)]
		bool DistributorInstalled { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170016A3 RID: 5795
		// (get) Token: 0x06002D67 RID: 11623
		[DispId(11)]
		bool DistributorAvailable { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170016A4 RID: 5796
		// (get) Token: 0x06002D68 RID: 11624
		[DispId(12)]
		bool DistributorLocal { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170016A5 RID: 5797
		// (get) Token: 0x06002D69 RID: 11625
		// (set) Token: 0x06002D6A RID: 11626
		[DispId(13)]
		string DistributionServer { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170016A6 RID: 5798
		// (get) Token: 0x06002D6B RID: 11627
		[DispId(14)]
		string DistributionDatabase { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170016A7 RID: 5799
		// (get) Token: 0x06002D6C RID: 11628
		// (set) Token: 0x06002D6D RID: 11629
		[DispId(15)]
		int AgentCheckupInterval { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170016A8 RID: 5800
		// (get) Token: 0x06002D6E RID: 11630
		[DispId(16)]
		bool IsDistributionPublisher { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170016A9 RID: 5801
		// (get) Token: 0x06002D6F RID: 11631
		[DispId(17)]
		bool HasRemoteDistributionPublisher { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170016AA RID: 5802
		// (get) Token: 0x06002D70 RID: 11632
		[DispId(50)]
		DistributionPublishers DistributionPublishers { [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170016AB RID: 5803
		// (get) Token: 0x06002D71 RID: 11633
		[DispId(51)]
		DistributionDatabases DistributionDatabases { [DispId(51)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002D72 RID: 11634
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Refresh();

		// Token: 0x06002D73 RID: 11635
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Install();

		// Token: 0x06002D74 RID: 11636
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Uninstall();

		// Token: 0x06002D75 RID: 11637
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x06002D76 RID: 11638
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumSnapshotAgentViews();

		// Token: 0x06002D77 RID: 11639
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumLogReaderAgentViews();

		// Token: 0x06002D78 RID: 11640
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumDistributionAgentViews();

		// Token: 0x06002D79 RID: 11641
		[DispId(111)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumMergeAgentViews();

		// Token: 0x06002D7A RID: 11642
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumMiscellaneousAgentViews();

		// Token: 0x06002D7B RID: 11643
		[DispId(113)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int CreateAgentProfile([MarshalAs(UnmanagedType.BStr)] [In] string bstrName, [MarshalAs(UnmanagedType.BStr)] [In] string bstrDescription, SQLDMO_REPLAGENT_TYPE ReplAgentType);

		// Token: 0x06002D7C RID: 11644
		[DispId(114)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DeleteAgentProfile([In] int lProfileID);

		// Token: 0x06002D7D RID: 11645
		[DispId(115)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ChangeAgentProfile([In] int lProfileID, [MarshalAs(UnmanagedType.BStr)] [In] string bstrDescription);

		// Token: 0x06002D7E RID: 11646
		[DispId(116)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumAgentProfiles([In] [Optional] SQLDMO_REPLAGENT_TYPE ReplAgentType);

		// Token: 0x06002D7F RID: 11647
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ChangeAgentParameter([In] int lProfileID, [MarshalAs(UnmanagedType.BStr)] [In] string bstrParameterName, [MarshalAs(UnmanagedType.BStr)] [In] string bstrParameterValue);

		// Token: 0x06002D80 RID: 11648
		[DispId(118)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumAgentParameters([In] int lProfileID);

		// Token: 0x06002D81 RID: 11649
		[DispId(119)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UpdateAgentProfile([MarshalAs(UnmanagedType.BStr)] [In] string DistributionDBName, [In] SQLDMO_REPLAGENT_TYPE AgentType, [In] int lAgentID, [In] int lProfileID);

		// Token: 0x06002D82 RID: 11650
		[DispId(120)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UpdateDefaultAgentProfile([In] int lProfileID);

		// Token: 0x06002D83 RID: 11651
		[DispId(121)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void GetAgentsStatus([In] SQLDMO_REPLAGENT_TYPE ReplAgentType, out SQLDMO_TASKSTATUS_TYPE pRetValStatus, [MarshalAs(UnmanagedType.BStr)] out string pRetValTimeStamp);

		// Token: 0x06002D84 RID: 11652
		[DispId(122)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CleanUpDistributionPublisherByName([MarshalAs(UnmanagedType.BStr)] [In] string bstrName);

		// Token: 0x06002D85 RID: 11653
		[DispId(123)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetUpDistributorPassword([MarshalAs(UnmanagedType.BStr)] [In] string bstrName);

		// Token: 0x06002D86 RID: 11654
		[DispId(124)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumThirdPartyPublications([MarshalAs(UnmanagedType.BStr)] [In] [Optional] string DistributionDBName);

		// Token: 0x06002D87 RID: 11655
		[DispId(125)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumQueueReaderAgentViews();

		// Token: 0x06002D88 RID: 11656
		[DispId(126)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumThirdPartyVendorNames();

		// Token: 0x06002D89 RID: 11657
		[DispId(127)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumThirdPartyPublications2([MarshalAs(UnmanagedType.BStr)] [In] [Optional] string bstrDistributionDBName, [MarshalAs(UnmanagedType.BStr)] [In] [Optional] string bstrVendorName);

		// Token: 0x06002D8A RID: 11658
		[DispId(128)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RemoveDefunctAnonymousSubscription([MarshalAs(UnmanagedType.BStr)] [In] string bstrDistributionDBName, [In] int lAgentID, [In] SQLDMO_REPLICATION_TYPE ReplType);

		// Token: 0x06002D8B RID: 11659
		[DispId(129)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumDistributionAgentViews2([In] [Optional] bool fExcludeAnonymous);

		// Token: 0x06002D8C RID: 11660
		[DispId(130)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumMergeAgentViews2([In] [Optional] bool fExcludeAnonymous);

		// Token: 0x06002D8D RID: 11661
		[DispId(131)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void GetAgentsStatus2([In] SQLDMO_REPLAGENT_TYPE ReplAgentType, [In] bool fExcludeAnonymous, out SQLDMO_TASKSTATUS_TYPE pRetValStatus, [MarshalAs(UnmanagedType.BStr)] out string pRetValTimeStamp);
	}
}
