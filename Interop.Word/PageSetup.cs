using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000127 RID: 295
	[Guid("00020971-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface PageSetup
	{
		// Token: 0x170005A4 RID: 1444
		// (get) Token: 0x06000A8C RID: 2700
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005A5 RID: 1445
		// (get) Token: 0x06000A8D RID: 2701
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005A6 RID: 1446
		// (get) Token: 0x06000A8E RID: 2702
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170005A7 RID: 1447
		// (get) Token: 0x06000A8F RID: 2703
		// (set) Token: 0x06000A90 RID: 2704
		[DispId(100)]
		float TopMargin { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005A8 RID: 1448
		// (get) Token: 0x06000A91 RID: 2705
		// (set) Token: 0x06000A92 RID: 2706
		[DispId(101)]
		float BottomMargin { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005A9 RID: 1449
		// (get) Token: 0x06000A93 RID: 2707
		// (set) Token: 0x06000A94 RID: 2708
		[DispId(102)]
		float LeftMargin { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005AA RID: 1450
		// (get) Token: 0x06000A95 RID: 2709
		// (set) Token: 0x06000A96 RID: 2710
		[DispId(103)]
		float RightMargin { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005AB RID: 1451
		// (get) Token: 0x06000A97 RID: 2711
		// (set) Token: 0x06000A98 RID: 2712
		[DispId(104)]
		float Gutter { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005AC RID: 1452
		// (get) Token: 0x06000A99 RID: 2713
		// (set) Token: 0x06000A9A RID: 2714
		[DispId(105)]
		float PageWidth { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005AD RID: 1453
		// (get) Token: 0x06000A9B RID: 2715
		// (set) Token: 0x06000A9C RID: 2716
		[DispId(106)]
		float PageHeight { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005AE RID: 1454
		// (get) Token: 0x06000A9D RID: 2717
		// (set) Token: 0x06000A9E RID: 2718
		[DispId(107)]
		WdOrientation Orientation { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005AF RID: 1455
		// (get) Token: 0x06000A9F RID: 2719
		// (set) Token: 0x06000AA0 RID: 2720
		[DispId(108)]
		WdPaperTray FirstPageTray { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005B0 RID: 1456
		// (get) Token: 0x06000AA1 RID: 2721
		// (set) Token: 0x06000AA2 RID: 2722
		[DispId(109)]
		WdPaperTray OtherPagesTray { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005B1 RID: 1457
		// (get) Token: 0x06000AA3 RID: 2723
		// (set) Token: 0x06000AA4 RID: 2724
		[DispId(110)]
		WdVerticalAlignment VerticalAlignment { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005B2 RID: 1458
		// (get) Token: 0x06000AA5 RID: 2725
		// (set) Token: 0x06000AA6 RID: 2726
		[DispId(111)]
		int MirrorMargins { [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005B3 RID: 1459
		// (get) Token: 0x06000AA7 RID: 2727
		// (set) Token: 0x06000AA8 RID: 2728
		[DispId(112)]
		float HeaderDistance { [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005B4 RID: 1460
		// (get) Token: 0x06000AA9 RID: 2729
		// (set) Token: 0x06000AAA RID: 2730
		[DispId(113)]
		float FooterDistance { [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005B5 RID: 1461
		// (get) Token: 0x06000AAB RID: 2731
		// (set) Token: 0x06000AAC RID: 2732
		[DispId(114)]
		WdSectionStart SectionStart { [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005B6 RID: 1462
		// (get) Token: 0x06000AAD RID: 2733
		// (set) Token: 0x06000AAE RID: 2734
		[DispId(115)]
		int OddAndEvenPagesHeaderFooter { [DispId(115)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(115)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005B7 RID: 1463
		// (get) Token: 0x06000AAF RID: 2735
		// (set) Token: 0x06000AB0 RID: 2736
		[DispId(116)]
		int DifferentFirstPageHeaderFooter { [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005B8 RID: 1464
		// (get) Token: 0x06000AB1 RID: 2737
		// (set) Token: 0x06000AB2 RID: 2738
		[DispId(117)]
		int SuppressEndnotes { [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005B9 RID: 1465
		// (get) Token: 0x06000AB3 RID: 2739
		// (set) Token: 0x06000AB4 RID: 2740
		[DispId(118)]
		LineNumbering LineNumbering { [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170005BA RID: 1466
		// (get) Token: 0x06000AB5 RID: 2741
		// (set) Token: 0x06000AB6 RID: 2742
		[DispId(119)]
		TextColumns TextColumns { [DispId(119)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(119)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170005BB RID: 1467
		// (get) Token: 0x06000AB7 RID: 2743
		// (set) Token: 0x06000AB8 RID: 2744
		[DispId(120)]
		WdPaperSize PaperSize { [DispId(120)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(120)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005BC RID: 1468
		// (get) Token: 0x06000AB9 RID: 2745
		// (set) Token: 0x06000ABA RID: 2746
		[DispId(121)]
		bool TwoPagesOnOne { [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005BD RID: 1469
		// (get) Token: 0x06000ABB RID: 2747
		// (set) Token: 0x06000ABC RID: 2748
		[DispId(122)]
		bool GutterOnTop { [DispId(122)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005BE RID: 1470
		// (get) Token: 0x06000ABD RID: 2749
		// (set) Token: 0x06000ABE RID: 2750
		[DispId(123)]
		float CharsLine { [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005BF RID: 1471
		// (get) Token: 0x06000ABF RID: 2751
		// (set) Token: 0x06000AC0 RID: 2752
		[DispId(124)]
		float LinesPage { [DispId(124)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(124)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005C0 RID: 1472
		// (get) Token: 0x06000AC1 RID: 2753
		// (set) Token: 0x06000AC2 RID: 2754
		[DispId(128)]
		bool ShowGrid { [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000AC3 RID: 2755
		[DispId(201)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void TogglePortrait();

		// Token: 0x06000AC4 RID: 2756
		[DispId(202)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetAsTemplateDefault();

		// Token: 0x170005C1 RID: 1473
		// (get) Token: 0x06000AC5 RID: 2757
		// (set) Token: 0x06000AC6 RID: 2758
		[DispId(129)]
		WdGutterStyleOld GutterStyle { [DispId(129)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(129)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005C2 RID: 1474
		// (get) Token: 0x06000AC7 RID: 2759
		// (set) Token: 0x06000AC8 RID: 2760
		[DispId(130)]
		WdSectionDirection SectionDirection { [DispId(130)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(130)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005C3 RID: 1475
		// (get) Token: 0x06000AC9 RID: 2761
		// (set) Token: 0x06000ACA RID: 2762
		[DispId(131)]
		WdLayoutMode LayoutMode { [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005C4 RID: 1476
		// (get) Token: 0x06000ACB RID: 2763
		// (set) Token: 0x06000ACC RID: 2764
		[DispId(1222)]
		WdGutterStyle GutterPos { [DispId(1222)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1222)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
