using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001E6 RID: 486
	[Guid("10021F16-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(4288)]
	[ComImport]
	public interface _Backup2 : _Backup
	{
		// Token: 0x170014F8 RID: 5368
		// (get) Token: 0x060029FA RID: 10746
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170014F9 RID: 5369
		// (get) Token: 0x060029FB RID: 10747
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170014FA RID: 5370
		// (get) Token: 0x060029FC RID: 10748
		// (set) Token: 0x060029FD RID: 10749
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014FB RID: 5371
		// (get) Token: 0x060029FE RID: 10750
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170014FC RID: 5372
		// (get) Token: 0x060029FF RID: 10751
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170014FD RID: 5373
		// (get) Token: 0x06002A00 RID: 10752
		// (set) Token: 0x06002A01 RID: 10753
		[DispId(9)]
		int PercentCompleteNotification { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014FE RID: 5374
		// (get) Token: 0x06002A02 RID: 10754
		// (set) Token: 0x06002A03 RID: 10755
		[DispId(10)]
		bool SkipTapeHeader { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014FF RID: 5375
		// (get) Token: 0x06002A04 RID: 10756
		// (set) Token: 0x06002A05 RID: 10757
		[DispId(11)]
		bool UnloadTapeAfter { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001500 RID: 5376
		// (get) Token: 0x06002A06 RID: 10758
		// (set) Token: 0x06002A07 RID: 10759
		[DispId(12)]
		string Database { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001501 RID: 5377
		// (get) Token: 0x06002A08 RID: 10760
		// (set) Token: 0x06002A09 RID: 10761
		[DispId(13)]
		string Files { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001502 RID: 5378
		// (get) Token: 0x06002A0A RID: 10762
		// (set) Token: 0x06002A0B RID: 10763
		[DispId(14)]
		string DatabaseFileGroups { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001503 RID: 5379
		// (get) Token: 0x06002A0C RID: 10764
		// (set) Token: 0x06002A0D RID: 10765
		[DispId(15)]
		string DatabaseFiles { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001504 RID: 5380
		// (get) Token: 0x06002A0E RID: 10766
		// (set) Token: 0x06002A0F RID: 10767
		[DispId(16)]
		SQLDMO_BACKUP_TYPE Action { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001505 RID: 5381
		// (get) Token: 0x06002A10 RID: 10768
		// (set) Token: 0x06002A11 RID: 10769
		[DispId(17)]
		string BackupSetName { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001506 RID: 5382
		// (get) Token: 0x06002A12 RID: 10770
		// (set) Token: 0x06002A13 RID: 10771
		[DispId(18)]
		string BackupSetDescription { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001507 RID: 5383
		// (get) Token: 0x06002A14 RID: 10772
		// (set) Token: 0x06002A15 RID: 10773
		[DispId(19)]
		bool Restart { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001508 RID: 5384
		// (get) Token: 0x06002A16 RID: 10774
		// (set) Token: 0x06002A17 RID: 10775
		[DispId(20)]
		SQLDMO_BACKUP_LOG_TYPE TruncateLog { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001509 RID: 5385
		// (get) Token: 0x06002A18 RID: 10776
		// (set) Token: 0x06002A19 RID: 10777
		[DispId(21)]
		int BlockSize { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700150A RID: 5386
		// (get) Token: 0x06002A1A RID: 10778
		// (set) Token: 0x06002A1B RID: 10779
		[DispId(22)]
		bool FormatMedia { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700150B RID: 5387
		// (get) Token: 0x06002A1C RID: 10780
		// (set) Token: 0x06002A1D RID: 10781
		[DispId(23)]
		string MediaName { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700150C RID: 5388
		// (get) Token: 0x06002A1E RID: 10782
		// (set) Token: 0x06002A1F RID: 10783
		[DispId(24)]
		string MediaDescription { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700150D RID: 5389
		// (get) Token: 0x06002A20 RID: 10784
		// (set) Token: 0x06002A21 RID: 10785
		[DispId(25)]
		string Devices { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700150E RID: 5390
		// (get) Token: 0x06002A22 RID: 10786
		// (set) Token: 0x06002A23 RID: 10787
		[DispId(26)]
		string Tapes { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700150F RID: 5391
		// (get) Token: 0x06002A24 RID: 10788
		// (set) Token: 0x06002A25 RID: 10789
		[DispId(27)]
		string Pipes { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001510 RID: 5392
		// (get) Token: 0x06002A26 RID: 10790
		// (set) Token: 0x06002A27 RID: 10791
		[DispId(28)]
		string ExpirationDate { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001511 RID: 5393
		// (get) Token: 0x06002A28 RID: 10792
		// (set) Token: 0x06002A29 RID: 10793
		[DispId(29)]
		bool Initialize { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001512 RID: 5394
		// (get) Token: 0x06002A2A RID: 10794
		// (set) Token: 0x06002A2B RID: 10795
		[DispId(30)]
		int RetainDays { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002A2C RID: 10796
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Abort();

		// Token: 0x06002A2D RID: 10797
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SQLBackup([MarshalAs(UnmanagedType.Interface)] [In] _SQLServer ServerObject);

		// Token: 0x06002A2E RID: 10798
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GenerateSQL();

		// Token: 0x17001513 RID: 5395
		// (get) Token: 0x06002A2F RID: 10799
		// (set) Token: 0x06002A30 RID: 10800
		[DispId(31)]
		string Password { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001514 RID: 5396
		// (get) Token: 0x06002A31 RID: 10801
		// (set) Token: 0x06002A32 RID: 10802
		[DispId(32)]
		string MediaPassword { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001515 RID: 5397
		// (get) Token: 0x06002A33 RID: 10803
		// (set) Token: 0x06002A34 RID: 10804
		[DispId(33)]
		bool NoRewind { [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
