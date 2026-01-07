using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000146 RID: 326
	[TypeLibType(4288)]
	[Guid("10023213-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface _Restore2 : _Restore
	{
		// Token: 0x17000AC7 RID: 2759
		// (get) Token: 0x0600158D RID: 5517
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AC8 RID: 2760
		// (get) Token: 0x0600158E RID: 5518
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AC9 RID: 2761
		// (get) Token: 0x0600158F RID: 5519
		// (set) Token: 0x06001590 RID: 5520
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000ACA RID: 2762
		// (get) Token: 0x06001591 RID: 5521
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000ACB RID: 2763
		// (get) Token: 0x06001592 RID: 5522
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000ACC RID: 2764
		// (get) Token: 0x06001593 RID: 5523
		// (set) Token: 0x06001594 RID: 5524
		[DispId(9)]
		int PercentCompleteNotification { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000ACD RID: 2765
		// (get) Token: 0x06001595 RID: 5525
		// (set) Token: 0x06001596 RID: 5526
		[DispId(10)]
		bool UnloadTapeAfter { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000ACE RID: 2766
		// (get) Token: 0x06001597 RID: 5527
		// (set) Token: 0x06001598 RID: 5528
		[DispId(11)]
		string Database { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000ACF RID: 2767
		// (get) Token: 0x06001599 RID: 5529
		// (set) Token: 0x0600159A RID: 5530
		[DispId(12)]
		string Devices { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000AD0 RID: 2768
		// (get) Token: 0x0600159B RID: 5531
		// (set) Token: 0x0600159C RID: 5532
		[DispId(13)]
		string Files { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000AD1 RID: 2769
		// (get) Token: 0x0600159D RID: 5533
		// (set) Token: 0x0600159E RID: 5534
		[DispId(14)]
		string Tapes { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000AD2 RID: 2770
		// (get) Token: 0x0600159F RID: 5535
		// (set) Token: 0x060015A0 RID: 5536
		[DispId(15)]
		string Pipes { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000AD3 RID: 2771
		// (get) Token: 0x060015A1 RID: 5537
		// (set) Token: 0x060015A2 RID: 5538
		[DispId(16)]
		string DatabaseFileGroups { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000AD4 RID: 2772
		// (get) Token: 0x060015A3 RID: 5539
		// (set) Token: 0x060015A4 RID: 5540
		[DispId(17)]
		string DatabaseFiles { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000AD5 RID: 2773
		// (get) Token: 0x060015A5 RID: 5541
		// (set) Token: 0x060015A6 RID: 5542
		[DispId(18)]
		SQLDMO_RESTORE_TYPE Action { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AD6 RID: 2774
		// (get) Token: 0x060015A7 RID: 5543
		// (set) Token: 0x060015A8 RID: 5544
		[DispId(19)]
		string BackupSetName { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000AD7 RID: 2775
		// (get) Token: 0x060015A9 RID: 5545
		// (set) Token: 0x060015AA RID: 5546
		[DispId(20)]
		string RelocateFiles { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000AD8 RID: 2776
		// (get) Token: 0x060015AB RID: 5547
		// (set) Token: 0x060015AC RID: 5548
		[DispId(21)]
		bool ReplaceDatabase { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AD9 RID: 2777
		// (get) Token: 0x060015AD RID: 5549
		// (set) Token: 0x060015AE RID: 5550
		[DispId(22)]
		bool LastRestore { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000ADA RID: 2778
		// (get) Token: 0x060015AF RID: 5551
		// (set) Token: 0x060015B0 RID: 5552
		[DispId(23)]
		bool Restart { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000ADB RID: 2779
		// (get) Token: 0x060015B1 RID: 5553
		// (set) Token: 0x060015B2 RID: 5554
		[DispId(24)]
		string MediaName { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000ADC RID: 2780
		// (get) Token: 0x060015B3 RID: 5555
		// (set) Token: 0x060015B4 RID: 5556
		[DispId(25)]
		bool LoadHistory { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000ADD RID: 2781
		// (get) Token: 0x060015B5 RID: 5557
		// (set) Token: 0x060015B6 RID: 5558
		[DispId(26)]
		int FileNumber { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000ADE RID: 2782
		// (get) Token: 0x060015B7 RID: 5559
		// (set) Token: 0x060015B8 RID: 5560
		[DispId(27)]
		string ToPointInTime { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000ADF RID: 2783
		// (get) Token: 0x060015B9 RID: 5561
		// (set) Token: 0x060015BA RID: 5562
		[DispId(28)]
		string StandbyFiles { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060015BB RID: 5563
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Abort();

		// Token: 0x060015BC RID: 5564
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SQLRestore([MarshalAs(UnmanagedType.Interface)] [In] _SQLServer ServerObject);

		// Token: 0x060015BD RID: 5565
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SQLVerify([MarshalAs(UnmanagedType.Interface)] [In] _SQLServer ServerObject);

		// Token: 0x060015BE RID: 5566
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GenerateSQL();

		// Token: 0x060015BF RID: 5567
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults ReadBackupHeader([MarshalAs(UnmanagedType.Interface)] [In] _SQLServer ServerObject);

		// Token: 0x060015C0 RID: 5568
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults ReadFileList([MarshalAs(UnmanagedType.Interface)] [In] _SQLServer ServerObject);

		// Token: 0x060015C1 RID: 5569
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults ReadMediaHeader([MarshalAs(UnmanagedType.Interface)] [In] _SQLServer ServerObject);

		// Token: 0x17000AE0 RID: 2784
		// (get) Token: 0x060015C2 RID: 5570
		// (set) Token: 0x060015C3 RID: 5571
		[DispId(29)]
		string Password { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000AE1 RID: 2785
		// (get) Token: 0x060015C4 RID: 5572
		// (set) Token: 0x060015C5 RID: 5573
		[DispId(30)]
		string MediaPassword { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000AE2 RID: 2786
		// (get) Token: 0x060015C6 RID: 5574
		// (set) Token: 0x060015C7 RID: 5575
		[DispId(31)]
		bool KeepReplication { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AE3 RID: 2787
		// (get) Token: 0x060015C8 RID: 5576
		// (set) Token: 0x060015C9 RID: 5577
		[DispId(32)]
		bool NoRewind { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
