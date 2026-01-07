using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000206 RID: 518
	[TypeLibType(2)]
	[Guid("100313C1-E260-11CF-AE68-00AA004A34D5")]
	[ClassInterface(0)]
	[ComImport]
	public class DistributionDatabase2Class : _DistributionDatabase2, DistributionDatabase2, _DistributionDatabase
	{
		// Token: 0x06002DE3 RID: 11747
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern DistributionDatabase2Class();

		// Token: 0x170016C8 RID: 5832
		// (get) Token: 0x06002DE4 RID: 11748
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170016C9 RID: 5833
		// (get) Token: 0x06002DE5 RID: 11749
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170016CA RID: 5834
		// (get) Token: 0x06002DE6 RID: 11750
		// (set) Token: 0x06002DE7 RID: 11751
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170016CB RID: 5835
		// (get) Token: 0x06002DE8 RID: 11752
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170016CC RID: 5836
		// (get) Token: 0x06002DE9 RID: 11753
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170016CD RID: 5837
		// (get) Token: 0x06002DEA RID: 11754
		// (set) Token: 0x06002DEB RID: 11755
		[DispId(10)]
		public virtual extern string Name { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170016CE RID: 5838
		// (get) Token: 0x06002DEC RID: 11756
		// (set) Token: 0x06002DED RID: 11757
		[DispId(14)]
		public virtual extern int MinDistributionRetention { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170016CF RID: 5839
		// (get) Token: 0x06002DEE RID: 11758
		// (set) Token: 0x06002DEF RID: 11759
		[DispId(15)]
		public virtual extern int MaxDistributionRetention { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170016D0 RID: 5840
		// (get) Token: 0x06002DF0 RID: 11760
		// (set) Token: 0x06002DF1 RID: 11761
		[DispId(16)]
		public virtual extern int HistoryRetention { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170016D1 RID: 5841
		// (get) Token: 0x06002DF2 RID: 11762
		[DispId(17)]
		public virtual extern string HistoryCleanupTaskName { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170016D2 RID: 5842
		// (get) Token: 0x06002DF3 RID: 11763
		[DispId(18)]
		public virtual extern string DistributionCleanupTaskName { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170016D3 RID: 5843
		// (get) Token: 0x06002DF4 RID: 11764
		[DispId(20)]
		public virtual extern SQLDMO_TASKSTATUS_TYPE AgentsStatus { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170016D4 RID: 5844
		// (get) Token: 0x06002DF5 RID: 11765
		// (set) Token: 0x06002DF6 RID: 11766
		[DispId(21)]
		public virtual extern string DataFolder { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170016D5 RID: 5845
		// (get) Token: 0x06002DF7 RID: 11767
		// (set) Token: 0x06002DF8 RID: 11768
		[DispId(22)]
		public virtual extern string DataFile { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170016D6 RID: 5846
		// (get) Token: 0x06002DF9 RID: 11769
		// (set) Token: 0x06002DFA RID: 11770
		[DispId(23)]
		public virtual extern int DataFileSize { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170016D7 RID: 5847
		// (get) Token: 0x06002DFB RID: 11771
		// (set) Token: 0x06002DFC RID: 11772
		[DispId(24)]
		public virtual extern string LogFolder { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170016D8 RID: 5848
		// (get) Token: 0x06002DFD RID: 11773
		// (set) Token: 0x06002DFE RID: 11774
		[DispId(25)]
		public virtual extern string LogFile { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170016D9 RID: 5849
		// (get) Token: 0x06002DFF RID: 11775
		// (set) Token: 0x06002E00 RID: 11776
		[DispId(26)]
		public virtual extern int LogFileSize { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170016DA RID: 5850
		// (set) Token: 0x06002E01 RID: 11777
		[DispId(27)]
		public virtual extern SQLDMO_SECURITY_TYPE SecurityMode { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170016DB RID: 5851
		// (set) Token: 0x06002E02 RID: 11778
		[DispId(28)]
		public virtual extern string StandardLogin { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170016DC RID: 5852
		// (set) Token: 0x06002E03 RID: 11779
		[DispId(29)]
		public virtual extern string StandardPassword { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06002E04 RID: 11780
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x06002E05 RID: 11781
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Refresh();

		// Token: 0x06002E06 RID: 11782
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void BeginAlter();

		// Token: 0x06002E07 RID: 11783
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DoAlter();

		// Token: 0x06002E08 RID: 11784
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CancelAlter();

		// Token: 0x06002E09 RID: 11785
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x06002E0A RID: 11786
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumQueueReaderAgentSessions([In] int lPublicationID, [In] SQLDMO_SESSION_TYPE SessionType, [In] int SessionDuration, [In] int lEstimatedNumRecords);

		// Token: 0x06002E0B RID: 11787
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumQueueReaderAgentSessionDetails([In] int lPublicationID, [MarshalAs(UnmanagedType.BStr)] [In] string SessionID, [In] int lEstimatedNumRecords);

		// Token: 0x06002E0C RID: 11788
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumAgentErrorRecords([In] int ErrorID);

		// Token: 0x170016DD RID: 5853
		// (get) Token: 0x06002E0D RID: 11789
		public virtual extern Application _DistributionDatabase_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170016DE RID: 5854
		// (get) Token: 0x06002E0E RID: 11790
		public virtual extern _IVSQLDMOStdObject _DistributionDatabase_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170016DF RID: 5855
		// (get) Token: 0x06002E0F RID: 11791
		// (set) Token: 0x06002E10 RID: 11792
		public virtual extern int _DistributionDatabase_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170016E0 RID: 5856
		// (get) Token: 0x06002E11 RID: 11793
		public virtual extern SQLDMO_OBJECT_TYPE _DistributionDatabase_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170016E1 RID: 5857
		// (get) Token: 0x06002E12 RID: 11794
		public virtual extern Properties _DistributionDatabase_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170016E2 RID: 5858
		// (get) Token: 0x06002E13 RID: 11795
		// (set) Token: 0x06002E14 RID: 11796
		public virtual extern string _DistributionDatabase_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170016E3 RID: 5859
		// (get) Token: 0x06002E15 RID: 11797
		// (set) Token: 0x06002E16 RID: 11798
		public virtual extern int _DistributionDatabase_MinDistributionRetention { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170016E4 RID: 5860
		// (get) Token: 0x06002E17 RID: 11799
		// (set) Token: 0x06002E18 RID: 11800
		public virtual extern int _DistributionDatabase_MaxDistributionRetention { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170016E5 RID: 5861
		// (get) Token: 0x06002E19 RID: 11801
		// (set) Token: 0x06002E1A RID: 11802
		public virtual extern int _DistributionDatabase_HistoryRetention { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170016E6 RID: 5862
		// (get) Token: 0x06002E1B RID: 11803
		public virtual extern string _DistributionDatabase_HistoryCleanupTaskName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170016E7 RID: 5863
		// (get) Token: 0x06002E1C RID: 11804
		public virtual extern string _DistributionDatabase_DistributionCleanupTaskName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170016E8 RID: 5864
		// (get) Token: 0x06002E1D RID: 11805
		public virtual extern SQLDMO_TASKSTATUS_TYPE _DistributionDatabase_AgentsStatus { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170016E9 RID: 5865
		// (get) Token: 0x06002E1E RID: 11806
		// (set) Token: 0x06002E1F RID: 11807
		public virtual extern string _DistributionDatabase_DataFolder { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170016EA RID: 5866
		// (get) Token: 0x06002E20 RID: 11808
		// (set) Token: 0x06002E21 RID: 11809
		public virtual extern string _DistributionDatabase_DataFile { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170016EB RID: 5867
		// (get) Token: 0x06002E22 RID: 11810
		// (set) Token: 0x06002E23 RID: 11811
		public virtual extern int _DistributionDatabase_DataFileSize { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170016EC RID: 5868
		// (get) Token: 0x06002E24 RID: 11812
		// (set) Token: 0x06002E25 RID: 11813
		public virtual extern string _DistributionDatabase_LogFolder { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170016ED RID: 5869
		// (get) Token: 0x06002E26 RID: 11814
		// (set) Token: 0x06002E27 RID: 11815
		public virtual extern string _DistributionDatabase_LogFile { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170016EE RID: 5870
		// (get) Token: 0x06002E28 RID: 11816
		// (set) Token: 0x06002E29 RID: 11817
		public virtual extern int _DistributionDatabase_LogFileSize { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170016EF RID: 5871
		// (set) Token: 0x06002E2A RID: 11818
		public virtual extern SQLDMO_SECURITY_TYPE _DistributionDatabase_SecurityMode { [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170016F0 RID: 5872
		// (set) Token: 0x06002E2B RID: 11819
		public virtual extern string _DistributionDatabase_StandardLogin { [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170016F1 RID: 5873
		// (set) Token: 0x06002E2C RID: 11820
		public virtual extern string _DistributionDatabase_StandardPassword { [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06002E2D RID: 11821
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _DistributionDatabase_Remove();

		// Token: 0x06002E2E RID: 11822
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _DistributionDatabase_Refresh();

		// Token: 0x06002E2F RID: 11823
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _DistributionDatabase_BeginAlter();

		// Token: 0x06002E30 RID: 11824
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _DistributionDatabase_DoAlter();

		// Token: 0x06002E31 RID: 11825
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _DistributionDatabase_CancelAlter();

		// Token: 0x06002E32 RID: 11826
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _DistributionDatabase_Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);
	}
}
