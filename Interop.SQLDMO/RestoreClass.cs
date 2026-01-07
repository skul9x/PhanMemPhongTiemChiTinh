using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x0200013F RID: 319
	[ComSourceInterfaces("SQLDMO.RestoreSink\0\0")]
	[ClassInterface(0)]
	[Guid("10023200-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(2)]
	[ComImport]
	public class RestoreClass : _Restore, Restore, RestoreSink_Event, _Restore2
	{
		// Token: 0x060014D3 RID: 5331
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern RestoreClass();

		// Token: 0x17000A78 RID: 2680
		// (get) Token: 0x060014D4 RID: 5332
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A79 RID: 2681
		// (get) Token: 0x060014D5 RID: 5333
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A7A RID: 2682
		// (get) Token: 0x060014D6 RID: 5334
		// (set) Token: 0x060014D7 RID: 5335
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A7B RID: 2683
		// (get) Token: 0x060014D8 RID: 5336
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A7C RID: 2684
		// (get) Token: 0x060014D9 RID: 5337
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A7D RID: 2685
		// (get) Token: 0x060014DA RID: 5338
		// (set) Token: 0x060014DB RID: 5339
		[DispId(9)]
		public virtual extern int PercentCompleteNotification { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A7E RID: 2686
		// (get) Token: 0x060014DC RID: 5340
		// (set) Token: 0x060014DD RID: 5341
		[DispId(10)]
		public virtual extern bool UnloadTapeAfter { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A7F RID: 2687
		// (get) Token: 0x060014DE RID: 5342
		// (set) Token: 0x060014DF RID: 5343
		[DispId(11)]
		public virtual extern string Database { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A80 RID: 2688
		// (get) Token: 0x060014E0 RID: 5344
		// (set) Token: 0x060014E1 RID: 5345
		[DispId(12)]
		public virtual extern string Devices { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A81 RID: 2689
		// (get) Token: 0x060014E2 RID: 5346
		// (set) Token: 0x060014E3 RID: 5347
		[DispId(13)]
		public virtual extern string Files { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A82 RID: 2690
		// (get) Token: 0x060014E4 RID: 5348
		// (set) Token: 0x060014E5 RID: 5349
		[DispId(14)]
		public virtual extern string Tapes { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A83 RID: 2691
		// (get) Token: 0x060014E6 RID: 5350
		// (set) Token: 0x060014E7 RID: 5351
		[DispId(15)]
		public virtual extern string Pipes { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A84 RID: 2692
		// (get) Token: 0x060014E8 RID: 5352
		// (set) Token: 0x060014E9 RID: 5353
		[DispId(16)]
		public virtual extern string DatabaseFileGroups { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A85 RID: 2693
		// (get) Token: 0x060014EA RID: 5354
		// (set) Token: 0x060014EB RID: 5355
		[DispId(17)]
		public virtual extern string DatabaseFiles { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A86 RID: 2694
		// (get) Token: 0x060014EC RID: 5356
		// (set) Token: 0x060014ED RID: 5357
		[DispId(18)]
		public virtual extern SQLDMO_RESTORE_TYPE Action { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A87 RID: 2695
		// (get) Token: 0x060014EE RID: 5358
		// (set) Token: 0x060014EF RID: 5359
		[DispId(19)]
		public virtual extern string BackupSetName { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A88 RID: 2696
		// (get) Token: 0x060014F0 RID: 5360
		// (set) Token: 0x060014F1 RID: 5361
		[DispId(20)]
		public virtual extern string RelocateFiles { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A89 RID: 2697
		// (get) Token: 0x060014F2 RID: 5362
		// (set) Token: 0x060014F3 RID: 5363
		[DispId(21)]
		public virtual extern bool ReplaceDatabase { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A8A RID: 2698
		// (get) Token: 0x060014F4 RID: 5364
		// (set) Token: 0x060014F5 RID: 5365
		[DispId(22)]
		public virtual extern bool LastRestore { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A8B RID: 2699
		// (get) Token: 0x060014F6 RID: 5366
		// (set) Token: 0x060014F7 RID: 5367
		[DispId(23)]
		public virtual extern bool Restart { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A8C RID: 2700
		// (get) Token: 0x060014F8 RID: 5368
		// (set) Token: 0x060014F9 RID: 5369
		[DispId(24)]
		public virtual extern string MediaName { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A8D RID: 2701
		// (get) Token: 0x060014FA RID: 5370
		// (set) Token: 0x060014FB RID: 5371
		[DispId(25)]
		public virtual extern bool LoadHistory { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A8E RID: 2702
		// (get) Token: 0x060014FC RID: 5372
		// (set) Token: 0x060014FD RID: 5373
		[DispId(26)]
		public virtual extern int FileNumber { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A8F RID: 2703
		// (get) Token: 0x060014FE RID: 5374
		// (set) Token: 0x060014FF RID: 5375
		[DispId(27)]
		public virtual extern string ToPointInTime { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A90 RID: 2704
		// (get) Token: 0x06001500 RID: 5376
		// (set) Token: 0x06001501 RID: 5377
		[DispId(28)]
		public virtual extern string StandbyFiles { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06001502 RID: 5378
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Abort();

		// Token: 0x06001503 RID: 5379
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SQLRestore([MarshalAs(UnmanagedType.Interface)] [In] _SQLServer ServerObject);

		// Token: 0x06001504 RID: 5380
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SQLVerify([MarshalAs(UnmanagedType.Interface)] [In] _SQLServer ServerObject);

		// Token: 0x06001505 RID: 5381
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string GenerateSQL();

		// Token: 0x06001506 RID: 5382
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults ReadBackupHeader([MarshalAs(UnmanagedType.Interface)] [In] _SQLServer ServerObject);

		// Token: 0x06001507 RID: 5383
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults ReadFileList([MarshalAs(UnmanagedType.Interface)] [In] _SQLServer ServerObject);

		// Token: 0x06001508 RID: 5384
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults ReadMediaHeader([MarshalAs(UnmanagedType.Interface)] [In] _SQLServer ServerObject);

		// Token: 0x17000A91 RID: 2705
		// (get) Token: 0x06001509 RID: 5385
		public virtual extern Application _Restore2_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A92 RID: 2706
		// (get) Token: 0x0600150A RID: 5386
		public virtual extern _IVSQLDMOStdObject _Restore2_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A93 RID: 2707
		// (get) Token: 0x0600150B RID: 5387
		// (set) Token: 0x0600150C RID: 5388
		public virtual extern int _Restore2_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A94 RID: 2708
		// (get) Token: 0x0600150D RID: 5389
		public virtual extern SQLDMO_OBJECT_TYPE _Restore2_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A95 RID: 2709
		// (get) Token: 0x0600150E RID: 5390
		public virtual extern Properties _Restore2_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A96 RID: 2710
		// (get) Token: 0x0600150F RID: 5391
		// (set) Token: 0x06001510 RID: 5392
		public virtual extern int _Restore2_PercentCompleteNotification { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A97 RID: 2711
		// (get) Token: 0x06001511 RID: 5393
		// (set) Token: 0x06001512 RID: 5394
		public virtual extern bool _Restore2_UnloadTapeAfter { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A98 RID: 2712
		// (get) Token: 0x06001513 RID: 5395
		// (set) Token: 0x06001514 RID: 5396
		public virtual extern string _Restore2_Database { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A99 RID: 2713
		// (get) Token: 0x06001515 RID: 5397
		// (set) Token: 0x06001516 RID: 5398
		public virtual extern string _Restore2_Devices { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A9A RID: 2714
		// (get) Token: 0x06001517 RID: 5399
		// (set) Token: 0x06001518 RID: 5400
		public virtual extern string _Restore2_Files { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A9B RID: 2715
		// (get) Token: 0x06001519 RID: 5401
		// (set) Token: 0x0600151A RID: 5402
		public virtual extern string _Restore2_Tapes { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A9C RID: 2716
		// (get) Token: 0x0600151B RID: 5403
		// (set) Token: 0x0600151C RID: 5404
		public virtual extern string _Restore2_Pipes { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A9D RID: 2717
		// (get) Token: 0x0600151D RID: 5405
		// (set) Token: 0x0600151E RID: 5406
		public virtual extern string _Restore2_DatabaseFileGroups { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A9E RID: 2718
		// (get) Token: 0x0600151F RID: 5407
		// (set) Token: 0x06001520 RID: 5408
		public virtual extern string _Restore2_DatabaseFiles { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A9F RID: 2719
		// (get) Token: 0x06001521 RID: 5409
		// (set) Token: 0x06001522 RID: 5410
		public virtual extern SQLDMO_RESTORE_TYPE _Restore2_Action { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AA0 RID: 2720
		// (get) Token: 0x06001523 RID: 5411
		// (set) Token: 0x06001524 RID: 5412
		public virtual extern string _Restore2_BackupSetName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000AA1 RID: 2721
		// (get) Token: 0x06001525 RID: 5413
		// (set) Token: 0x06001526 RID: 5414
		public virtual extern string _Restore2_RelocateFiles { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000AA2 RID: 2722
		// (get) Token: 0x06001527 RID: 5415
		// (set) Token: 0x06001528 RID: 5416
		public virtual extern bool _Restore2_ReplaceDatabase { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AA3 RID: 2723
		// (get) Token: 0x06001529 RID: 5417
		// (set) Token: 0x0600152A RID: 5418
		public virtual extern bool _Restore2_LastRestore { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AA4 RID: 2724
		// (get) Token: 0x0600152B RID: 5419
		// (set) Token: 0x0600152C RID: 5420
		public virtual extern bool _Restore2_Restart { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AA5 RID: 2725
		// (get) Token: 0x0600152D RID: 5421
		// (set) Token: 0x0600152E RID: 5422
		public virtual extern string _Restore2_MediaName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000AA6 RID: 2726
		// (get) Token: 0x0600152F RID: 5423
		// (set) Token: 0x06001530 RID: 5424
		public virtual extern bool _Restore2_LoadHistory { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AA7 RID: 2727
		// (get) Token: 0x06001531 RID: 5425
		// (set) Token: 0x06001532 RID: 5426
		public virtual extern int _Restore2_FileNumber { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AA8 RID: 2728
		// (get) Token: 0x06001533 RID: 5427
		// (set) Token: 0x06001534 RID: 5428
		public virtual extern string _Restore2_ToPointInTime { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000AA9 RID: 2729
		// (get) Token: 0x06001535 RID: 5429
		// (set) Token: 0x06001536 RID: 5430
		public virtual extern string _Restore2_StandbyFiles { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06001537 RID: 5431
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Restore2_Abort();

		// Token: 0x06001538 RID: 5432
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Restore2_SQLRestore([MarshalAs(UnmanagedType.Interface)] [In] _SQLServer ServerObject);

		// Token: 0x06001539 RID: 5433
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Restore2_SQLVerify([MarshalAs(UnmanagedType.Interface)] [In] _SQLServer ServerObject);

		// Token: 0x0600153A RID: 5434
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Restore2_GenerateSQL();

		// Token: 0x0600153B RID: 5435
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _Restore2_ReadBackupHeader([MarshalAs(UnmanagedType.Interface)] [In] _SQLServer ServerObject);

		// Token: 0x0600153C RID: 5436
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _Restore2_ReadFileList([MarshalAs(UnmanagedType.Interface)] [In] _SQLServer ServerObject);

		// Token: 0x0600153D RID: 5437
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _Restore2_ReadMediaHeader([MarshalAs(UnmanagedType.Interface)] [In] _SQLServer ServerObject);

		// Token: 0x17000AAA RID: 2730
		// (get) Token: 0x0600153E RID: 5438
		// (set) Token: 0x0600153F RID: 5439
		public virtual extern string Password { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000AAB RID: 2731
		// (get) Token: 0x06001540 RID: 5440
		// (set) Token: 0x06001541 RID: 5441
		public virtual extern string MediaPassword { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000AAC RID: 2732
		// (get) Token: 0x06001542 RID: 5442
		// (set) Token: 0x06001543 RID: 5443
		public virtual extern bool KeepReplication { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AAD RID: 2733
		// (get) Token: 0x06001544 RID: 5444
		// (set) Token: 0x06001545 RID: 5445
		public virtual extern bool NoRewind { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x14000017 RID: 23
		// (add) Token: 0x06001546 RID: 5446
		// (remove) Token: 0x06001547 RID: 5447
		public virtual extern event RestoreSink_PercentCompleteEventHandler PercentComplete;

		// Token: 0x14000018 RID: 24
		// (add) Token: 0x06001548 RID: 5448
		// (remove) Token: 0x06001549 RID: 5449
		public virtual extern event RestoreSink_NextMediaEventHandler NextMedia;

		// Token: 0x14000019 RID: 25
		// (add) Token: 0x0600154A RID: 5450
		// (remove) Token: 0x0600154B RID: 5451
		public virtual extern event RestoreSink_CompleteEventHandler Complete;
	}
}
