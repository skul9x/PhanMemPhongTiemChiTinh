using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001B7 RID: 439
	[TypeLibType(4288)]
	[Guid("10020216-E260-11CF-AE68-00AA004A34D5")]
	[DefaultMember("Databases")]
	[ComImport]
	public interface _SQLServer2 : _SQLServer
	{
		// Token: 0x1700110B RID: 4363
		// (get) Token: 0x0600221D RID: 8733
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700110C RID: 4364
		// (get) Token: 0x0600221E RID: 8734
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700110D RID: 4365
		// (get) Token: 0x0600221F RID: 8735
		// (set) Token: 0x06002220 RID: 8736
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700110E RID: 4366
		// (get) Token: 0x06002221 RID: 8737
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700110F RID: 4367
		// (get) Token: 0x06002222 RID: 8738
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001110 RID: 4368
		// (get) Token: 0x06002223 RID: 8739
		[DispId(0)]
		[IndexerName("Databases")]
		Databases Databases { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001111 RID: 4369
		// (get) Token: 0x06002224 RID: 8740
		// (set) Token: 0x06002225 RID: 8741
		[DispId(12)]
		string Password { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001112 RID: 4370
		// (get) Token: 0x06002226 RID: 8742
		// (set) Token: 0x06002227 RID: 8743
		[DispId(13)]
		string Name { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001113 RID: 4371
		// (get) Token: 0x06002228 RID: 8744
		// (set) Token: 0x06002229 RID: 8745
		[DispId(14)]
		string Login { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001114 RID: 4372
		// (get) Token: 0x0600222A RID: 8746
		[DispId(15)]
		string VersionString { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001115 RID: 4373
		// (get) Token: 0x0600222B RID: 8747
		[DispId(16)]
		BackupDevices BackupDevices { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001116 RID: 4374
		// (get) Token: 0x0600222C RID: 8748
		[DispId(17)]
		int VersionMajor { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001117 RID: 4375
		// (get) Token: 0x0600222D RID: 8749
		[DispId(18)]
		int VersionMinor { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001118 RID: 4376
		// (get) Token: 0x0600222E RID: 8750
		// (set) Token: 0x0600222F RID: 8751
		[DispId(19)]
		string CommandTerminator { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001119 RID: 4377
		// (get) Token: 0x06002230 RID: 8752
		[DispId(20)]
		string TrueName { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700111A RID: 4378
		// (get) Token: 0x06002231 RID: 8753
		[DispId(21)]
		int ConnectionID { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700111B RID: 4379
		// (get) Token: 0x06002232 RID: 8754
		[DispId(22)]
		string TrueLogin { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700111C RID: 4380
		// (get) Token: 0x06002233 RID: 8755
		[DispId(26)]
		IntegratedSecurity IntegratedSecurity { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700111D RID: 4381
		// (get) Token: 0x06002234 RID: 8756
		[DispId(27)]
		Languages Languages { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700111E RID: 4382
		// (get) Token: 0x06002235 RID: 8757
		[DispId(28)]
		RemoteServers RemoteServers { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700111F RID: 4383
		// (get) Token: 0x06002236 RID: 8758
		[DispId(29)]
		Logins Logins { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001120 RID: 4384
		// (get) Token: 0x06002237 RID: 8759
		[DispId(30)]
		SQLDMO_SRVUSERPROFILE_TYPE UserProfile { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001121 RID: 4385
		// (get) Token: 0x06002238 RID: 8760
		[DispId(31)]
		int MaxNumericPrecision { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001122 RID: 4386
		// (get) Token: 0x06002239 RID: 8761
		[DispId(32)]
		int NextDeviceNumber { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001123 RID: 4387
		// (get) Token: 0x0600223A RID: 8762
		// (set) Token: 0x0600223B RID: 8763
		[DispId(33)]
		int QueryTimeout { [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001124 RID: 4388
		// (get) Token: 0x0600223C RID: 8764
		// (set) Token: 0x0600223D RID: 8765
		[DispId(34)]
		int LoginTimeout { [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001125 RID: 4389
		// (get) Token: 0x0600223E RID: 8766
		// (set) Token: 0x0600223F RID: 8767
		[DispId(35)]
		int NetPacketSize { [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001126 RID: 4390
		// (get) Token: 0x06002240 RID: 8768
		// (set) Token: 0x06002241 RID: 8769
		[DispId(36)]
		string HostName { [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001127 RID: 4391
		// (get) Token: 0x06002242 RID: 8770
		// (set) Token: 0x06002243 RID: 8771
		[DispId(37)]
		string ApplicationName { [DispId(37)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(37)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001128 RID: 4392
		// (get) Token: 0x06002244 RID: 8772
		// (set) Token: 0x06002245 RID: 8773
		[DispId(38)]
		bool LoginSecure { [DispId(38)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(38)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001129 RID: 4393
		// (get) Token: 0x06002246 RID: 8774
		[DispId(39)]
		int ProcessID { [DispId(39)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700112A RID: 4394
		// (get) Token: 0x06002247 RID: 8775
		[DispId(40)]
		SQLDMO_SVCSTATUS_TYPE Status { [DispId(40)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700112B RID: 4395
		// (get) Token: 0x06002248 RID: 8776
		[DispId(43)]
		Registry Registry { [DispId(43)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700112C RID: 4396
		// (get) Token: 0x06002249 RID: 8777
		[DispId(44)]
		Configuration Configuration { [DispId(44)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700112D RID: 4397
		// (get) Token: 0x0600224A RID: 8778
		[DispId(45)]
		JobServer JobServer { [DispId(45)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700112E RID: 4398
		// (get) Token: 0x0600224B RID: 8779
		[DispId(46)]
		string ProcessInputBuffer { [DispId(46)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700112F RID: 4399
		// (get) Token: 0x0600224C RID: 8780
		[DispId(47)]
		string ProcessOutputBuffer { [DispId(47)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001130 RID: 4400
		// (get) Token: 0x0600224D RID: 8781
		// (set) Token: 0x0600224E RID: 8782
		[DispId(49)]
		string Language { [DispId(49)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(49)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001131 RID: 4401
		// (get) Token: 0x0600224F RID: 8783
		// (set) Token: 0x06002250 RID: 8784
		[DispId(50)]
		bool AutoReConnect { [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001132 RID: 4402
		// (get) Token: 0x06002251 RID: 8785
		// (set) Token: 0x06002252 RID: 8786
		[DispId(51)]
		int StatusInfoRefetchInterval { [DispId(51)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(51)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001133 RID: 4403
		// (get) Token: 0x06002253 RID: 8787
		[DispId(52)]
		bool SaLogin { [DispId(52)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001134 RID: 4404
		// (get) Token: 0x06002254 RID: 8788
		// (set) Token: 0x06002255 RID: 8789
		[DispId(57)]
		bool AnsiNulls { [DispId(57)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(57)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002256 RID: 8790
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Connect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ServerName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Login, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password);

		// Token: 0x06002257 RID: 8791
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Close();

		// Token: 0x06002258 RID: 8792
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DisConnect();

		// Token: 0x06002259 RID: 8793
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void KillProcess([In] int lProcessID);

		// Token: 0x0600225A RID: 8794
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ExecuteImmediate([MarshalAs(UnmanagedType.BStr)] [In] string Command, [In] SQLDMO_EXEC_TYPE ExecType = SQLDMO_EXEC_TYPE.SQLDMOExec_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x0600225B RID: 8795
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReConnect();

		// Token: 0x0600225C RID: 8796
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Shutdown([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Wait);

		// Token: 0x0600225D RID: 8797
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Start([In] bool StartMode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Server, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Login, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password);

		// Token: 0x0600225E RID: 8798
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UnloadODSDLL([MarshalAs(UnmanagedType.BStr)] [In] string DLLName);

		// Token: 0x0600225F RID: 8799
		[DispId(111)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void KillDatabase([MarshalAs(UnmanagedType.BStr)] [In] string DatabaseName);

		// Token: 0x06002260 RID: 8800
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults ExecuteWithResults([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x06002261 RID: 8801
		[DispId(113)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SQLObjectList ListStartupProcedures();

		// Token: 0x06002262 RID: 8802
		[DispId(114)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeginTransaction([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TransactionName);

		// Token: 0x06002263 RID: 8803
		[DispId(115)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CommitTransaction([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TransactionName);

		// Token: 0x06002264 RID: 8804
		[DispId(116)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SaveTransaction([MarshalAs(UnmanagedType.BStr)] [In] string SavepointName);

		// Token: 0x06002265 RID: 8805
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RollbackTransaction([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TransactionOrSavepointName);

		// Token: 0x06002266 RID: 8806
		[DispId(118)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CommandShellImmediate([MarshalAs(UnmanagedType.BStr)] [In] string Command);

		// Token: 0x06002267 RID: 8807
		[DispId(119)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults ReadErrorLog([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LogNumber);

		// Token: 0x06002268 RID: 8808
		[DispId(120)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumErrorLogs();

		// Token: 0x06002269 RID: 8809
		[DispId(121)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumAvailableMedia([In] SQLDMO_MEDIA_TYPE MediaType = SQLDMO_MEDIA_TYPE.SQLDMOMedia_All);

		// Token: 0x0600226A RID: 8810
		[DispId(122)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumDirectories([MarshalAs(UnmanagedType.BStr)] [In] string PathName);

		// Token: 0x0600226B RID: 8811
		[DispId(123)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumServerAttributes();

		// Token: 0x0600226C RID: 8812
		[DispId(124)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumVersionInfo([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Prefixes);

		// Token: 0x0600226D RID: 8813
		[DispId(125)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumLocks([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object WhoByID);

		// Token: 0x0600226E RID: 8814
		[DispId(126)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults CommandShellWithResults([MarshalAs(UnmanagedType.BStr)] [In] string Command);

		// Token: 0x0600226F RID: 8815
		[DispId(127)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults ReadBackupHeader([MarshalAs(UnmanagedType.Interface)] [In] _Restore LoadSpec);

		// Token: 0x06002270 RID: 8816
		[DispId(130)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumProcesses([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object WhoByNameOrID);

		// Token: 0x06002271 RID: 8817
		[DispId(131)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Pause();

		// Token: 0x06002272 RID: 8818
		[DispId(132)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Continue();

		// Token: 0x06002273 RID: 8819
		[DispId(136)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool VerifyConnection([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReconnectIfDead);

		// Token: 0x06002274 RID: 8820
		[DispId(137)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool IsOS([In] SQLDMO_OS_TYPE lType);

		// Token: 0x06002275 RID: 8821
		[DispId(138)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddStartParameter([MarshalAs(UnmanagedType.BStr)] [In] string NewParam);

		// Token: 0x17001135 RID: 4405
		// (get) Token: 0x06002276 RID: 8822
		[DispId(53)]
		string NetName { [DispId(53)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06002277 RID: 8823
		[DispId(139)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults ExecuteWithResultsAndMessages([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length, [MarshalAs(UnmanagedType.BStr)] [Optional] out string Messages);

		// Token: 0x06002278 RID: 8824
		[DispId(140)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumLoginMappings();

		// Token: 0x17001136 RID: 4406
		// (get) Token: 0x06002279 RID: 8825
		[DispId(54)]
		_Replication Replication { [DispId(54)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001137 RID: 4407
		// (get) Token: 0x0600227A RID: 8826
		// (set) Token: 0x0600227B RID: 8827
		[DispId(55)]
		bool EnableBcp { [DispId(55)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(55)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001138 RID: 4408
		// (get) Token: 0x0600227C RID: 8828
		// (set) Token: 0x0600227D RID: 8829
		[DispId(56)]
		int BlockingTimeout { [DispId(56)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(56)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001139 RID: 4409
		// (get) Token: 0x0600227E RID: 8830
		[DispId(58)]
		ServerRoles ServerRoles { [DispId(58)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700113A RID: 4410
		// (get) Token: 0x0600227F RID: 8831
		[DispId(59)]
		bool Isdbcreator { [DispId(59)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700113B RID: 4411
		// (get) Token: 0x06002280 RID: 8832
		[DispId(60)]
		bool Isdiskadmin { [DispId(60)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700113C RID: 4412
		// (get) Token: 0x06002281 RID: 8833
		[DispId(61)]
		bool Isprocessadmin { [DispId(61)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700113D RID: 4413
		// (get) Token: 0x06002282 RID: 8834
		[DispId(62)]
		bool Issecurityadmin { [DispId(62)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700113E RID: 4414
		// (get) Token: 0x06002283 RID: 8835
		[DispId(63)]
		bool Isserveradmin { [DispId(63)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700113F RID: 4415
		// (get) Token: 0x06002284 RID: 8836
		[DispId(64)]
		bool Issetupadmin { [DispId(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001140 RID: 4416
		// (get) Token: 0x06002285 RID: 8837
		[DispId(65)]
		bool Issysadmin { [DispId(65)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06002286 RID: 8838
		[DispId(142)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumNTDomainGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Domain);

		// Token: 0x06002287 RID: 8839
		[DispId(143)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumAccountInfo([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Account, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ListAll);

		// Token: 0x06002288 RID: 8840
		[DispId(144)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		NameList ListMembers([In] SQLDMO_ROLE_TYPE Type);

		// Token: 0x06002289 RID: 8841
		[DispId(145)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool IsLogin([MarshalAs(UnmanagedType.BStr)] [In] string LoginName);

		// Token: 0x0600228A RID: 8842
		[TypeLibFunc(64)]
		[DispId(146)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Abort();

		// Token: 0x0600228B RID: 8843
		[DispId(147)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string DetachDB([MarshalAs(UnmanagedType.BStr)] [In] string DBName, [In] [Optional] bool bCheck);

		// Token: 0x0600228C RID: 8844
		[DispId(148)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string AttachDB([MarshalAs(UnmanagedType.BStr)] [In] string DBName, [MarshalAs(UnmanagedType.BStr)] [In] string DataFiles);

		// Token: 0x17001141 RID: 4417
		// (get) Token: 0x0600228D RID: 8845
		// (set) Token: 0x0600228E RID: 8846
		[DispId(66)]
		bool QuotedIdentifier { [DispId(66)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(66)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001142 RID: 4418
		// (get) Token: 0x0600228F RID: 8847
		[DispId(67)]
		LinkedServers LinkedServers { [DispId(67)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001143 RID: 4419
		// (set) Token: 0x06002290 RID: 8848
		[DispId(68)]
		int CodePageOverride { [DispId(68)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001144 RID: 4420
		// (get) Token: 0x06002291 RID: 8849
		[DispId(69)]
		FullTextService FullTextService { [DispId(69)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001145 RID: 4421
		// (get) Token: 0x06002292 RID: 8850
		// (set) Token: 0x06002293 RID: 8851
		[DispId(70)]
		bool ODBCPrefix { [DispId(70)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(70)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002294 RID: 8852
		[DispId(151)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Stop();

		// Token: 0x06002295 RID: 8853
		[DispId(152)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		SQLDMO_SQL_VER PingSQLServerVersion([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ServerName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Login, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password);

		// Token: 0x06002296 RID: 8854
		[DispId(153)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		SQLDMO_PACKAGE_TYPE IsPackage();

		// Token: 0x17001146 RID: 4422
		// (get) Token: 0x06002297 RID: 8855
		// (set) Token: 0x06002298 RID: 8856
		[DispId(71)]
		bool RegionalSetting { [DispId(71)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(71)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001147 RID: 4423
		// (get) Token: 0x06002299 RID: 8857
		[DispId(72)]
		int CodePage { [DispId(72)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600229A RID: 8858
		[DispId(154)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string AttachDBWithSingleFile([MarshalAs(UnmanagedType.BStr)] [In] string DBName, [MarshalAs(UnmanagedType.BStr)] [In] string DataFile);

		// Token: 0x0600229B RID: 8859
		[DispId(155)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool IsNTGroupMember([MarshalAs(UnmanagedType.BStr)] [In] string NTGroup, [MarshalAs(UnmanagedType.BStr)] [In] string NTUser);

		// Token: 0x17001148 RID: 4424
		// (get) Token: 0x0600229C RID: 8860
		[DispId(73)]
		string ServerTime { [TypeLibFunc(64)] [DispId(73)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001149 RID: 4425
		// (get) Token: 0x0600229D RID: 8861
		// (set) Token: 0x0600229E RID: 8862
		[DispId(74)]
		bool TranslateChar { [DispId(74)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(74)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700114A RID: 4426
		// (get) Token: 0x0600229F RID: 8863
		// (set) Token: 0x060022A0 RID: 8864
		[DispId(75)]
		bool AutoStart { [DispId(75)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(75)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700114B RID: 4427
		// (get) Token: 0x060022A1 RID: 8865
		[DispId(76)]
		string StartupAccount { [DispId(76)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x060022A2 RID: 8866
		[DispId(156)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool IsDetachedPrimaryFile([MarshalAs(UnmanagedType.BStr)] [In] string MDFName);

		// Token: 0x060022A3 RID: 8867
		[DispId(157)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		NameList ListDetachedDBFiles([MarshalAs(UnmanagedType.BStr)] [In] string MDFName);

		// Token: 0x060022A4 RID: 8868
		[DispId(158)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults DetachedDBInfo([MarshalAs(UnmanagedType.BStr)] [In] string MDFName);

		// Token: 0x060022A5 RID: 8869
		[DispId(159)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		NameList ListCompatibilityLevels();

		// Token: 0x060022A6 RID: 8870
		[DispId(160)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		NameList ListCollations();

		// Token: 0x060022A7 RID: 8871
		[DispId(161)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		NameList ListDetachedLogFiles([MarshalAs(UnmanagedType.BStr)] [In] string MDFName);

		// Token: 0x060022A8 RID: 8872
		[DispId(162)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		SQLDMO_SECURITY_TYPE ServerLoginMode([MarshalAs(UnmanagedType.BStr)] [In] string ServerName);

		// Token: 0x1700114C RID: 4428
		// (get) Token: 0x060022A9 RID: 8873
		[DispId(77)]
		string InstanceName { [DispId(77)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700114D RID: 4429
		// (get) Token: 0x060022AA RID: 8874
		[DispId(78)]
		string ServiceName { [DispId(78)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700114E RID: 4430
		// (get) Token: 0x060022AB RID: 8875
		[DispId(79)]
		int PID { [DispId(79)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700114F RID: 4431
		// (get) Token: 0x060022AC RID: 8876
		[DispId(80)]
		bool IsClustered { [DispId(80)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001150 RID: 4432
		// (get) Token: 0x060022AD RID: 8877
		[DispId(81)]
		string Collation { [DispId(81)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001151 RID: 4433
		// (get) Token: 0x060022AE RID: 8878
		[DispId(82)]
		bool IsFullTextInstalled { [DispId(82)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060022AF RID: 8879
		[DispId(163)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool AttachDBWithSingleFile2([MarshalAs(UnmanagedType.BStr)] [In] string DBName, [MarshalAs(UnmanagedType.BStr)] [In] string DataFile);

		// Token: 0x060022B0 RID: 8880
		[DispId(164)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		NameList ListInstalledInstances([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ServerName);

		// Token: 0x060022B1 RID: 8881
		[DispId(165)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults ExecuteWithResultsAndMessages2([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.BStr)] out string Messages, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x060022B2 RID: 8882
		[DispId(166)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumCollations();

		// Token: 0x17001152 RID: 4434
		// (get) Token: 0x060022B3 RID: 8883
		[DispId(83)]
		string ProductLevel { [DispId(83)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001153 RID: 4435
		// (get) Token: 0x060022B4 RID: 8884
		[DispId(84)]
		bool Isbulkadmin { [DispId(84)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
