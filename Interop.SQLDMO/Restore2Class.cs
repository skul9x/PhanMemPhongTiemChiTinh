using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001F9 RID: 505
	[ComSourceInterfaces("SQLDMO.RestoreSink\0\0")]
	[Guid("100232C1-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(2)]
	[ClassInterface(0)]
	[ComImport]
	public class Restore2Class : _Restore2, Restore2, RestoreSink_Event, _Restore
	{
		// Token: 0x06002C34 RID: 11316
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern Restore2Class();

		// Token: 0x17001609 RID: 5641
		// (get) Token: 0x06002C35 RID: 11317
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700160A RID: 5642
		// (get) Token: 0x06002C36 RID: 11318
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700160B RID: 5643
		// (get) Token: 0x06002C37 RID: 11319
		// (set) Token: 0x06002C38 RID: 11320
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700160C RID: 5644
		// (get) Token: 0x06002C39 RID: 11321
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700160D RID: 5645
		// (get) Token: 0x06002C3A RID: 11322
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700160E RID: 5646
		// (get) Token: 0x06002C3B RID: 11323
		// (set) Token: 0x06002C3C RID: 11324
		[DispId(9)]
		public virtual extern int PercentCompleteNotification { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700160F RID: 5647
		// (get) Token: 0x06002C3D RID: 11325
		// (set) Token: 0x06002C3E RID: 11326
		[DispId(10)]
		public virtual extern bool UnloadTapeAfter { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001610 RID: 5648
		// (get) Token: 0x06002C3F RID: 11327
		// (set) Token: 0x06002C40 RID: 11328
		[DispId(11)]
		public virtual extern string Database { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001611 RID: 5649
		// (get) Token: 0x06002C41 RID: 11329
		// (set) Token: 0x06002C42 RID: 11330
		[DispId(12)]
		public virtual extern string Devices { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001612 RID: 5650
		// (get) Token: 0x06002C43 RID: 11331
		// (set) Token: 0x06002C44 RID: 11332
		[DispId(13)]
		public virtual extern string Files { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001613 RID: 5651
		// (get) Token: 0x06002C45 RID: 11333
		// (set) Token: 0x06002C46 RID: 11334
		[DispId(14)]
		public virtual extern string Tapes { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001614 RID: 5652
		// (get) Token: 0x06002C47 RID: 11335
		// (set) Token: 0x06002C48 RID: 11336
		[DispId(15)]
		public virtual extern string Pipes { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001615 RID: 5653
		// (get) Token: 0x06002C49 RID: 11337
		// (set) Token: 0x06002C4A RID: 11338
		[DispId(16)]
		public virtual extern string DatabaseFileGroups { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001616 RID: 5654
		// (get) Token: 0x06002C4B RID: 11339
		// (set) Token: 0x06002C4C RID: 11340
		[DispId(17)]
		public virtual extern string DatabaseFiles { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001617 RID: 5655
		// (get) Token: 0x06002C4D RID: 11341
		// (set) Token: 0x06002C4E RID: 11342
		[DispId(18)]
		public virtual extern SQLDMO_RESTORE_TYPE Action { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001618 RID: 5656
		// (get) Token: 0x06002C4F RID: 11343
		// (set) Token: 0x06002C50 RID: 11344
		[DispId(19)]
		public virtual extern string BackupSetName { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001619 RID: 5657
		// (get) Token: 0x06002C51 RID: 11345
		// (set) Token: 0x06002C52 RID: 11346
		[DispId(20)]
		public virtual extern string RelocateFiles { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700161A RID: 5658
		// (get) Token: 0x06002C53 RID: 11347
		// (set) Token: 0x06002C54 RID: 11348
		[DispId(21)]
		public virtual extern bool ReplaceDatabase { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700161B RID: 5659
		// (get) Token: 0x06002C55 RID: 11349
		// (set) Token: 0x06002C56 RID: 11350
		[DispId(22)]
		public virtual extern bool LastRestore { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700161C RID: 5660
		// (get) Token: 0x06002C57 RID: 11351
		// (set) Token: 0x06002C58 RID: 11352
		[DispId(23)]
		public virtual extern bool Restart { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700161D RID: 5661
		// (get) Token: 0x06002C59 RID: 11353
		// (set) Token: 0x06002C5A RID: 11354
		[DispId(24)]
		public virtual extern string MediaName { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700161E RID: 5662
		// (get) Token: 0x06002C5B RID: 11355
		// (set) Token: 0x06002C5C RID: 11356
		[DispId(25)]
		public virtual extern bool LoadHistory { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700161F RID: 5663
		// (get) Token: 0x06002C5D RID: 11357
		// (set) Token: 0x06002C5E RID: 11358
		[DispId(26)]
		public virtual extern int FileNumber { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001620 RID: 5664
		// (get) Token: 0x06002C5F RID: 11359
		// (set) Token: 0x06002C60 RID: 11360
		[DispId(27)]
		public virtual extern string ToPointInTime { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001621 RID: 5665
		// (get) Token: 0x06002C61 RID: 11361
		// (set) Token: 0x06002C62 RID: 11362
		[DispId(28)]
		public virtual extern string StandbyFiles { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06002C63 RID: 11363
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Abort();

		// Token: 0x06002C64 RID: 11364
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SQLRestore([MarshalAs(UnmanagedType.Interface)] [In] _SQLServer ServerObject);

		// Token: 0x06002C65 RID: 11365
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SQLVerify([MarshalAs(UnmanagedType.Interface)] [In] _SQLServer ServerObject);

		// Token: 0x06002C66 RID: 11366
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string GenerateSQL();

		// Token: 0x06002C67 RID: 11367
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults ReadBackupHeader([MarshalAs(UnmanagedType.Interface)] [In] _SQLServer ServerObject);

		// Token: 0x06002C68 RID: 11368
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults ReadFileList([MarshalAs(UnmanagedType.Interface)] [In] _SQLServer ServerObject);

		// Token: 0x06002C69 RID: 11369
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults ReadMediaHeader([MarshalAs(UnmanagedType.Interface)] [In] _SQLServer ServerObject);

		// Token: 0x17001622 RID: 5666
		// (get) Token: 0x06002C6A RID: 11370
		// (set) Token: 0x06002C6B RID: 11371
		[DispId(29)]
		public virtual extern string Password { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001623 RID: 5667
		// (get) Token: 0x06002C6C RID: 11372
		// (set) Token: 0x06002C6D RID: 11373
		[DispId(30)]
		public virtual extern string MediaPassword { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001624 RID: 5668
		// (get) Token: 0x06002C6E RID: 11374
		// (set) Token: 0x06002C6F RID: 11375
		[DispId(31)]
		public virtual extern bool KeepReplication { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001625 RID: 5669
		// (get) Token: 0x06002C70 RID: 11376
		// (set) Token: 0x06002C71 RID: 11377
		[DispId(32)]
		public virtual extern bool NoRewind { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001626 RID: 5670
		// (get) Token: 0x06002C72 RID: 11378
		public virtual extern Application _Restore_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001627 RID: 5671
		// (get) Token: 0x06002C73 RID: 11379
		public virtual extern _IVSQLDMOStdObject _Restore_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001628 RID: 5672
		// (get) Token: 0x06002C74 RID: 11380
		// (set) Token: 0x06002C75 RID: 11381
		public virtual extern int _Restore_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001629 RID: 5673
		// (get) Token: 0x06002C76 RID: 11382
		public virtual extern SQLDMO_OBJECT_TYPE _Restore_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700162A RID: 5674
		// (get) Token: 0x06002C77 RID: 11383
		public virtual extern Properties _Restore_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700162B RID: 5675
		// (get) Token: 0x06002C78 RID: 11384
		// (set) Token: 0x06002C79 RID: 11385
		public virtual extern int _Restore_PercentCompleteNotification { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700162C RID: 5676
		// (get) Token: 0x06002C7A RID: 11386
		// (set) Token: 0x06002C7B RID: 11387
		public virtual extern bool _Restore_UnloadTapeAfter { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700162D RID: 5677
		// (get) Token: 0x06002C7C RID: 11388
		// (set) Token: 0x06002C7D RID: 11389
		public virtual extern string _Restore_Database { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700162E RID: 5678
		// (get) Token: 0x06002C7E RID: 11390
		// (set) Token: 0x06002C7F RID: 11391
		public virtual extern string _Restore_Devices { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700162F RID: 5679
		// (get) Token: 0x06002C80 RID: 11392
		// (set) Token: 0x06002C81 RID: 11393
		public virtual extern string _Restore_Files { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001630 RID: 5680
		// (get) Token: 0x06002C82 RID: 11394
		// (set) Token: 0x06002C83 RID: 11395
		public virtual extern string _Restore_Tapes { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001631 RID: 5681
		// (get) Token: 0x06002C84 RID: 11396
		// (set) Token: 0x06002C85 RID: 11397
		public virtual extern string _Restore_Pipes { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001632 RID: 5682
		// (get) Token: 0x06002C86 RID: 11398
		// (set) Token: 0x06002C87 RID: 11399
		public virtual extern string _Restore_DatabaseFileGroups { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001633 RID: 5683
		// (get) Token: 0x06002C88 RID: 11400
		// (set) Token: 0x06002C89 RID: 11401
		public virtual extern string _Restore_DatabaseFiles { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001634 RID: 5684
		// (get) Token: 0x06002C8A RID: 11402
		// (set) Token: 0x06002C8B RID: 11403
		public virtual extern SQLDMO_RESTORE_TYPE _Restore_Action { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001635 RID: 5685
		// (get) Token: 0x06002C8C RID: 11404
		// (set) Token: 0x06002C8D RID: 11405
		public virtual extern string _Restore_BackupSetName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001636 RID: 5686
		// (get) Token: 0x06002C8E RID: 11406
		// (set) Token: 0x06002C8F RID: 11407
		public virtual extern string _Restore_RelocateFiles { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001637 RID: 5687
		// (get) Token: 0x06002C90 RID: 11408
		// (set) Token: 0x06002C91 RID: 11409
		public virtual extern bool _Restore_ReplaceDatabase { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001638 RID: 5688
		// (get) Token: 0x06002C92 RID: 11410
		// (set) Token: 0x06002C93 RID: 11411
		public virtual extern bool _Restore_LastRestore { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001639 RID: 5689
		// (get) Token: 0x06002C94 RID: 11412
		// (set) Token: 0x06002C95 RID: 11413
		public virtual extern bool _Restore_Restart { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700163A RID: 5690
		// (get) Token: 0x06002C96 RID: 11414
		// (set) Token: 0x06002C97 RID: 11415
		public virtual extern string _Restore_MediaName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700163B RID: 5691
		// (get) Token: 0x06002C98 RID: 11416
		// (set) Token: 0x06002C99 RID: 11417
		public virtual extern bool _Restore_LoadHistory { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700163C RID: 5692
		// (get) Token: 0x06002C9A RID: 11418
		// (set) Token: 0x06002C9B RID: 11419
		public virtual extern int _Restore_FileNumber { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700163D RID: 5693
		// (get) Token: 0x06002C9C RID: 11420
		// (set) Token: 0x06002C9D RID: 11421
		public virtual extern string _Restore_ToPointInTime { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700163E RID: 5694
		// (get) Token: 0x06002C9E RID: 11422
		// (set) Token: 0x06002C9F RID: 11423
		public virtual extern string _Restore_StandbyFiles { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06002CA0 RID: 11424
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Restore_Abort();

		// Token: 0x06002CA1 RID: 11425
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Restore_SQLRestore([MarshalAs(UnmanagedType.Interface)] [In] _SQLServer ServerObject);

		// Token: 0x06002CA2 RID: 11426
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Restore_SQLVerify([MarshalAs(UnmanagedType.Interface)] [In] _SQLServer ServerObject);

		// Token: 0x06002CA3 RID: 11427
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Restore_GenerateSQL();

		// Token: 0x06002CA4 RID: 11428
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _Restore_ReadBackupHeader([MarshalAs(UnmanagedType.Interface)] [In] _SQLServer ServerObject);

		// Token: 0x06002CA5 RID: 11429
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _Restore_ReadFileList([MarshalAs(UnmanagedType.Interface)] [In] _SQLServer ServerObject);

		// Token: 0x06002CA6 RID: 11430
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _Restore_ReadMediaHeader([MarshalAs(UnmanagedType.Interface)] [In] _SQLServer ServerObject);

		// Token: 0x14000035 RID: 53
		// (add) Token: 0x06002CA7 RID: 11431
		// (remove) Token: 0x06002CA8 RID: 11432
		public virtual extern event RestoreSink_PercentCompleteEventHandler PercentComplete;

		// Token: 0x14000036 RID: 54
		// (add) Token: 0x06002CA9 RID: 11433
		// (remove) Token: 0x06002CAA RID: 11434
		public virtual extern event RestoreSink_NextMediaEventHandler NextMedia;

		// Token: 0x14000037 RID: 55
		// (add) Token: 0x06002CAB RID: 11435
		// (remove) Token: 0x06002CAC RID: 11436
		public virtual extern event RestoreSink_CompleteEventHandler Complete;
	}
}
