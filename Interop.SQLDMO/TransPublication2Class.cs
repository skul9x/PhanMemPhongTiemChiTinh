using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000209 RID: 521
	[TypeLibType(2)]
	[Guid("100301C1-E260-11CF-AE68-00AA004A34D5")]
	[ClassInterface(0)]
	[ComImport]
	public class TransPublication2Class : _TransPublication2, TransPublication2, _TransPublication
	{
		// Token: 0x06002E52 RID: 11858
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern TransPublication2Class();

		// Token: 0x17001703 RID: 5891
		// (get) Token: 0x06002E53 RID: 11859
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001704 RID: 5892
		// (get) Token: 0x06002E54 RID: 11860
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001705 RID: 5893
		// (get) Token: 0x06002E55 RID: 11861
		// (set) Token: 0x06002E56 RID: 11862
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001706 RID: 5894
		// (get) Token: 0x06002E57 RID: 11863
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001707 RID: 5895
		// (get) Token: 0x06002E58 RID: 11864
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001708 RID: 5896
		// (get) Token: 0x06002E59 RID: 11865
		// (set) Token: 0x06002E5A RID: 11866
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001709 RID: 5897
		// (get) Token: 0x06002E5B RID: 11867
		[DispId(10)]
		public virtual extern int ID { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700170A RID: 5898
		// (get) Token: 0x06002E5C RID: 11868
		// (set) Token: 0x06002E5D RID: 11869
		[DispId(11)]
		public virtual extern string Description { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700170B RID: 5899
		// (get) Token: 0x06002E5E RID: 11870
		// (set) Token: 0x06002E5F RID: 11871
		[DispId(12)]
		public virtual extern bool Enabled { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700170C RID: 5900
		// (get) Token: 0x06002E60 RID: 11872
		// (set) Token: 0x06002E61 RID: 11873
		[DispId(13)]
		public virtual extern int RetentionPeriod { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700170D RID: 5901
		// (get) Token: 0x06002E62 RID: 11874
		// (set) Token: 0x06002E63 RID: 11875
		[DispId(14)]
		public virtual extern SQLDMO_INITIALSYNC_TYPE SnapshotMethod { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700170E RID: 5902
		// (get) Token: 0x06002E64 RID: 11876
		// (set) Token: 0x06002E65 RID: 11877
		[DispId(15)]
		public virtual extern bool SnapshotAvailable { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700170F RID: 5903
		// (get) Token: 0x06002E66 RID: 11878
		[DispId(16)]
		public virtual extern Schedule SnapshotSchedule { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001710 RID: 5904
		// (get) Token: 0x06002E67 RID: 11879
		[DispId(17)]
		public virtual extern string SnapshotJobID { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001711 RID: 5905
		// (get) Token: 0x06002E68 RID: 11880
		// (set) Token: 0x06002E69 RID: 11881
		[DispId(18)]
		public virtual extern SQLDMO_PUBATTRIB_TYPE PublicationAttributes { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001712 RID: 5906
		// (get) Token: 0x06002E6A RID: 11882
		[DispId(20)]
		public virtual extern bool HasSubscription { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001713 RID: 5907
		// (get) Token: 0x06002E6B RID: 11883
		// (set) Token: 0x06002E6C RID: 11884
		[DispId(30)]
		public virtual extern bool AllowSynchronousTransactions { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001714 RID: 5908
		// (get) Token: 0x06002E6D RID: 11885
		// (set) Token: 0x06002E6E RID: 11886
		[DispId(31)]
		public virtual extern bool AutogenerateSyncProcedures { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001715 RID: 5909
		// (get) Token: 0x06002E6F RID: 11887
		// (set) Token: 0x06002E70 RID: 11888
		[DispId(32)]
		public virtual extern SQLDMO_REPFREQ_TYPE ReplicationFrequency { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001716 RID: 5910
		// (get) Token: 0x06002E71 RID: 11889
		[DispId(50)]
		public virtual extern TransArticles TransArticles { [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001717 RID: 5911
		// (get) Token: 0x06002E72 RID: 11890
		[DispId(51)]
		public virtual extern TransSubscriptions TransSubscriptions { [DispId(51)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002E73 RID: 11891
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x06002E74 RID: 11892
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void BeginAlter();

		// Token: 0x06002E75 RID: 11893
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DoAlter();

		// Token: 0x06002E76 RID: 11894
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CancelAlter();

		// Token: 0x06002E77 RID: 11895
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ActivateSubscriptions();

		// Token: 0x06002E78 RID: 11896
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x06002E79 RID: 11897
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumSubscriptions();

		// Token: 0x06002E7A RID: 11898
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RefreshChildren();

		// Token: 0x06002E7B RID: 11899
		[DispId(111)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ReInitializeAllSubscriptions();

		// Token: 0x06002E7C RID: 11900
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumPublicationAccesses([In] [Optional] bool bReturnGranted);

		// Token: 0x06002E7D RID: 11901
		[DispId(113)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void GrantPublicationAccess([MarshalAs(UnmanagedType.BStr)] [In] string szLoginName);

		// Token: 0x06002E7E RID: 11902
		[DispId(114)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RevokePublicationAccess([MarshalAs(UnmanagedType.BStr)] [In] string szLoginName);

		// Token: 0x17001718 RID: 5912
		// (get) Token: 0x06002E7F RID: 11903
		// (set) Token: 0x06002E80 RID: 11904
		[DispId(33)]
		public virtual extern bool AllowQueuedTransactions { [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001719 RID: 5913
		// (get) Token: 0x06002E81 RID: 11905
		// (set) Token: 0x06002E82 RID: 11906
		[DispId(34)]
		public virtual extern string AltSnapshotFolder { [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700171A RID: 5914
		// (get) Token: 0x06002E83 RID: 11907
		// (set) Token: 0x06002E84 RID: 11908
		[DispId(35)]
		public virtual extern string PreSnapshotScript { [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700171B RID: 5915
		// (get) Token: 0x06002E85 RID: 11909
		// (set) Token: 0x06002E86 RID: 11910
		[DispId(36)]
		public virtual extern string PostSnapshotScript { [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700171C RID: 5916
		// (get) Token: 0x06002E87 RID: 11911
		// (set) Token: 0x06002E88 RID: 11912
		[DispId(37)]
		public virtual extern string FTPAddress { [DispId(37)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(37)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700171D RID: 5917
		// (get) Token: 0x06002E89 RID: 11913
		// (set) Token: 0x06002E8A RID: 11914
		[DispId(38)]
		public virtual extern int FTPPort { [DispId(38)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(38)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700171E RID: 5918
		// (get) Token: 0x06002E8B RID: 11915
		// (set) Token: 0x06002E8C RID: 11916
		[DispId(39)]
		public virtual extern string FTPSubdirectory { [DispId(39)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(39)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700171F RID: 5919
		// (get) Token: 0x06002E8D RID: 11917
		// (set) Token: 0x06002E8E RID: 11918
		[DispId(40)]
		public virtual extern string FTPLogin { [DispId(40)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(40)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001720 RID: 5920
		// (set) Token: 0x06002E8F RID: 11919
		[DispId(41)]
		public virtual extern string FTPPassword { [DispId(41)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001721 RID: 5921
		// (get) Token: 0x06002E90 RID: 11920
		// (set) Token: 0x06002E91 RID: 11921
		[DispId(42)]
		public virtual extern bool AllowDTS { [DispId(42)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(42)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001722 RID: 5922
		// (get) Token: 0x06002E92 RID: 11922
		// (set) Token: 0x06002E93 RID: 11923
		[DispId(43)]
		public virtual extern bool CentralizedConflicts { [DispId(43)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(43)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001723 RID: 5923
		// (get) Token: 0x06002E94 RID: 11924
		// (set) Token: 0x06002E95 RID: 11925
		[DispId(44)]
		public virtual extern int ConflictRetention { [DispId(44)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(44)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001724 RID: 5924
		// (get) Token: 0x06002E96 RID: 11926
		// (set) Token: 0x06002E97 RID: 11927
		[DispId(45)]
		public virtual extern SQLDMO_CONFLICTPOLICY_TYPE ConflictPolicy { [DispId(45)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(45)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001725 RID: 5925
		// (get) Token: 0x06002E98 RID: 11928
		// (set) Token: 0x06002E99 RID: 11929
		[DispId(46)]
		public virtual extern SQLDMO_REPLQUEUE_TYPE QueueType { [DispId(46)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(46)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001726 RID: 5926
		// (get) Token: 0x06002E9A RID: 11930
		[DispId(47)]
		public virtual extern SQLDMO_REPLCOMPLEVEL_TYPE CompatibilityLevel { [DispId(47)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001727 RID: 5927
		// (get) Token: 0x06002E9B RID: 11931
		// (set) Token: 0x06002E9C RID: 11932
		[DispId(48)]
		public virtual extern bool InActiveDirectory { [DispId(48)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(48)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002E9D RID: 11933
		[DispId(115)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string BrowseSnapshotFolder([MarshalAs(UnmanagedType.BStr)] [In] [Optional] string szSubscriberName, [MarshalAs(UnmanagedType.BStr)] [In] [Optional] string szSubscriberDB);

		// Token: 0x06002E9E RID: 11934
		[DispId(116)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ValidatePublication([In] [Optional] SQLDMO_VALIDATIONOPTION_TYPE ValidationOption, [In] [Optional] SQLDMO_VALIDATIONMETHOD_TYPE ValidationMethod, [In] [Optional] bool fShutDownAgent);

		// Token: 0x06002E9F RID: 11935
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ValidateSubscriptions([MarshalAs(UnmanagedType.BStr)] [In] string szSubscriberNames, [MarshalAs(UnmanagedType.BStr)] [In] string szSubscriberDBs, [In] [Optional] SQLDMO_VALIDATIONOPTION_TYPE ValidationOption, [In] [Optional] SQLDMO_VALIDATIONMETHOD_TYPE ValidationMethod, [In] [Optional] bool fShutDownAgent);

		// Token: 0x06002EA0 RID: 11936
		[DispId(118)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ReplicateUserDefinedScript([MarshalAs(UnmanagedType.BStr)] [In] string szScriptFilePath);

		// Token: 0x06002EA1 RID: 11937
		[DispId(119)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CopySnapshot([MarshalAs(UnmanagedType.BStr)] [In] string szDestinationFolder, [MarshalAs(UnmanagedType.BStr)] [In] [Optional] string szSubscriberName, [MarshalAs(UnmanagedType.BStr)] [In] [Optional] string szSubscriberDB);

		// Token: 0x17001728 RID: 5928
		// (get) Token: 0x06002EA2 RID: 11938
		public virtual extern Application _TransPublication_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001729 RID: 5929
		// (get) Token: 0x06002EA3 RID: 11939
		public virtual extern _IVSQLDMOStdObject _TransPublication_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700172A RID: 5930
		// (get) Token: 0x06002EA4 RID: 11940
		// (set) Token: 0x06002EA5 RID: 11941
		public virtual extern int _TransPublication_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700172B RID: 5931
		// (get) Token: 0x06002EA6 RID: 11942
		public virtual extern SQLDMO_OBJECT_TYPE _TransPublication_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700172C RID: 5932
		// (get) Token: 0x06002EA7 RID: 11943
		public virtual extern Properties _TransPublication_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700172D RID: 5933
		// (get) Token: 0x06002EA8 RID: 11944
		// (set) Token: 0x06002EA9 RID: 11945
		public virtual extern string _TransPublication_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700172E RID: 5934
		// (get) Token: 0x06002EAA RID: 11946
		public virtual extern int _TransPublication_ID { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700172F RID: 5935
		// (get) Token: 0x06002EAB RID: 11947
		// (set) Token: 0x06002EAC RID: 11948
		public virtual extern string _TransPublication_Description { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001730 RID: 5936
		// (get) Token: 0x06002EAD RID: 11949
		// (set) Token: 0x06002EAE RID: 11950
		public virtual extern bool _TransPublication_Enabled { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001731 RID: 5937
		// (get) Token: 0x06002EAF RID: 11951
		// (set) Token: 0x06002EB0 RID: 11952
		public virtual extern int _TransPublication_RetentionPeriod { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001732 RID: 5938
		// (get) Token: 0x06002EB1 RID: 11953
		// (set) Token: 0x06002EB2 RID: 11954
		public virtual extern SQLDMO_INITIALSYNC_TYPE _TransPublication_SnapshotMethod { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001733 RID: 5939
		// (get) Token: 0x06002EB3 RID: 11955
		// (set) Token: 0x06002EB4 RID: 11956
		public virtual extern bool _TransPublication_SnapshotAvailable { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001734 RID: 5940
		// (get) Token: 0x06002EB5 RID: 11957
		public virtual extern Schedule _TransPublication_SnapshotSchedule { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001735 RID: 5941
		// (get) Token: 0x06002EB6 RID: 11958
		public virtual extern string _TransPublication_SnapshotJobID { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001736 RID: 5942
		// (get) Token: 0x06002EB7 RID: 11959
		// (set) Token: 0x06002EB8 RID: 11960
		public virtual extern SQLDMO_PUBATTRIB_TYPE _TransPublication_PublicationAttributes { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001737 RID: 5943
		// (get) Token: 0x06002EB9 RID: 11961
		public virtual extern bool _TransPublication_HasSubscription { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001738 RID: 5944
		// (get) Token: 0x06002EBA RID: 11962
		// (set) Token: 0x06002EBB RID: 11963
		public virtual extern bool _TransPublication_AllowSynchronousTransactions { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001739 RID: 5945
		// (get) Token: 0x06002EBC RID: 11964
		// (set) Token: 0x06002EBD RID: 11965
		public virtual extern bool _TransPublication_AutogenerateSyncProcedures { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700173A RID: 5946
		// (get) Token: 0x06002EBE RID: 11966
		// (set) Token: 0x06002EBF RID: 11967
		public virtual extern SQLDMO_REPFREQ_TYPE _TransPublication_ReplicationFrequency { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700173B RID: 5947
		// (get) Token: 0x06002EC0 RID: 11968
		public virtual extern TransArticles _TransPublication_TransArticles { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700173C RID: 5948
		// (get) Token: 0x06002EC1 RID: 11969
		public virtual extern TransSubscriptions _TransPublication_TransSubscriptions { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002EC2 RID: 11970
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _TransPublication_Remove();

		// Token: 0x06002EC3 RID: 11971
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _TransPublication_BeginAlter();

		// Token: 0x06002EC4 RID: 11972
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _TransPublication_DoAlter();

		// Token: 0x06002EC5 RID: 11973
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _TransPublication_CancelAlter();

		// Token: 0x06002EC6 RID: 11974
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _TransPublication_ActivateSubscriptions();

		// Token: 0x06002EC7 RID: 11975
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _TransPublication_Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x06002EC8 RID: 11976
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _TransPublication_EnumSubscriptions();

		// Token: 0x06002EC9 RID: 11977
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _TransPublication_RefreshChildren();

		// Token: 0x06002ECA RID: 11978
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _TransPublication_ReInitializeAllSubscriptions();

		// Token: 0x06002ECB RID: 11979
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _TransPublication_EnumPublicationAccesses([In] [Optional] bool bReturnGranted);

		// Token: 0x06002ECC RID: 11980
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _TransPublication_GrantPublicationAccess([MarshalAs(UnmanagedType.BStr)] [In] string szLoginName);

		// Token: 0x06002ECD RID: 11981
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _TransPublication_RevokePublicationAccess([MarshalAs(UnmanagedType.BStr)] [In] string szLoginName);
	}
}
