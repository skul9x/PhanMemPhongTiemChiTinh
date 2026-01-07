using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000081 RID: 129
	[TypeLibType(4288)]
	[Guid("10020206-E260-11CF-AE68-00AA004A34D5")]
	[DefaultMember("Databases")]
	[ComImport]
	public interface _SQLServer : _IVSQLDMOStdObject
	{
		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x0600018A RID: 394
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x0600018B RID: 395
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x0600018C RID: 396
		// (set) Token: 0x0600018D RID: 397
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x0600018E RID: 398
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x0600018F RID: 399
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000190 RID: 400
		[DispId(0)]
		[IndexerName("Databases")]
		Databases Databases { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000191 RID: 401
		// (set) Token: 0x06000192 RID: 402
		[DispId(12)]
		string Password { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000193 RID: 403
		// (set) Token: 0x06000194 RID: 404
		[DispId(13)]
		string Name { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x06000195 RID: 405
		// (set) Token: 0x06000196 RID: 406
		[DispId(14)]
		string Login { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000197 RID: 407
		[DispId(15)]
		string VersionString { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000198 RID: 408
		[DispId(16)]
		BackupDevices BackupDevices { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000199 RID: 409
		[DispId(17)]
		int VersionMajor { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x0600019A RID: 410
		[DispId(18)]
		int VersionMinor { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x0600019B RID: 411
		// (set) Token: 0x0600019C RID: 412
		[DispId(19)]
		string CommandTerminator { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x0600019D RID: 413
		[DispId(20)]
		string TrueName { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x0600019E RID: 414
		[DispId(21)]
		int ConnectionID { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x0600019F RID: 415
		[DispId(22)]
		string TrueLogin { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x060001A0 RID: 416
		[DispId(26)]
		IntegratedSecurity IntegratedSecurity { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x060001A1 RID: 417
		[DispId(27)]
		Languages Languages { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x060001A2 RID: 418
		[DispId(28)]
		RemoteServers RemoteServers { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x060001A3 RID: 419
		[DispId(29)]
		Logins Logins { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x060001A4 RID: 420
		[DispId(30)]
		SQLDMO_SRVUSERPROFILE_TYPE UserProfile { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x060001A5 RID: 421
		[DispId(31)]
		int MaxNumericPrecision { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x060001A6 RID: 422
		[DispId(32)]
		int NextDeviceNumber { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x060001A7 RID: 423
		// (set) Token: 0x060001A8 RID: 424
		[DispId(33)]
		int QueryTimeout { [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x060001A9 RID: 425
		// (set) Token: 0x060001AA RID: 426
		[DispId(34)]
		int LoginTimeout { [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x060001AB RID: 427
		// (set) Token: 0x060001AC RID: 428
		[DispId(35)]
		int NetPacketSize { [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x060001AD RID: 429
		// (set) Token: 0x060001AE RID: 430
		[DispId(36)]
		string HostName { [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x060001AF RID: 431
		// (set) Token: 0x060001B0 RID: 432
		[DispId(37)]
		string ApplicationName { [DispId(37)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(37)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x060001B1 RID: 433
		// (set) Token: 0x060001B2 RID: 434
		[DispId(38)]
		bool LoginSecure { [DispId(38)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(38)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x060001B3 RID: 435
		[DispId(39)]
		int ProcessID { [DispId(39)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x060001B4 RID: 436
		[DispId(40)]
		SQLDMO_SVCSTATUS_TYPE Status { [DispId(40)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x060001B5 RID: 437
		[DispId(43)]
		Registry Registry { [DispId(43)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x060001B6 RID: 438
		[DispId(44)]
		Configuration Configuration { [DispId(44)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x060001B7 RID: 439
		[DispId(45)]
		JobServer JobServer { [DispId(45)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x060001B8 RID: 440
		[DispId(46)]
		string ProcessInputBuffer { [DispId(46)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x060001B9 RID: 441
		[DispId(47)]
		string ProcessOutputBuffer { [DispId(47)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x060001BA RID: 442
		// (set) Token: 0x060001BB RID: 443
		[DispId(49)]
		string Language { [DispId(49)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(49)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x060001BC RID: 444
		// (set) Token: 0x060001BD RID: 445
		[DispId(50)]
		bool AutoReConnect { [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x060001BE RID: 446
		// (set) Token: 0x060001BF RID: 447
		[DispId(51)]
		int StatusInfoRefetchInterval { [DispId(51)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(51)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x060001C0 RID: 448
		[DispId(52)]
		bool SaLogin { [DispId(52)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x060001C1 RID: 449
		// (set) Token: 0x060001C2 RID: 450
		[DispId(57)]
		bool AnsiNulls { [DispId(57)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(57)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060001C3 RID: 451
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Connect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ServerName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Login, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password);

		// Token: 0x060001C4 RID: 452
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Close();

		// Token: 0x060001C5 RID: 453
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DisConnect();

		// Token: 0x060001C6 RID: 454
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void KillProcess([In] int lProcessID);

		// Token: 0x060001C7 RID: 455
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ExecuteImmediate([MarshalAs(UnmanagedType.BStr)] [In] string Command, [In] SQLDMO_EXEC_TYPE ExecType = SQLDMO_EXEC_TYPE.SQLDMOExec_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x060001C8 RID: 456
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReConnect();

		// Token: 0x060001C9 RID: 457
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Shutdown([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Wait);

		// Token: 0x060001CA RID: 458
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Start([In] bool StartMode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Server, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Login, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password);

		// Token: 0x060001CB RID: 459
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UnloadODSDLL([MarshalAs(UnmanagedType.BStr)] [In] string DLLName);

		// Token: 0x060001CC RID: 460
		[DispId(111)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void KillDatabase([MarshalAs(UnmanagedType.BStr)] [In] string DatabaseName);

		// Token: 0x060001CD RID: 461
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults ExecuteWithResults([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x060001CE RID: 462
		[DispId(113)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SQLObjectList ListStartupProcedures();

		// Token: 0x060001CF RID: 463
		[DispId(114)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeginTransaction([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TransactionName);

		// Token: 0x060001D0 RID: 464
		[DispId(115)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CommitTransaction([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TransactionName);

		// Token: 0x060001D1 RID: 465
		[DispId(116)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SaveTransaction([MarshalAs(UnmanagedType.BStr)] [In] string SavepointName);

		// Token: 0x060001D2 RID: 466
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RollbackTransaction([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TransactionOrSavepointName);

		// Token: 0x060001D3 RID: 467
		[DispId(118)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CommandShellImmediate([MarshalAs(UnmanagedType.BStr)] [In] string Command);

		// Token: 0x060001D4 RID: 468
		[DispId(119)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults ReadErrorLog([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LogNumber);

		// Token: 0x060001D5 RID: 469
		[DispId(120)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumErrorLogs();

		// Token: 0x060001D6 RID: 470
		[DispId(121)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumAvailableMedia([In] SQLDMO_MEDIA_TYPE MediaType = SQLDMO_MEDIA_TYPE.SQLDMOMedia_All);

		// Token: 0x060001D7 RID: 471
		[DispId(122)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumDirectories([MarshalAs(UnmanagedType.BStr)] [In] string PathName);

		// Token: 0x060001D8 RID: 472
		[DispId(123)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumServerAttributes();

		// Token: 0x060001D9 RID: 473
		[DispId(124)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumVersionInfo([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Prefixes);

		// Token: 0x060001DA RID: 474
		[DispId(125)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumLocks([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object WhoByID);

		// Token: 0x060001DB RID: 475
		[DispId(126)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults CommandShellWithResults([MarshalAs(UnmanagedType.BStr)] [In] string Command);

		// Token: 0x060001DC RID: 476
		[DispId(127)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults ReadBackupHeader([MarshalAs(UnmanagedType.Interface)] [In] _Restore LoadSpec);

		// Token: 0x060001DD RID: 477
		[DispId(130)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumProcesses([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object WhoByNameOrID);

		// Token: 0x060001DE RID: 478
		[DispId(131)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Pause();

		// Token: 0x060001DF RID: 479
		[DispId(132)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Continue();

		// Token: 0x060001E0 RID: 480
		[DispId(136)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool VerifyConnection([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReconnectIfDead);

		// Token: 0x060001E1 RID: 481
		[DispId(137)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool IsOS([In] SQLDMO_OS_TYPE lType);

		// Token: 0x060001E2 RID: 482
		[DispId(138)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddStartParameter([MarshalAs(UnmanagedType.BStr)] [In] string NewParam);

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x060001E3 RID: 483
		[DispId(53)]
		string NetName { [DispId(53)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x060001E4 RID: 484
		[DispId(139)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults ExecuteWithResultsAndMessages([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length, [MarshalAs(UnmanagedType.BStr)] [Optional] out string Messages);

		// Token: 0x060001E5 RID: 485
		[DispId(140)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumLoginMappings();

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x060001E6 RID: 486
		[DispId(54)]
		_Replication Replication { [DispId(54)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x060001E7 RID: 487
		// (set) Token: 0x060001E8 RID: 488
		[DispId(55)]
		bool EnableBcp { [DispId(55)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(55)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x060001E9 RID: 489
		// (set) Token: 0x060001EA RID: 490
		[DispId(56)]
		int BlockingTimeout { [DispId(56)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(56)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x060001EB RID: 491
		[DispId(58)]
		ServerRoles ServerRoles { [DispId(58)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x060001EC RID: 492
		[DispId(59)]
		bool Isdbcreator { [DispId(59)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x060001ED RID: 493
		[DispId(60)]
		bool Isdiskadmin { [DispId(60)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x060001EE RID: 494
		[DispId(61)]
		bool Isprocessadmin { [DispId(61)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x060001EF RID: 495
		[DispId(62)]
		bool Issecurityadmin { [DispId(62)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x060001F0 RID: 496
		[DispId(63)]
		bool Isserveradmin { [DispId(63)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x060001F1 RID: 497
		[DispId(64)]
		bool Issetupadmin { [DispId(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x060001F2 RID: 498
		[DispId(65)]
		bool Issysadmin { [DispId(65)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060001F3 RID: 499
		[DispId(142)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumNTDomainGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Domain);

		// Token: 0x060001F4 RID: 500
		[DispId(143)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumAccountInfo([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Account, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ListAll);

		// Token: 0x060001F5 RID: 501
		[DispId(144)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		NameList ListMembers([In] SQLDMO_ROLE_TYPE Type);

		// Token: 0x060001F6 RID: 502
		[DispId(145)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool IsLogin([MarshalAs(UnmanagedType.BStr)] [In] string LoginName);

		// Token: 0x060001F7 RID: 503
		[TypeLibFunc(64)]
		[DispId(146)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Abort();

		// Token: 0x060001F8 RID: 504
		[DispId(147)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string DetachDB([MarshalAs(UnmanagedType.BStr)] [In] string DBName, [In] [Optional] bool bCheck);

		// Token: 0x060001F9 RID: 505
		[DispId(148)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string AttachDB([MarshalAs(UnmanagedType.BStr)] [In] string DBName, [MarshalAs(UnmanagedType.BStr)] [In] string DataFiles);

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x060001FA RID: 506
		// (set) Token: 0x060001FB RID: 507
		[DispId(66)]
		bool QuotedIdentifier { [DispId(66)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(66)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x060001FC RID: 508
		[DispId(67)]
		LinkedServers LinkedServers { [DispId(67)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000F9 RID: 249
		// (set) Token: 0x060001FD RID: 509
		[DispId(68)]
		int CodePageOverride { [TypeLibFunc(64)] [DispId(68)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x060001FE RID: 510
		[DispId(69)]
		FullTextService FullTextService { [DispId(69)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x060001FF RID: 511
		// (set) Token: 0x06000200 RID: 512
		[DispId(70)]
		bool ODBCPrefix { [DispId(70)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(70)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000201 RID: 513
		[DispId(151)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Stop();

		// Token: 0x06000202 RID: 514
		[DispId(152)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		SQLDMO_SQL_VER PingSQLServerVersion([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ServerName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Login, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password);

		// Token: 0x06000203 RID: 515
		[DispId(153)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		SQLDMO_PACKAGE_TYPE IsPackage();

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x06000204 RID: 516
		// (set) Token: 0x06000205 RID: 517
		[DispId(71)]
		bool RegionalSetting { [DispId(71)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(71)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x06000206 RID: 518
		[DispId(72)]
		int CodePage { [DispId(72)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000207 RID: 519
		[DispId(154)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string AttachDBWithSingleFile([MarshalAs(UnmanagedType.BStr)] [In] string DBName, [MarshalAs(UnmanagedType.BStr)] [In] string DataFile);

		// Token: 0x06000208 RID: 520
		[DispId(155)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool IsNTGroupMember([MarshalAs(UnmanagedType.BStr)] [In] string NTGroup, [MarshalAs(UnmanagedType.BStr)] [In] string NTUser);

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x06000209 RID: 521
		[DispId(73)]
		string ServerTime { [TypeLibFunc(64)] [DispId(73)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x0600020A RID: 522
		// (set) Token: 0x0600020B RID: 523
		[DispId(74)]
		bool TranslateChar { [DispId(74)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(74)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
