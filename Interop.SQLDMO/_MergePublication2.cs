using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000198 RID: 408
	[TypeLibType(4288)]
	[Guid("10030416-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface _MergePublication2 : _MergePublication
	{
		// Token: 0x17000F32 RID: 3890
		// (get) Token: 0x06001EA2 RID: 7842
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F33 RID: 3891
		// (get) Token: 0x06001EA3 RID: 7843
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F34 RID: 3892
		// (get) Token: 0x06001EA4 RID: 7844
		// (set) Token: 0x06001EA5 RID: 7845
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F35 RID: 3893
		// (get) Token: 0x06001EA6 RID: 7846
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F36 RID: 3894
		// (get) Token: 0x06001EA7 RID: 7847
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F37 RID: 3895
		// (get) Token: 0x06001EA8 RID: 7848
		// (set) Token: 0x06001EA9 RID: 7849
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000F38 RID: 3896
		// (get) Token: 0x06001EAA RID: 7850
		[DispId(10)]
		int ID { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F39 RID: 3897
		// (get) Token: 0x06001EAB RID: 7851
		// (set) Token: 0x06001EAC RID: 7852
		[DispId(11)]
		string Description { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000F3A RID: 3898
		// (get) Token: 0x06001EAD RID: 7853
		// (set) Token: 0x06001EAE RID: 7854
		[DispId(12)]
		bool Enabled { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F3B RID: 3899
		// (get) Token: 0x06001EAF RID: 7855
		// (set) Token: 0x06001EB0 RID: 7856
		[DispId(13)]
		int RetentionPeriod { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F3C RID: 3900
		// (get) Token: 0x06001EB1 RID: 7857
		// (set) Token: 0x06001EB2 RID: 7858
		[DispId(14)]
		SQLDMO_INITIALSYNC_TYPE SnapshotMethod { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F3D RID: 3901
		// (get) Token: 0x06001EB3 RID: 7859
		// (set) Token: 0x06001EB4 RID: 7860
		[DispId(15)]
		bool SnapshotAvailable { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F3E RID: 3902
		// (get) Token: 0x06001EB5 RID: 7861
		[DispId(16)]
		Schedule SnapshotSchedule { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F3F RID: 3903
		// (get) Token: 0x06001EB6 RID: 7862
		[DispId(17)]
		string SnapshotJobID { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000F40 RID: 3904
		// (get) Token: 0x06001EB7 RID: 7863
		// (set) Token: 0x06001EB8 RID: 7864
		[DispId(18)]
		SQLDMO_PUBATTRIB_TYPE PublicationAttributes { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F41 RID: 3905
		// (get) Token: 0x06001EB9 RID: 7865
		[DispId(20)]
		bool HasSubscription { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F42 RID: 3906
		// (get) Token: 0x06001EBA RID: 7866
		// (set) Token: 0x06001EBB RID: 7867
		[DispId(30)]
		bool CentralizedConflicts { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F43 RID: 3907
		// (get) Token: 0x06001EBC RID: 7868
		[DispId(31)]
		float Priority { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F44 RID: 3908
		// (get) Token: 0x06001EBD RID: 7869
		// (set) Token: 0x06001EBE RID: 7870
		[DispId(32)]
		bool DynamicFilters { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F45 RID: 3909
		// (get) Token: 0x06001EBF RID: 7871
		[DispId(50)]
		MergeArticles MergeArticles { [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F46 RID: 3910
		// (get) Token: 0x06001EC0 RID: 7872
		[DispId(51)]
		MergeSubscriptions MergeSubscriptions { [DispId(51)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001EC1 RID: 7873
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();

		// Token: 0x06001EC2 RID: 7874
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeginAlter();

		// Token: 0x06001EC3 RID: 7875
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DoAlter();

		// Token: 0x06001EC4 RID: 7876
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CancelAlter();

		// Token: 0x06001EC5 RID: 7877
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x06001EC6 RID: 7878
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumSubscriptions();

		// Token: 0x06001EC7 RID: 7879
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RefreshChildren();

		// Token: 0x06001EC8 RID: 7880
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumPublicationReferences();

		// Token: 0x06001EC9 RID: 7881
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReInitializeAllSubscriptions();

		// Token: 0x06001ECA RID: 7882
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumPublicationAccesses([In] [Optional] bool bReturnGranted);

		// Token: 0x06001ECB RID: 7883
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void GrantPublicationAccess([MarshalAs(UnmanagedType.BStr)] [In] string szLoginName);

		// Token: 0x06001ECC RID: 7884
		[DispId(111)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RevokePublicationAccess([MarshalAs(UnmanagedType.BStr)] [In] string szLoginName);

		// Token: 0x06001ECD RID: 7885
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void GenerateFilters();

		// Token: 0x06001ECE RID: 7886
		[DispId(113)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumGeneratedSubsetFilters([MarshalAs(UnmanagedType.BStr)] [In] string ArticleName, [MarshalAs(UnmanagedType.BStr)] [In] string SubsetFilterClause);

		// Token: 0x06001ECF RID: 7887
		[DispId(114)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumAllSubsetFilters();

		// Token: 0x17000F47 RID: 3911
		// (get) Token: 0x06001ED0 RID: 7888
		// (set) Token: 0x06001ED1 RID: 7889
		[DispId(33)]
		string AltSnapshotFolder { [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000F48 RID: 3912
		// (get) Token: 0x06001ED2 RID: 7890
		// (set) Token: 0x06001ED3 RID: 7891
		[DispId(34)]
		string PreSnapshotScript { [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000F49 RID: 3913
		// (get) Token: 0x06001ED4 RID: 7892
		// (set) Token: 0x06001ED5 RID: 7893
		[DispId(35)]
		string PostSnapshotScript { [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000F4A RID: 3914
		// (get) Token: 0x06001ED6 RID: 7894
		// (set) Token: 0x06001ED7 RID: 7895
		[DispId(36)]
		string FTPAddress { [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000F4B RID: 3915
		// (get) Token: 0x06001ED8 RID: 7896
		// (set) Token: 0x06001ED9 RID: 7897
		[DispId(37)]
		int FTPPort { [DispId(37)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(37)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F4C RID: 3916
		// (get) Token: 0x06001EDA RID: 7898
		// (set) Token: 0x06001EDB RID: 7899
		[DispId(38)]
		string FTPSubdirectory { [DispId(38)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(38)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000F4D RID: 3917
		// (get) Token: 0x06001EDC RID: 7900
		// (set) Token: 0x06001EDD RID: 7901
		[DispId(39)]
		string FTPLogin { [DispId(39)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(39)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000F4E RID: 3918
		// (set) Token: 0x06001EDE RID: 7902
		[DispId(40)]
		string FTPPassword { [DispId(40)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000F4F RID: 3919
		// (get) Token: 0x06001EDF RID: 7903
		// (set) Token: 0x06001EE0 RID: 7904
		[DispId(41)]
		int ConflictRetention { [DispId(41)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(41)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F50 RID: 3920
		// (get) Token: 0x06001EE1 RID: 7905
		// (set) Token: 0x06001EE2 RID: 7906
		[DispId(42)]
		bool KeepPartitionChanges { [DispId(42)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(42)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F51 RID: 3921
		// (get) Token: 0x06001EE3 RID: 7907
		// (set) Token: 0x06001EE4 RID: 7908
		[DispId(43)]
		bool AllowSyncToAlternate { [DispId(43)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(43)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F52 RID: 3922
		// (get) Token: 0x06001EE5 RID: 7909
		[DispId(44)]
		SQLDMO_REPLCOMPLEVEL_TYPE CompatibilityLevel { [DispId(44)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F53 RID: 3923
		// (get) Token: 0x06001EE6 RID: 7910
		// (set) Token: 0x06001EE7 RID: 7911
		[DispId(45)]
		string ValidateSubscriberInfo { [DispId(45)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(45)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000F54 RID: 3924
		// (get) Token: 0x06001EE8 RID: 7912
		// (set) Token: 0x06001EE9 RID: 7913
		[DispId(46)]
		bool InActiveDirectory { [DispId(46)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(46)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F55 RID: 3925
		// (get) Token: 0x06001EEA RID: 7914
		// (set) Token: 0x06001EEB RID: 7915
		[DispId(47)]
		int MaxConcurrentMerge { [DispId(47)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(47)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F56 RID: 3926
		// (get) Token: 0x06001EEC RID: 7916
		// (set) Token: 0x06001EED RID: 7917
		[DispId(48)]
		int MaxConcurrentDynamicSnapshots { [DispId(48)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(48)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F57 RID: 3927
		// (get) Token: 0x06001EEE RID: 7918
		[DispId(52)]
		MergeDynamicSnapshotJobs MergeDynamicSnapshotJobs { [DispId(52)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001EEF RID: 7919
		[DispId(115)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string BrowseSnapshotFolder();

		// Token: 0x06001EF0 RID: 7920
		[DispId(116)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddAlternatePublisher([MarshalAs(UnmanagedType.BStr)] [In] string szAlternatePublisher, [MarshalAs(UnmanagedType.BStr)] [In] string szAlternatePublicationDB, [MarshalAs(UnmanagedType.BStr)] [In] string szAlternatePublication, [MarshalAs(UnmanagedType.BStr)] [In] [Optional] string szAlternateDistributor, [MarshalAs(UnmanagedType.BStr)] [In] [Optional] string szFriendlyName);

		// Token: 0x06001EF1 RID: 7921
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RemoveAlternatePublisher([MarshalAs(UnmanagedType.BStr)] [In] string szAlternatePublisher, [MarshalAs(UnmanagedType.BStr)] [In] string szAlternatePublicationDB, [MarshalAs(UnmanagedType.BStr)] [In] string szAlternatePublication);

		// Token: 0x06001EF2 RID: 7922
		[DispId(118)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumAlternatePublishers();

		// Token: 0x06001EF3 RID: 7923
		[DispId(119)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReInitializeAllSubscriptions2([In] [Optional] bool bUploadFirst);

		// Token: 0x06001EF4 RID: 7924
		[DispId(120)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ValidatePublication([In] [Optional] SQLDMO_VALIDATIONOPTION_TYPE ValidationOption);

		// Token: 0x06001EF5 RID: 7925
		[DispId(121)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ValidateSubscription([MarshalAs(UnmanagedType.BStr)] [In] string szSubscriberName, [MarshalAs(UnmanagedType.BStr)] [In] string szSubscriberDB, [In] [Optional] SQLDMO_VALIDATIONOPTION_TYPE ValidationOption);

		// Token: 0x06001EF6 RID: 7926
		[DispId(122)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReSynchronizeSubscription([MarshalAs(UnmanagedType.BStr)] [In] string szSubscriberName, [MarshalAs(UnmanagedType.BStr)] [In] string szSubscriberDB, [In] SQLDMO_RESYNC_TYPE ResyncType, [MarshalAs(UnmanagedType.BStr)] [In] [Optional] string szDateTime);

		// Token: 0x06001EF7 RID: 7927
		[DispId(123)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReadLastValidationDateTimes([MarshalAs(UnmanagedType.BStr)] [In] string szSubscriberName, [MarshalAs(UnmanagedType.BStr)] [In] string szSubscriberDB, [MarshalAs(UnmanagedType.BStr)] out string pszSuccessfulDateTime, [MarshalAs(UnmanagedType.BStr)] [Optional] out string pszAttemptedDateTime);

		// Token: 0x06001EF8 RID: 7928
		[DispId(124)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReplicateUserDefinedScript([MarshalAs(UnmanagedType.BStr)] [In] string szScriptFilePath);

		// Token: 0x06001EF9 RID: 7929
		[DispId(125)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CopySnapshot([MarshalAs(UnmanagedType.BStr)] [In] string szDestinationFolder);
	}
}
