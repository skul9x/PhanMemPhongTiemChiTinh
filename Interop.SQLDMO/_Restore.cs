using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000145 RID: 325
	[TypeLibType(4288)]
	[Guid("10023203-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface _Restore : _IVSQLDMOStdObject
	{
		// Token: 0x17000AAE RID: 2734
		// (get) Token: 0x06001558 RID: 5464
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AAF RID: 2735
		// (get) Token: 0x06001559 RID: 5465
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AB0 RID: 2736
		// (get) Token: 0x0600155A RID: 5466
		// (set) Token: 0x0600155B RID: 5467
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AB1 RID: 2737
		// (get) Token: 0x0600155C RID: 5468
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000AB2 RID: 2738
		// (get) Token: 0x0600155D RID: 5469
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AB3 RID: 2739
		// (get) Token: 0x0600155E RID: 5470
		// (set) Token: 0x0600155F RID: 5471
		[DispId(9)]
		int PercentCompleteNotification { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AB4 RID: 2740
		// (get) Token: 0x06001560 RID: 5472
		// (set) Token: 0x06001561 RID: 5473
		[DispId(10)]
		bool UnloadTapeAfter { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AB5 RID: 2741
		// (get) Token: 0x06001562 RID: 5474
		// (set) Token: 0x06001563 RID: 5475
		[DispId(11)]
		string Database { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000AB6 RID: 2742
		// (get) Token: 0x06001564 RID: 5476
		// (set) Token: 0x06001565 RID: 5477
		[DispId(12)]
		string Devices { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000AB7 RID: 2743
		// (get) Token: 0x06001566 RID: 5478
		// (set) Token: 0x06001567 RID: 5479
		[DispId(13)]
		string Files { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000AB8 RID: 2744
		// (get) Token: 0x06001568 RID: 5480
		// (set) Token: 0x06001569 RID: 5481
		[DispId(14)]
		string Tapes { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000AB9 RID: 2745
		// (get) Token: 0x0600156A RID: 5482
		// (set) Token: 0x0600156B RID: 5483
		[DispId(15)]
		string Pipes { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000ABA RID: 2746
		// (get) Token: 0x0600156C RID: 5484
		// (set) Token: 0x0600156D RID: 5485
		[DispId(16)]
		string DatabaseFileGroups { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000ABB RID: 2747
		// (get) Token: 0x0600156E RID: 5486
		// (set) Token: 0x0600156F RID: 5487
		[DispId(17)]
		string DatabaseFiles { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000ABC RID: 2748
		// (get) Token: 0x06001570 RID: 5488
		// (set) Token: 0x06001571 RID: 5489
		[DispId(18)]
		SQLDMO_RESTORE_TYPE Action { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000ABD RID: 2749
		// (get) Token: 0x06001572 RID: 5490
		// (set) Token: 0x06001573 RID: 5491
		[DispId(19)]
		string BackupSetName { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000ABE RID: 2750
		// (get) Token: 0x06001574 RID: 5492
		// (set) Token: 0x06001575 RID: 5493
		[DispId(20)]
		string RelocateFiles { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000ABF RID: 2751
		// (get) Token: 0x06001576 RID: 5494
		// (set) Token: 0x06001577 RID: 5495
		[DispId(21)]
		bool ReplaceDatabase { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AC0 RID: 2752
		// (get) Token: 0x06001578 RID: 5496
		// (set) Token: 0x06001579 RID: 5497
		[DispId(22)]
		bool LastRestore { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AC1 RID: 2753
		// (get) Token: 0x0600157A RID: 5498
		// (set) Token: 0x0600157B RID: 5499
		[DispId(23)]
		bool Restart { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AC2 RID: 2754
		// (get) Token: 0x0600157C RID: 5500
		// (set) Token: 0x0600157D RID: 5501
		[DispId(24)]
		string MediaName { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000AC3 RID: 2755
		// (get) Token: 0x0600157E RID: 5502
		// (set) Token: 0x0600157F RID: 5503
		[DispId(25)]
		bool LoadHistory { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AC4 RID: 2756
		// (get) Token: 0x06001580 RID: 5504
		// (set) Token: 0x06001581 RID: 5505
		[DispId(26)]
		int FileNumber { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AC5 RID: 2757
		// (get) Token: 0x06001582 RID: 5506
		// (set) Token: 0x06001583 RID: 5507
		[DispId(27)]
		string ToPointInTime { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000AC6 RID: 2758
		// (get) Token: 0x06001584 RID: 5508
		// (set) Token: 0x06001585 RID: 5509
		[DispId(28)]
		string StandbyFiles { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06001586 RID: 5510
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Abort();

		// Token: 0x06001587 RID: 5511
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SQLRestore([MarshalAs(UnmanagedType.Interface)] [In] _SQLServer ServerObject);

		// Token: 0x06001588 RID: 5512
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SQLVerify([MarshalAs(UnmanagedType.Interface)] [In] _SQLServer ServerObject);

		// Token: 0x06001589 RID: 5513
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GenerateSQL();

		// Token: 0x0600158A RID: 5514
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults ReadBackupHeader([MarshalAs(UnmanagedType.Interface)] [In] _SQLServer ServerObject);

		// Token: 0x0600158B RID: 5515
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults ReadFileList([MarshalAs(UnmanagedType.Interface)] [In] _SQLServer ServerObject);

		// Token: 0x0600158C RID: 5516
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults ReadMediaHeader([MarshalAs(UnmanagedType.Interface)] [In] _SQLServer ServerObject);
	}
}
