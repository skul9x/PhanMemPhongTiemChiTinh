using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001C3 RID: 451
	[Guid("100202C1-E260-11CF-AE68-00AA004A34D5")]
	[ComSourceInterfaces("SQLDMO.ServerSink\0\0")]
	[DefaultMember("Databases")]
	[ClassInterface(0)]
	[TypeLibType(2)]
	[ComImport]
	public class SQLServer2Class : _SQLServer2, SQLServer2, ServerSink_Event, _SQLServer
	{
		// Token: 0x06002355 RID: 9045
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern SQLServer2Class();

		// Token: 0x170011B1 RID: 4529
		// (get) Token: 0x06002356 RID: 9046
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011B2 RID: 4530
		// (get) Token: 0x06002357 RID: 9047
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011B3 RID: 4531
		// (get) Token: 0x06002358 RID: 9048
		// (set) Token: 0x06002359 RID: 9049
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011B4 RID: 4532
		// (get) Token: 0x0600235A RID: 9050
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011B5 RID: 4533
		// (get) Token: 0x0600235B RID: 9051
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011B6 RID: 4534
		// (get) Token: 0x0600235C RID: 9052
		[DispId(0)]
		[IndexerName("Databases")]
		public virtual extern Databases Databases { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011B7 RID: 4535
		// (get) Token: 0x0600235D RID: 9053
		// (set) Token: 0x0600235E RID: 9054
		[DispId(12)]
		public virtual extern string Password { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170011B8 RID: 4536
		// (get) Token: 0x0600235F RID: 9055
		// (set) Token: 0x06002360 RID: 9056
		[DispId(13)]
		public virtual extern string Name { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170011B9 RID: 4537
		// (get) Token: 0x06002361 RID: 9057
		// (set) Token: 0x06002362 RID: 9058
		[DispId(14)]
		public virtual extern string Login { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170011BA RID: 4538
		// (get) Token: 0x06002363 RID: 9059
		[DispId(15)]
		public virtual extern string VersionString { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170011BB RID: 4539
		// (get) Token: 0x06002364 RID: 9060
		[DispId(16)]
		public virtual extern BackupDevices BackupDevices { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011BC RID: 4540
		// (get) Token: 0x06002365 RID: 9061
		[DispId(17)]
		public virtual extern int VersionMajor { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011BD RID: 4541
		// (get) Token: 0x06002366 RID: 9062
		[DispId(18)]
		public virtual extern int VersionMinor { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011BE RID: 4542
		// (get) Token: 0x06002367 RID: 9063
		// (set) Token: 0x06002368 RID: 9064
		[DispId(19)]
		public virtual extern string CommandTerminator { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170011BF RID: 4543
		// (get) Token: 0x06002369 RID: 9065
		[DispId(20)]
		public virtual extern string TrueName { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170011C0 RID: 4544
		// (get) Token: 0x0600236A RID: 9066
		[DispId(21)]
		public virtual extern int ConnectionID { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011C1 RID: 4545
		// (get) Token: 0x0600236B RID: 9067
		[DispId(22)]
		public virtual extern string TrueLogin { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170011C2 RID: 4546
		// (get) Token: 0x0600236C RID: 9068
		[DispId(26)]
		public virtual extern IntegratedSecurity IntegratedSecurity { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011C3 RID: 4547
		// (get) Token: 0x0600236D RID: 9069
		[DispId(27)]
		public virtual extern Languages Languages { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011C4 RID: 4548
		// (get) Token: 0x0600236E RID: 9070
		[DispId(28)]
		public virtual extern RemoteServers RemoteServers { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011C5 RID: 4549
		// (get) Token: 0x0600236F RID: 9071
		[DispId(29)]
		public virtual extern Logins Logins { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011C6 RID: 4550
		// (get) Token: 0x06002370 RID: 9072
		[DispId(30)]
		public virtual extern SQLDMO_SRVUSERPROFILE_TYPE UserProfile { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011C7 RID: 4551
		// (get) Token: 0x06002371 RID: 9073
		[DispId(31)]
		public virtual extern int MaxNumericPrecision { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011C8 RID: 4552
		// (get) Token: 0x06002372 RID: 9074
		[DispId(32)]
		public virtual extern int NextDeviceNumber { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011C9 RID: 4553
		// (get) Token: 0x06002373 RID: 9075
		// (set) Token: 0x06002374 RID: 9076
		[DispId(33)]
		public virtual extern int QueryTimeout { [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011CA RID: 4554
		// (get) Token: 0x06002375 RID: 9077
		// (set) Token: 0x06002376 RID: 9078
		[DispId(34)]
		public virtual extern int LoginTimeout { [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011CB RID: 4555
		// (get) Token: 0x06002377 RID: 9079
		// (set) Token: 0x06002378 RID: 9080
		[DispId(35)]
		public virtual extern int NetPacketSize { [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011CC RID: 4556
		// (get) Token: 0x06002379 RID: 9081
		// (set) Token: 0x0600237A RID: 9082
		[DispId(36)]
		public virtual extern string HostName { [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170011CD RID: 4557
		// (get) Token: 0x0600237B RID: 9083
		// (set) Token: 0x0600237C RID: 9084
		[DispId(37)]
		public virtual extern string ApplicationName { [DispId(37)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(37)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170011CE RID: 4558
		// (get) Token: 0x0600237D RID: 9085
		// (set) Token: 0x0600237E RID: 9086
		[DispId(38)]
		public virtual extern bool LoginSecure { [DispId(38)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(38)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011CF RID: 4559
		// (get) Token: 0x0600237F RID: 9087
		[DispId(39)]
		public virtual extern int ProcessID { [DispId(39)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011D0 RID: 4560
		// (get) Token: 0x06002380 RID: 9088
		[DispId(40)]
		public virtual extern SQLDMO_SVCSTATUS_TYPE Status { [DispId(40)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011D1 RID: 4561
		// (get) Token: 0x06002381 RID: 9089
		[DispId(43)]
		public virtual extern Registry Registry { [DispId(43)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011D2 RID: 4562
		// (get) Token: 0x06002382 RID: 9090
		[DispId(44)]
		public virtual extern Configuration Configuration { [DispId(44)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011D3 RID: 4563
		// (get) Token: 0x06002383 RID: 9091
		[DispId(45)]
		public virtual extern JobServer JobServer { [DispId(45)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011D4 RID: 4564
		// (get) Token: 0x06002384 RID: 9092
		[DispId(46)]
		public virtual extern string ProcessInputBuffer { [DispId(46)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170011D5 RID: 4565
		// (get) Token: 0x06002385 RID: 9093
		[DispId(47)]
		public virtual extern string ProcessOutputBuffer { [DispId(47)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170011D6 RID: 4566
		// (get) Token: 0x06002386 RID: 9094
		// (set) Token: 0x06002387 RID: 9095
		[DispId(49)]
		public virtual extern string Language { [DispId(49)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(49)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170011D7 RID: 4567
		// (get) Token: 0x06002388 RID: 9096
		// (set) Token: 0x06002389 RID: 9097
		[DispId(50)]
		public virtual extern bool AutoReConnect { [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011D8 RID: 4568
		// (get) Token: 0x0600238A RID: 9098
		// (set) Token: 0x0600238B RID: 9099
		[DispId(51)]
		public virtual extern int StatusInfoRefetchInterval { [DispId(51)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(51)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011D9 RID: 4569
		// (get) Token: 0x0600238C RID: 9100
		[DispId(52)]
		public virtual extern bool SaLogin { [DispId(52)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011DA RID: 4570
		// (get) Token: 0x0600238D RID: 9101
		// (set) Token: 0x0600238E RID: 9102
		[DispId(57)]
		public virtual extern bool AnsiNulls { [DispId(57)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(57)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600238F RID: 9103
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Connect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ServerName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Login, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password);

		// Token: 0x06002390 RID: 9104
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Close();

		// Token: 0x06002391 RID: 9105
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DisConnect();

		// Token: 0x06002392 RID: 9106
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void KillProcess([In] int lProcessID);

		// Token: 0x06002393 RID: 9107
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ExecuteImmediate([MarshalAs(UnmanagedType.BStr)] [In] string Command, [In] SQLDMO_EXEC_TYPE ExecType = SQLDMO_EXEC_TYPE.SQLDMOExec_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x06002394 RID: 9108
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ReConnect();

		// Token: 0x06002395 RID: 9109
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Shutdown([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Wait);

		// Token: 0x06002396 RID: 9110
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Start([In] bool StartMode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Server, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Login, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password);

		// Token: 0x06002397 RID: 9111
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void UnloadODSDLL([MarshalAs(UnmanagedType.BStr)] [In] string DLLName);

		// Token: 0x06002398 RID: 9112
		[DispId(111)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void KillDatabase([MarshalAs(UnmanagedType.BStr)] [In] string DatabaseName);

		// Token: 0x06002399 RID: 9113
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults ExecuteWithResults([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x0600239A RID: 9114
		[DispId(113)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList ListStartupProcedures();

		// Token: 0x0600239B RID: 9115
		[DispId(114)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void BeginTransaction([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TransactionName);

		// Token: 0x0600239C RID: 9116
		[DispId(115)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CommitTransaction([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TransactionName);

		// Token: 0x0600239D RID: 9117
		[DispId(116)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SaveTransaction([MarshalAs(UnmanagedType.BStr)] [In] string SavepointName);

		// Token: 0x0600239E RID: 9118
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RollbackTransaction([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TransactionOrSavepointName);

		// Token: 0x0600239F RID: 9119
		[DispId(118)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CommandShellImmediate([MarshalAs(UnmanagedType.BStr)] [In] string Command);

		// Token: 0x060023A0 RID: 9120
		[DispId(119)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults ReadErrorLog([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LogNumber);

		// Token: 0x060023A1 RID: 9121
		[DispId(120)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumErrorLogs();

		// Token: 0x060023A2 RID: 9122
		[DispId(121)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumAvailableMedia([In] SQLDMO_MEDIA_TYPE MediaType = SQLDMO_MEDIA_TYPE.SQLDMOMedia_All);

		// Token: 0x060023A3 RID: 9123
		[DispId(122)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumDirectories([MarshalAs(UnmanagedType.BStr)] [In] string PathName);

		// Token: 0x060023A4 RID: 9124
		[DispId(123)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumServerAttributes();

		// Token: 0x060023A5 RID: 9125
		[DispId(124)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumVersionInfo([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Prefixes);

		// Token: 0x060023A6 RID: 9126
		[DispId(125)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumLocks([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object WhoByID);

		// Token: 0x060023A7 RID: 9127
		[DispId(126)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults CommandShellWithResults([MarshalAs(UnmanagedType.BStr)] [In] string Command);

		// Token: 0x060023A8 RID: 9128
		[DispId(127)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults ReadBackupHeader([MarshalAs(UnmanagedType.Interface)] [In] _Restore LoadSpec);

		// Token: 0x060023A9 RID: 9129
		[DispId(130)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumProcesses([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object WhoByNameOrID);

		// Token: 0x060023AA RID: 9130
		[DispId(131)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Pause();

		// Token: 0x060023AB RID: 9131
		[DispId(132)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Continue();

		// Token: 0x060023AC RID: 9132
		[DispId(136)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool VerifyConnection([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReconnectIfDead);

		// Token: 0x060023AD RID: 9133
		[DispId(137)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool IsOS([In] SQLDMO_OS_TYPE lType);

		// Token: 0x060023AE RID: 9134
		[DispId(138)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void AddStartParameter([MarshalAs(UnmanagedType.BStr)] [In] string NewParam);

		// Token: 0x170011DB RID: 4571
		// (get) Token: 0x060023AF RID: 9135
		[DispId(53)]
		public virtual extern string NetName { [DispId(53)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x060023B0 RID: 9136
		[DispId(139)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults ExecuteWithResultsAndMessages([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length, [MarshalAs(UnmanagedType.BStr)] [Optional] out string Messages);

		// Token: 0x060023B1 RID: 9137
		[DispId(140)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumLoginMappings();

		// Token: 0x170011DC RID: 4572
		// (get) Token: 0x060023B2 RID: 9138
		[DispId(54)]
		public virtual extern _Replication Replication { [DispId(54)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011DD RID: 4573
		// (get) Token: 0x060023B3 RID: 9139
		// (set) Token: 0x060023B4 RID: 9140
		[DispId(55)]
		public virtual extern bool EnableBcp { [DispId(55)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(55)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011DE RID: 4574
		// (get) Token: 0x060023B5 RID: 9141
		// (set) Token: 0x060023B6 RID: 9142
		[DispId(56)]
		public virtual extern int BlockingTimeout { [DispId(56)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(56)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011DF RID: 4575
		// (get) Token: 0x060023B7 RID: 9143
		[DispId(58)]
		public virtual extern ServerRoles ServerRoles { [DispId(58)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011E0 RID: 4576
		// (get) Token: 0x060023B8 RID: 9144
		[DispId(59)]
		public virtual extern bool Isdbcreator { [DispId(59)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011E1 RID: 4577
		// (get) Token: 0x060023B9 RID: 9145
		[DispId(60)]
		public virtual extern bool Isdiskadmin { [DispId(60)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011E2 RID: 4578
		// (get) Token: 0x060023BA RID: 9146
		[DispId(61)]
		public virtual extern bool Isprocessadmin { [DispId(61)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011E3 RID: 4579
		// (get) Token: 0x060023BB RID: 9147
		[DispId(62)]
		public virtual extern bool Issecurityadmin { [DispId(62)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011E4 RID: 4580
		// (get) Token: 0x060023BC RID: 9148
		[DispId(63)]
		public virtual extern bool Isserveradmin { [DispId(63)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011E5 RID: 4581
		// (get) Token: 0x060023BD RID: 9149
		[DispId(64)]
		public virtual extern bool Issetupadmin { [DispId(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011E6 RID: 4582
		// (get) Token: 0x060023BE RID: 9150
		[DispId(65)]
		public virtual extern bool Issysadmin { [DispId(65)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060023BF RID: 9151
		[DispId(142)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumNTDomainGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Domain);

		// Token: 0x060023C0 RID: 9152
		[DispId(143)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumAccountInfo([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Account, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ListAll);

		// Token: 0x060023C1 RID: 9153
		[DispId(144)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern NameList ListMembers([In] SQLDMO_ROLE_TYPE Type);

		// Token: 0x060023C2 RID: 9154
		[DispId(145)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool IsLogin([MarshalAs(UnmanagedType.BStr)] [In] string LoginName);

		// Token: 0x060023C3 RID: 9155
		[DispId(146)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Abort();

		// Token: 0x060023C4 RID: 9156
		[DispId(147)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string DetachDB([MarshalAs(UnmanagedType.BStr)] [In] string DBName, [In] [Optional] bool bCheck);

		// Token: 0x060023C5 RID: 9157
		[DispId(148)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string AttachDB([MarshalAs(UnmanagedType.BStr)] [In] string DBName, [MarshalAs(UnmanagedType.BStr)] [In] string DataFiles);

		// Token: 0x170011E7 RID: 4583
		// (get) Token: 0x060023C6 RID: 9158
		// (set) Token: 0x060023C7 RID: 9159
		[DispId(66)]
		public virtual extern bool QuotedIdentifier { [DispId(66)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(66)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011E8 RID: 4584
		// (get) Token: 0x060023C8 RID: 9160
		[DispId(67)]
		public virtual extern LinkedServers LinkedServers { [DispId(67)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011E9 RID: 4585
		// (set) Token: 0x060023C9 RID: 9161
		[DispId(68)]
		public virtual extern int CodePageOverride { [DispId(68)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011EA RID: 4586
		// (get) Token: 0x060023CA RID: 9162
		[DispId(69)]
		public virtual extern FullTextService FullTextService { [DispId(69)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011EB RID: 4587
		// (get) Token: 0x060023CB RID: 9163
		// (set) Token: 0x060023CC RID: 9164
		[DispId(70)]
		public virtual extern bool ODBCPrefix { [DispId(70)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(70)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060023CD RID: 9165
		[DispId(151)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Stop();

		// Token: 0x060023CE RID: 9166
		[DispId(152)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern SQLDMO_SQL_VER PingSQLServerVersion([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ServerName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Login, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password);

		// Token: 0x060023CF RID: 9167
		[DispId(153)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern SQLDMO_PACKAGE_TYPE IsPackage();

		// Token: 0x170011EC RID: 4588
		// (get) Token: 0x060023D0 RID: 9168
		// (set) Token: 0x060023D1 RID: 9169
		[DispId(71)]
		public virtual extern bool RegionalSetting { [DispId(71)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(71)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011ED RID: 4589
		// (get) Token: 0x060023D2 RID: 9170
		[DispId(72)]
		public virtual extern int CodePage { [DispId(72)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060023D3 RID: 9171
		[DispId(154)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string AttachDBWithSingleFile([MarshalAs(UnmanagedType.BStr)] [In] string DBName, [MarshalAs(UnmanagedType.BStr)] [In] string DataFile);

		// Token: 0x060023D4 RID: 9172
		[DispId(155)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool IsNTGroupMember([MarshalAs(UnmanagedType.BStr)] [In] string NTGroup, [MarshalAs(UnmanagedType.BStr)] [In] string NTUser);

		// Token: 0x170011EE RID: 4590
		// (get) Token: 0x060023D5 RID: 9173
		[DispId(73)]
		public virtual extern string ServerTime { [DispId(73)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170011EF RID: 4591
		// (get) Token: 0x060023D6 RID: 9174
		// (set) Token: 0x060023D7 RID: 9175
		[DispId(74)]
		public virtual extern bool TranslateChar { [DispId(74)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(74)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011F0 RID: 4592
		// (get) Token: 0x060023D8 RID: 9176
		// (set) Token: 0x060023D9 RID: 9177
		[DispId(75)]
		public virtual extern bool AutoStart { [DispId(75)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(75)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011F1 RID: 4593
		// (get) Token: 0x060023DA RID: 9178
		[DispId(76)]
		public virtual extern string StartupAccount { [DispId(76)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x060023DB RID: 9179
		[DispId(156)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool IsDetachedPrimaryFile([MarshalAs(UnmanagedType.BStr)] [In] string MDFName);

		// Token: 0x060023DC RID: 9180
		[DispId(157)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern NameList ListDetachedDBFiles([MarshalAs(UnmanagedType.BStr)] [In] string MDFName);

		// Token: 0x060023DD RID: 9181
		[DispId(158)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults DetachedDBInfo([MarshalAs(UnmanagedType.BStr)] [In] string MDFName);

		// Token: 0x060023DE RID: 9182
		[DispId(159)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern NameList ListCompatibilityLevels();

		// Token: 0x060023DF RID: 9183
		[DispId(160)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern NameList ListCollations();

		// Token: 0x060023E0 RID: 9184
		[DispId(161)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern NameList ListDetachedLogFiles([MarshalAs(UnmanagedType.BStr)] [In] string MDFName);

		// Token: 0x060023E1 RID: 9185
		[DispId(162)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern SQLDMO_SECURITY_TYPE ServerLoginMode([MarshalAs(UnmanagedType.BStr)] [In] string ServerName);

		// Token: 0x170011F2 RID: 4594
		// (get) Token: 0x060023E2 RID: 9186
		[DispId(77)]
		public virtual extern string InstanceName { [DispId(77)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170011F3 RID: 4595
		// (get) Token: 0x060023E3 RID: 9187
		[DispId(78)]
		public virtual extern string ServiceName { [DispId(78)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170011F4 RID: 4596
		// (get) Token: 0x060023E4 RID: 9188
		[DispId(79)]
		public virtual extern int PID { [DispId(79)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011F5 RID: 4597
		// (get) Token: 0x060023E5 RID: 9189
		[DispId(80)]
		public virtual extern bool IsClustered { [DispId(80)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011F6 RID: 4598
		// (get) Token: 0x060023E6 RID: 9190
		[DispId(81)]
		public virtual extern string Collation { [DispId(81)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170011F7 RID: 4599
		// (get) Token: 0x060023E7 RID: 9191
		[DispId(82)]
		public virtual extern bool IsFullTextInstalled { [DispId(82)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060023E8 RID: 9192
		[DispId(163)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool AttachDBWithSingleFile2([MarshalAs(UnmanagedType.BStr)] [In] string DBName, [MarshalAs(UnmanagedType.BStr)] [In] string DataFile);

		// Token: 0x060023E9 RID: 9193
		[DispId(164)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern NameList ListInstalledInstances([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ServerName);

		// Token: 0x060023EA RID: 9194
		[DispId(165)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults ExecuteWithResultsAndMessages2([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.BStr)] out string Messages, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x060023EB RID: 9195
		[DispId(166)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumCollations();

		// Token: 0x170011F8 RID: 4600
		// (get) Token: 0x060023EC RID: 9196
		[DispId(83)]
		public virtual extern string ProductLevel { [DispId(83)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170011F9 RID: 4601
		// (get) Token: 0x060023ED RID: 9197
		[DispId(84)]
		public virtual extern bool Isbulkadmin { [DispId(84)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011FA RID: 4602
		// (get) Token: 0x060023EE RID: 9198
		public virtual extern Application _SQLServer_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011FB RID: 4603
		// (get) Token: 0x060023EF RID: 9199
		public virtual extern _IVSQLDMOStdObject _SQLServer_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011FC RID: 4604
		// (get) Token: 0x060023F0 RID: 9200
		// (set) Token: 0x060023F1 RID: 9201
		public virtual extern int _SQLServer_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011FD RID: 4605
		// (get) Token: 0x060023F2 RID: 9202
		public virtual extern SQLDMO_OBJECT_TYPE _SQLServer_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011FE RID: 4606
		// (get) Token: 0x060023F3 RID: 9203
		public virtual extern Properties _SQLServer_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011FF RID: 4607
		// (get) Token: 0x060023F4 RID: 9204
		public virtual extern Databases _SQLServer_Databases { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001200 RID: 4608
		// (get) Token: 0x060023F5 RID: 9205
		// (set) Token: 0x060023F6 RID: 9206
		public virtual extern string _SQLServer_Password { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001201 RID: 4609
		// (get) Token: 0x060023F7 RID: 9207
		// (set) Token: 0x060023F8 RID: 9208
		public virtual extern string _SQLServer_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001202 RID: 4610
		// (get) Token: 0x060023F9 RID: 9209
		// (set) Token: 0x060023FA RID: 9210
		public virtual extern string _SQLServer_Login { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001203 RID: 4611
		// (get) Token: 0x060023FB RID: 9211
		public virtual extern string _SQLServer_VersionString { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001204 RID: 4612
		// (get) Token: 0x060023FC RID: 9212
		public virtual extern BackupDevices _SQLServer_BackupDevices { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001205 RID: 4613
		// (get) Token: 0x060023FD RID: 9213
		public virtual extern int _SQLServer_VersionMajor { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001206 RID: 4614
		// (get) Token: 0x060023FE RID: 9214
		public virtual extern int _SQLServer_VersionMinor { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001207 RID: 4615
		// (get) Token: 0x060023FF RID: 9215
		// (set) Token: 0x06002400 RID: 9216
		public virtual extern string _SQLServer_CommandTerminator { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001208 RID: 4616
		// (get) Token: 0x06002401 RID: 9217
		public virtual extern string _SQLServer_TrueName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001209 RID: 4617
		// (get) Token: 0x06002402 RID: 9218
		public virtual extern int _SQLServer_ConnectionID { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700120A RID: 4618
		// (get) Token: 0x06002403 RID: 9219
		public virtual extern string _SQLServer_TrueLogin { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700120B RID: 4619
		// (get) Token: 0x06002404 RID: 9220
		public virtual extern IntegratedSecurity _SQLServer_IntegratedSecurity { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700120C RID: 4620
		// (get) Token: 0x06002405 RID: 9221
		public virtual extern Languages _SQLServer_Languages { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700120D RID: 4621
		// (get) Token: 0x06002406 RID: 9222
		public virtual extern RemoteServers _SQLServer_RemoteServers { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700120E RID: 4622
		// (get) Token: 0x06002407 RID: 9223
		public virtual extern Logins _SQLServer_Logins { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700120F RID: 4623
		// (get) Token: 0x06002408 RID: 9224
		public virtual extern SQLDMO_SRVUSERPROFILE_TYPE _SQLServer_UserProfile { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001210 RID: 4624
		// (get) Token: 0x06002409 RID: 9225
		public virtual extern int _SQLServer_MaxNumericPrecision { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001211 RID: 4625
		// (get) Token: 0x0600240A RID: 9226
		public virtual extern int _SQLServer_NextDeviceNumber { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001212 RID: 4626
		// (get) Token: 0x0600240B RID: 9227
		// (set) Token: 0x0600240C RID: 9228
		public virtual extern int _SQLServer_QueryTimeout { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001213 RID: 4627
		// (get) Token: 0x0600240D RID: 9229
		// (set) Token: 0x0600240E RID: 9230
		public virtual extern int _SQLServer_LoginTimeout { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001214 RID: 4628
		// (get) Token: 0x0600240F RID: 9231
		// (set) Token: 0x06002410 RID: 9232
		public virtual extern int _SQLServer_NetPacketSize { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001215 RID: 4629
		// (get) Token: 0x06002411 RID: 9233
		// (set) Token: 0x06002412 RID: 9234
		public virtual extern string _SQLServer_HostName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001216 RID: 4630
		// (get) Token: 0x06002413 RID: 9235
		// (set) Token: 0x06002414 RID: 9236
		public virtual extern string _SQLServer_ApplicationName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001217 RID: 4631
		// (get) Token: 0x06002415 RID: 9237
		// (set) Token: 0x06002416 RID: 9238
		public virtual extern bool _SQLServer_LoginSecure { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001218 RID: 4632
		// (get) Token: 0x06002417 RID: 9239
		public virtual extern int _SQLServer_ProcessID { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001219 RID: 4633
		// (get) Token: 0x06002418 RID: 9240
		public virtual extern SQLDMO_SVCSTATUS_TYPE _SQLServer_Status { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700121A RID: 4634
		// (get) Token: 0x06002419 RID: 9241
		public virtual extern Registry _SQLServer_Registry { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700121B RID: 4635
		// (get) Token: 0x0600241A RID: 9242
		public virtual extern Configuration _SQLServer_Configuration { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700121C RID: 4636
		// (get) Token: 0x0600241B RID: 9243
		public virtual extern JobServer _SQLServer_JobServer { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700121D RID: 4637
		// (get) Token: 0x0600241C RID: 9244
		public virtual extern string _SQLServer_ProcessInputBuffer { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700121E RID: 4638
		// (get) Token: 0x0600241D RID: 9245
		public virtual extern string _SQLServer_ProcessOutputBuffer { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700121F RID: 4639
		// (get) Token: 0x0600241E RID: 9246
		// (set) Token: 0x0600241F RID: 9247
		public virtual extern string _SQLServer_Language { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001220 RID: 4640
		// (get) Token: 0x06002420 RID: 9248
		// (set) Token: 0x06002421 RID: 9249
		public virtual extern bool _SQLServer_AutoReConnect { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001221 RID: 4641
		// (get) Token: 0x06002422 RID: 9250
		// (set) Token: 0x06002423 RID: 9251
		public virtual extern int _SQLServer_StatusInfoRefetchInterval { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001222 RID: 4642
		// (get) Token: 0x06002424 RID: 9252
		public virtual extern bool _SQLServer_SaLogin { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001223 RID: 4643
		// (get) Token: 0x06002425 RID: 9253
		// (set) Token: 0x06002426 RID: 9254
		public virtual extern bool _SQLServer_AnsiNulls { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002427 RID: 9255
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _SQLServer_Connect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ServerName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Login, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password);

		// Token: 0x06002428 RID: 9256
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _SQLServer_Close();

		// Token: 0x06002429 RID: 9257
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _SQLServer_DisConnect();

		// Token: 0x0600242A RID: 9258
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _SQLServer_KillProcess([In] int lProcessID);

		// Token: 0x0600242B RID: 9259
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _SQLServer_ExecuteImmediate([MarshalAs(UnmanagedType.BStr)] [In] string Command, [In] SQLDMO_EXEC_TYPE ExecType = SQLDMO_EXEC_TYPE.SQLDMOExec_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x0600242C RID: 9260
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _SQLServer_ReConnect();

		// Token: 0x0600242D RID: 9261
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _SQLServer_Shutdown([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Wait);

		// Token: 0x0600242E RID: 9262
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _SQLServer_Start([In] bool StartMode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Server, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Login, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password);

		// Token: 0x0600242F RID: 9263
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _SQLServer_UnloadODSDLL([MarshalAs(UnmanagedType.BStr)] [In] string DLLName);

		// Token: 0x06002430 RID: 9264
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _SQLServer_KillDatabase([MarshalAs(UnmanagedType.BStr)] [In] string DatabaseName);

		// Token: 0x06002431 RID: 9265
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _SQLServer_ExecuteWithResults([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x06002432 RID: 9266
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList _SQLServer_ListStartupProcedures();

		// Token: 0x06002433 RID: 9267
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _SQLServer_BeginTransaction([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TransactionName);

		// Token: 0x06002434 RID: 9268
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _SQLServer_CommitTransaction([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TransactionName);

		// Token: 0x06002435 RID: 9269
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _SQLServer_SaveTransaction([MarshalAs(UnmanagedType.BStr)] [In] string SavepointName);

		// Token: 0x06002436 RID: 9270
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _SQLServer_RollbackTransaction([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TransactionOrSavepointName);

		// Token: 0x06002437 RID: 9271
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _SQLServer_CommandShellImmediate([MarshalAs(UnmanagedType.BStr)] [In] string Command);

		// Token: 0x06002438 RID: 9272
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _SQLServer_ReadErrorLog([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LogNumber);

		// Token: 0x06002439 RID: 9273
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _SQLServer_EnumErrorLogs();

		// Token: 0x0600243A RID: 9274
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _SQLServer_EnumAvailableMedia([In] SQLDMO_MEDIA_TYPE MediaType = SQLDMO_MEDIA_TYPE.SQLDMOMedia_All);

		// Token: 0x0600243B RID: 9275
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _SQLServer_EnumDirectories([MarshalAs(UnmanagedType.BStr)] [In] string PathName);

		// Token: 0x0600243C RID: 9276
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _SQLServer_EnumServerAttributes();

		// Token: 0x0600243D RID: 9277
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _SQLServer_EnumVersionInfo([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Prefixes);

		// Token: 0x0600243E RID: 9278
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _SQLServer_EnumLocks([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object WhoByID);

		// Token: 0x0600243F RID: 9279
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _SQLServer_CommandShellWithResults([MarshalAs(UnmanagedType.BStr)] [In] string Command);

		// Token: 0x06002440 RID: 9280
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _SQLServer_ReadBackupHeader([MarshalAs(UnmanagedType.Interface)] [In] _Restore LoadSpec);

		// Token: 0x06002441 RID: 9281
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _SQLServer_EnumProcesses([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object WhoByNameOrID);

		// Token: 0x06002442 RID: 9282
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _SQLServer_Pause();

		// Token: 0x06002443 RID: 9283
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _SQLServer_Continue();

		// Token: 0x06002444 RID: 9284
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool _SQLServer_VerifyConnection([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReconnectIfDead);

		// Token: 0x06002445 RID: 9285
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool _SQLServer_IsOS([In] SQLDMO_OS_TYPE lType);

		// Token: 0x06002446 RID: 9286
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _SQLServer_AddStartParameter([MarshalAs(UnmanagedType.BStr)] [In] string NewParam);

		// Token: 0x17001224 RID: 4644
		// (get) Token: 0x06002447 RID: 9287
		public virtual extern string _SQLServer_NetName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06002448 RID: 9288
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _SQLServer_ExecuteWithResultsAndMessages([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length, [MarshalAs(UnmanagedType.BStr)] [Optional] out string Messages);

		// Token: 0x06002449 RID: 9289
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _SQLServer_EnumLoginMappings();

		// Token: 0x17001225 RID: 4645
		// (get) Token: 0x0600244A RID: 9290
		public virtual extern _Replication _SQLServer_Replication { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001226 RID: 4646
		// (get) Token: 0x0600244B RID: 9291
		// (set) Token: 0x0600244C RID: 9292
		public virtual extern bool _SQLServer_EnableBcp { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001227 RID: 4647
		// (get) Token: 0x0600244D RID: 9293
		// (set) Token: 0x0600244E RID: 9294
		public virtual extern int _SQLServer_BlockingTimeout { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001228 RID: 4648
		// (get) Token: 0x0600244F RID: 9295
		public virtual extern ServerRoles _SQLServer_ServerRoles { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001229 RID: 4649
		// (get) Token: 0x06002450 RID: 9296
		public virtual extern bool _SQLServer_Isdbcreator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700122A RID: 4650
		// (get) Token: 0x06002451 RID: 9297
		public virtual extern bool _SQLServer_Isdiskadmin { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700122B RID: 4651
		// (get) Token: 0x06002452 RID: 9298
		public virtual extern bool _SQLServer_Isprocessadmin { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700122C RID: 4652
		// (get) Token: 0x06002453 RID: 9299
		public virtual extern bool _SQLServer_Issecurityadmin { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700122D RID: 4653
		// (get) Token: 0x06002454 RID: 9300
		public virtual extern bool _SQLServer_Isserveradmin { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700122E RID: 4654
		// (get) Token: 0x06002455 RID: 9301
		public virtual extern bool _SQLServer_Issetupadmin { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700122F RID: 4655
		// (get) Token: 0x06002456 RID: 9302
		public virtual extern bool _SQLServer_Issysadmin { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06002457 RID: 9303
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _SQLServer_EnumNTDomainGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Domain);

		// Token: 0x06002458 RID: 9304
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _SQLServer_EnumAccountInfo([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Account, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ListAll);

		// Token: 0x06002459 RID: 9305
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern NameList _SQLServer_ListMembers([In] SQLDMO_ROLE_TYPE Type);

		// Token: 0x0600245A RID: 9306
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool _SQLServer_IsLogin([MarshalAs(UnmanagedType.BStr)] [In] string LoginName);

		// Token: 0x0600245B RID: 9307
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _SQLServer_Abort();

		// Token: 0x0600245C RID: 9308
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _SQLServer_DetachDB([MarshalAs(UnmanagedType.BStr)] [In] string DBName, [In] [Optional] bool bCheck);

		// Token: 0x0600245D RID: 9309
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _SQLServer_AttachDB([MarshalAs(UnmanagedType.BStr)] [In] string DBName, [MarshalAs(UnmanagedType.BStr)] [In] string DataFiles);

		// Token: 0x17001230 RID: 4656
		// (get) Token: 0x0600245E RID: 9310
		// (set) Token: 0x0600245F RID: 9311
		public virtual extern bool _SQLServer_QuotedIdentifier { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001231 RID: 4657
		// (get) Token: 0x06002460 RID: 9312
		public virtual extern LinkedServers _SQLServer_LinkedServers { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001232 RID: 4658
		// (set) Token: 0x06002461 RID: 9313
		public virtual extern int _SQLServer_CodePageOverride { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001233 RID: 4659
		// (get) Token: 0x06002462 RID: 9314
		public virtual extern FullTextService _SQLServer_FullTextService { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001234 RID: 4660
		// (get) Token: 0x06002463 RID: 9315
		// (set) Token: 0x06002464 RID: 9316
		public virtual extern bool _SQLServer_ODBCPrefix { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002465 RID: 9317
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _SQLServer_Stop();

		// Token: 0x06002466 RID: 9318
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern SQLDMO_SQL_VER _SQLServer_PingSQLServerVersion([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ServerName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Login, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password);

		// Token: 0x06002467 RID: 9319
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern SQLDMO_PACKAGE_TYPE _SQLServer_IsPackage();

		// Token: 0x17001235 RID: 4661
		// (get) Token: 0x06002468 RID: 9320
		// (set) Token: 0x06002469 RID: 9321
		public virtual extern bool _SQLServer_RegionalSetting { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001236 RID: 4662
		// (get) Token: 0x0600246A RID: 9322
		public virtual extern int _SQLServer_CodePage { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600246B RID: 9323
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _SQLServer_AttachDBWithSingleFile([MarshalAs(UnmanagedType.BStr)] [In] string DBName, [MarshalAs(UnmanagedType.BStr)] [In] string DataFile);

		// Token: 0x0600246C RID: 9324
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool _SQLServer_IsNTGroupMember([MarshalAs(UnmanagedType.BStr)] [In] string NTGroup, [MarshalAs(UnmanagedType.BStr)] [In] string NTUser);

		// Token: 0x17001237 RID: 4663
		// (get) Token: 0x0600246D RID: 9325
		public virtual extern string _SQLServer_ServerTime { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001238 RID: 4664
		// (get) Token: 0x0600246E RID: 9326
		// (set) Token: 0x0600246F RID: 9327
		public virtual extern bool _SQLServer_TranslateChar { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x14000021 RID: 33
		// (add) Token: 0x06002470 RID: 9328
		// (remove) Token: 0x06002471 RID: 9329
		public virtual extern event ServerSink_QueryTimeoutEventHandler ServerSink_Event_QueryTimeout;

		// Token: 0x14000022 RID: 34
		// (add) Token: 0x06002472 RID: 9330
		// (remove) Token: 0x06002473 RID: 9331
		public virtual extern event ServerSink_ServerMessageEventHandler ServerMessage;

		// Token: 0x14000023 RID: 35
		// (add) Token: 0x06002474 RID: 9332
		// (remove) Token: 0x06002475 RID: 9333
		public virtual extern event ServerSink_ConnectionBrokenEventHandler ConnectionBroken;

		// Token: 0x14000024 RID: 36
		// (add) Token: 0x06002476 RID: 9334
		// (remove) Token: 0x06002477 RID: 9335
		public virtual extern event ServerSink_RemoteLoginFailedEventHandler RemoteLoginFailed;

		// Token: 0x14000025 RID: 37
		// (add) Token: 0x06002478 RID: 9336
		// (remove) Token: 0x06002479 RID: 9337
		public virtual extern event ServerSink_CommandSentEventHandler CommandSent;
	}
}
