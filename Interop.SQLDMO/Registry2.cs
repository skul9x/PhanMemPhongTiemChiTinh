using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001E1 RID: 481
	[TypeLibType(4288)]
	[Guid("10022716-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface Registry2 : Registry
	{
		// Token: 0x17001469 RID: 5225
		// (get) Token: 0x060028FC RID: 10492
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700146A RID: 5226
		// (get) Token: 0x060028FD RID: 10493
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700146B RID: 5227
		// (get) Token: 0x060028FE RID: 10494
		// (set) Token: 0x060028FF RID: 10495
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700146C RID: 5228
		// (get) Token: 0x06002900 RID: 10496
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700146D RID: 5229
		// (get) Token: 0x06002901 RID: 10497
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700146E RID: 5230
		// (get) Token: 0x06002902 RID: 10498
		// (set) Token: 0x06002903 RID: 10499
		[DispId(10)]
		bool AutostartMail { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700146F RID: 5231
		// (get) Token: 0x06002904 RID: 10500
		// (set) Token: 0x06002905 RID: 10501
		[DispId(11)]
		bool AutostartServer { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001470 RID: 5232
		// (get) Token: 0x06002906 RID: 10502
		[DispId(12)]
		bool CaseSensitive { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001471 RID: 5233
		// (get) Token: 0x06002907 RID: 10503
		[DispId(13)]
		string CharacterSet { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001472 RID: 5234
		// (get) Token: 0x06002908 RID: 10504
		// (set) Token: 0x06002909 RID: 10505
		[DispId(15)]
		string ErrorLogPath { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001473 RID: 5235
		// (get) Token: 0x0600290A RID: 10506
		// (set) Token: 0x0600290B RID: 10507
		[DispId(16)]
		string MailAccountName { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001474 RID: 5236
		// (get) Token: 0x0600290C RID: 10508
		// (set) Token: 0x0600290D RID: 10509
		[DispId(17)]
		string MailPassword { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001475 RID: 5237
		// (get) Token: 0x0600290E RID: 10510
		// (set) Token: 0x0600290F RID: 10511
		[DispId(18)]
		string MasterDBPath { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001476 RID: 5238
		// (get) Token: 0x06002910 RID: 10512
		[DispId(19)]
		bool NTEventLogging { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001477 RID: 5239
		// (get) Token: 0x06002911 RID: 10513
		[DispId(20)]
		int NumberOfProcessors { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001478 RID: 5240
		// (get) Token: 0x06002912 RID: 10514
		// (set) Token: 0x06002913 RID: 10515
		[DispId(21)]
		SQLDMO_PERFMON_TYPE PerfMonMode { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001479 RID: 5241
		// (get) Token: 0x06002914 RID: 10516
		[DispId(22)]
		int PhysicalMemory { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700147A RID: 5242
		// (get) Token: 0x06002915 RID: 10517
		// (set) Token: 0x06002916 RID: 10518
		[DispId(24)]
		bool AutostartLicensing { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700147B RID: 5243
		// (get) Token: 0x06002917 RID: 10519
		[DispId(25)]
		string RegisteredOrganization { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700147C RID: 5244
		// (get) Token: 0x06002918 RID: 10520
		[DispId(26)]
		string RegisteredOwner { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700147D RID: 5245
		// (get) Token: 0x06002919 RID: 10521
		[DispId(27)]
		string SortOrder { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700147E RID: 5246
		// (get) Token: 0x0600291A RID: 10522
		// (set) Token: 0x0600291B RID: 10523
		[DispId(28)]
		string SQLRootPath { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700147F RID: 5247
		// (get) Token: 0x0600291C RID: 10524
		// (set) Token: 0x0600291D RID: 10525
		[DispId(29)]
		string SQLDataRoot { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001480 RID: 5248
		// (get) Token: 0x0600291E RID: 10526
		// (set) Token: 0x0600291F RID: 10527
		[DispId(30)]
		int TapeLoadWaitTime { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001481 RID: 5249
		// (get) Token: 0x06002920 RID: 10528
		[DispId(31)]
		bool ReplicationInstalled { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001482 RID: 5250
		// (get) Token: 0x06002921 RID: 10529
		// (set) Token: 0x06002922 RID: 10530
		[DispId(32)]
		bool AutostartDTC { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001483 RID: 5251
		// (get) Token: 0x06002923 RID: 10531
		// (set) Token: 0x06002924 RID: 10532
		[DispId(33)]
		string BackupDirectory { [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001484 RID: 5252
		// (get) Token: 0x06002925 RID: 10533
		// (set) Token: 0x06002926 RID: 10534
		[DispId(34)]
		string AgentLogFile { [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001485 RID: 5253
		// (get) Token: 0x06002927 RID: 10535
		[DispId(35)]
		bool SuperSocketEncrypt { [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001486 RID: 5254
		// (get) Token: 0x06002928 RID: 10536
		// (set) Token: 0x06002929 RID: 10537
		[DispId(36)]
		string SuperSocketList { [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001487 RID: 5255
		// (get) Token: 0x0600292A RID: 10538
		// (set) Token: 0x0600292B RID: 10539
		[DispId(37)]
		string NP { [DispId(37)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(37)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001488 RID: 5256
		// (get) Token: 0x0600292C RID: 10540
		[DispId(38)]
		bool TcpFlag { [DispId(38)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001489 RID: 5257
		// (get) Token: 0x0600292D RID: 10541
		// (set) Token: 0x0600292E RID: 10542
		[DispId(39)]
		string TcpPort { [DispId(39)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(39)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700148A RID: 5258
		// (get) Token: 0x0600292F RID: 10543
		[DispId(40)]
		bool SpxFlag { [DispId(40)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700148B RID: 5259
		// (get) Token: 0x06002930 RID: 10544
		// (set) Token: 0x06002931 RID: 10545
		[DispId(41)]
		int SpxPort { [DispId(41)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(41)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700148C RID: 5260
		// (get) Token: 0x06002932 RID: 10546
		// (set) Token: 0x06002933 RID: 10547
		[DispId(42)]
		string SpxServiceName { [DispId(42)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(42)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700148D RID: 5261
		// (get) Token: 0x06002934 RID: 10548
		// (set) Token: 0x06002935 RID: 10549
		[DispId(43)]
		string Adsp { [DispId(43)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(43)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700148E RID: 5262
		// (get) Token: 0x06002936 RID: 10550
		[DispId(44)]
		bool RpcEncrypt { [DispId(44)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700148F RID: 5263
		// (get) Token: 0x06002937 RID: 10551
		// (set) Token: 0x06002938 RID: 10552
		[DispId(45)]
		string RpcList { [DispId(45)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(45)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001490 RID: 5264
		// (get) Token: 0x06002939 RID: 10553
		// (set) Token: 0x0600293A RID: 10554
		[DispId(46)]
		int RpcMinCalls { [DispId(46)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(46)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001491 RID: 5265
		// (get) Token: 0x0600293B RID: 10555
		// (set) Token: 0x0600293C RID: 10556
		[DispId(47)]
		int RpcMaxCalls { [DispId(47)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(47)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001492 RID: 5266
		// (get) Token: 0x0600293D RID: 10557
		// (set) Token: 0x0600293E RID: 10558
		[DispId(48)]
		string VinesItemName { [DispId(48)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(48)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001493 RID: 5267
		// (get) Token: 0x0600293F RID: 10559
		// (set) Token: 0x06002940 RID: 10560
		[DispId(49)]
		string VinesGroupName { [DispId(49)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(49)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001494 RID: 5268
		// (get) Token: 0x06002941 RID: 10561
		// (set) Token: 0x06002942 RID: 10562
		[DispId(50)]
		string VinesOrgName { [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001495 RID: 5269
		// (get) Token: 0x06002943 RID: 10563
		// (set) Token: 0x06002944 RID: 10564
		[DispId(51)]
		int WSProxyPort { [DispId(51)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(51)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001496 RID: 5270
		// (get) Token: 0x06002945 RID: 10565
		// (set) Token: 0x06002946 RID: 10566
		[DispId(52)]
		string WSProxyAddress { [DispId(52)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(52)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001497 RID: 5271
		// (get) Token: 0x06002947 RID: 10567
		[DispId(53)]
		string SQLCurrentVersion { [DispId(53)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001498 RID: 5272
		// (get) Token: 0x06002948 RID: 10568
		[DispId(54)]
		bool SNMP { [DispId(54)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001499 RID: 5273
		// (get) Token: 0x06002949 RID: 10569
		// (set) Token: 0x0600294A RID: 10570
		[DispId(55)]
		string SNMPCurrentVersion { [DispId(55)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(55)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700149A RID: 5274
		// (get) Token: 0x0600294B RID: 10571
		[DispId(56)]
		bool SNMPExtensionAgents { [DispId(56)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700149B RID: 5275
		// (get) Token: 0x0600294C RID: 10572
		// (set) Token: 0x0600294D RID: 10573
		[DispId(57)]
		string SNMPExtensionAgentsData { [DispId(57)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(57)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x0600294E RID: 10574
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumFullTextLanguages();

		// Token: 0x1700149C RID: 5276
		// (get) Token: 0x0600294F RID: 10575
		// (set) Token: 0x06002950 RID: 10576
		[DispId(58)]
		string ViaVendor { [DispId(58)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(58)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700149D RID: 5277
		// (get) Token: 0x06002951 RID: 10577
		// (set) Token: 0x06002952 RID: 10578
		[DispId(59)]
		string ViaListenInfo { [DispId(59)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(59)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700149E RID: 5278
		// (get) Token: 0x06002953 RID: 10579
		[DispId(60)]
		string ViaRecognizedVendors { [DispId(60)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
