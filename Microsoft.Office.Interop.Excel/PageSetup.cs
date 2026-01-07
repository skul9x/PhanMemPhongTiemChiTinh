using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000281 RID: 641
	[InterfaceType(2)]
	[TypeLibType(4096)]
	[Guid("000208B4-0000-0000-C000-000000000046")]
	[ComImport]
	public interface PageSetup
	{
		// Token: 0x170019F9 RID: 6649
		// (get) Token: 0x06003534 RID: 13620
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170019FA RID: 6650
		// (get) Token: 0x06003535 RID: 13621
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170019FB RID: 6651
		// (get) Token: 0x06003536 RID: 13622
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170019FC RID: 6652
		// (get) Token: 0x06003537 RID: 13623
		// (set) Token: 0x06003538 RID: 13624
		[DispId(1009)]
		bool BlackAndWhite { [DispId(1009)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1009)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170019FD RID: 6653
		// (get) Token: 0x06003539 RID: 13625
		// (set) Token: 0x0600353A RID: 13626
		[DispId(1002)]
		double BottomMargin { [DispId(1002)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1002)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170019FE RID: 6654
		// (get) Token: 0x0600353B RID: 13627
		// (set) Token: 0x0600353C RID: 13628
		[DispId(1010)]
		string CenterFooter { [DispId(1010)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1010)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170019FF RID: 6655
		// (get) Token: 0x0600353D RID: 13629
		// (set) Token: 0x0600353E RID: 13630
		[DispId(1011)]
		string CenterHeader { [DispId(1011)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1011)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001A00 RID: 6656
		// (get) Token: 0x0600353F RID: 13631
		// (set) Token: 0x06003540 RID: 13632
		[DispId(1005)]
		bool CenterHorizontally { [DispId(1005)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1005)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001A01 RID: 6657
		// (get) Token: 0x06003541 RID: 13633
		// (set) Token: 0x06003542 RID: 13634
		[DispId(1006)]
		bool CenterVertically { [DispId(1006)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1006)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001A02 RID: 6658
		// (get) Token: 0x06003543 RID: 13635
		// (set) Token: 0x06003544 RID: 13636
		[DispId(1012)]
		XlObjectSize ChartSize { [TypeLibFunc(64)] [DispId(1012)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1012)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001A03 RID: 6659
		// (get) Token: 0x06003545 RID: 13637
		// (set) Token: 0x06003546 RID: 13638
		[DispId(1020)]
		bool Draft { [DispId(1020)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1020)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001A04 RID: 6660
		// (get) Token: 0x06003547 RID: 13639
		// (set) Token: 0x06003548 RID: 13640
		[DispId(1008)]
		int FirstPageNumber { [DispId(1008)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1008)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001A05 RID: 6661
		// (get) Token: 0x06003549 RID: 13641
		// (set) Token: 0x0600354A RID: 13642
		[DispId(1013)]
		object FitToPagesTall { [DispId(1013)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1013)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001A06 RID: 6662
		// (get) Token: 0x0600354B RID: 13643
		// (set) Token: 0x0600354C RID: 13644
		[DispId(1014)]
		object FitToPagesWide { [DispId(1014)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1014)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001A07 RID: 6663
		// (get) Token: 0x0600354D RID: 13645
		// (set) Token: 0x0600354E RID: 13646
		[DispId(1015)]
		double FooterMargin { [DispId(1015)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1015)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001A08 RID: 6664
		// (get) Token: 0x0600354F RID: 13647
		// (set) Token: 0x06003550 RID: 13648
		[DispId(1016)]
		double HeaderMargin { [DispId(1016)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1016)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001A09 RID: 6665
		// (get) Token: 0x06003551 RID: 13649
		// (set) Token: 0x06003552 RID: 13650
		[DispId(1017)]
		string LeftFooter { [DispId(1017)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1017)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001A0A RID: 6666
		// (get) Token: 0x06003553 RID: 13651
		// (set) Token: 0x06003554 RID: 13652
		[DispId(1018)]
		string LeftHeader { [DispId(1018)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1018)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001A0B RID: 6667
		// (get) Token: 0x06003555 RID: 13653
		// (set) Token: 0x06003556 RID: 13654
		[DispId(999)]
		double LeftMargin { [DispId(999)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(999)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001A0C RID: 6668
		// (get) Token: 0x06003557 RID: 13655
		// (set) Token: 0x06003558 RID: 13656
		[DispId(192)]
		XlOrder Order { [DispId(192)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(192)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001A0D RID: 6669
		// (get) Token: 0x06003559 RID: 13657
		// (set) Token: 0x0600355A RID: 13658
		[DispId(134)]
		XlPageOrientation Orientation { [DispId(134)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(134)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001A0E RID: 6670
		// (get) Token: 0x0600355B RID: 13659
		// (set) Token: 0x0600355C RID: 13660
		[DispId(1007)]
		XlPaperSize PaperSize { [DispId(1007)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1007)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001A0F RID: 6671
		// (get) Token: 0x0600355D RID: 13661
		// (set) Token: 0x0600355E RID: 13662
		[DispId(1019)]
		string PrintArea { [DispId(1019)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1019)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001A10 RID: 6672
		// (get) Token: 0x0600355F RID: 13663
		// (set) Token: 0x06003560 RID: 13664
		[DispId(1004)]
		bool PrintGridlines { [DispId(1004)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1004)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001A11 RID: 6673
		// (get) Token: 0x06003561 RID: 13665
		// (set) Token: 0x06003562 RID: 13666
		[DispId(1003)]
		bool PrintHeadings { [DispId(1003)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1003)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001A12 RID: 6674
		// (get) Token: 0x06003563 RID: 13667
		// (set) Token: 0x06003564 RID: 13668
		[DispId(1021)]
		bool PrintNotes { [DispId(1021)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1021)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001A13 RID: 6675
		// (get) Token: 0x06003565 RID: 13669
		// (set) Token: 0x06003566 RID: 13670
		[DispId(1022)]
		object PrintQuality { [DispId(1022)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1022)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] [param: Optional] set; }

		// Token: 0x17001A14 RID: 6676
		// (get) Token: 0x06003567 RID: 13671
		// (set) Token: 0x06003568 RID: 13672
		[DispId(1023)]
		string PrintTitleColumns { [DispId(1023)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1023)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001A15 RID: 6677
		// (get) Token: 0x06003569 RID: 13673
		// (set) Token: 0x0600356A RID: 13674
		[DispId(1024)]
		string PrintTitleRows { [DispId(1024)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1024)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001A16 RID: 6678
		// (get) Token: 0x0600356B RID: 13675
		// (set) Token: 0x0600356C RID: 13676
		[DispId(1025)]
		string RightFooter { [DispId(1025)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1025)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001A17 RID: 6679
		// (get) Token: 0x0600356D RID: 13677
		// (set) Token: 0x0600356E RID: 13678
		[DispId(1026)]
		string RightHeader { [DispId(1026)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1026)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001A18 RID: 6680
		// (get) Token: 0x0600356F RID: 13679
		// (set) Token: 0x06003570 RID: 13680
		[DispId(1000)]
		double RightMargin { [DispId(1000)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1000)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001A19 RID: 6681
		// (get) Token: 0x06003571 RID: 13681
		// (set) Token: 0x06003572 RID: 13682
		[DispId(1001)]
		double TopMargin { [DispId(1001)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1001)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001A1A RID: 6682
		// (get) Token: 0x06003573 RID: 13683
		// (set) Token: 0x06003574 RID: 13684
		[DispId(663)]
		object Zoom { [DispId(663)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(663)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001A1B RID: 6683
		// (get) Token: 0x06003575 RID: 13685
		// (set) Token: 0x06003576 RID: 13686
		[DispId(1524)]
		XlPrintLocation PrintComments { [DispId(1524)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1524)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001A1C RID: 6684
		// (get) Token: 0x06003577 RID: 13687
		// (set) Token: 0x06003578 RID: 13688
		[DispId(2149)]
		XlPrintErrors PrintErrors { [DispId(2149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001A1D RID: 6685
		// (get) Token: 0x06003579 RID: 13689
		[DispId(2150)]
		Graphic CenterHeaderPicture { [DispId(2150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001A1E RID: 6686
		// (get) Token: 0x0600357A RID: 13690
		[DispId(2151)]
		Graphic CenterFooterPicture { [DispId(2151)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001A1F RID: 6687
		// (get) Token: 0x0600357B RID: 13691
		[DispId(2152)]
		Graphic LeftHeaderPicture { [DispId(2152)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001A20 RID: 6688
		// (get) Token: 0x0600357C RID: 13692
		[DispId(2153)]
		Graphic LeftFooterPicture { [DispId(2153)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001A21 RID: 6689
		// (get) Token: 0x0600357D RID: 13693
		[DispId(2154)]
		Graphic RightHeaderPicture { [DispId(2154)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001A22 RID: 6690
		// (get) Token: 0x0600357E RID: 13694
		[DispId(2155)]
		Graphic RightFooterPicture { [DispId(2155)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001A23 RID: 6691
		// (get) Token: 0x0600357F RID: 13695
		// (set) Token: 0x06003580 RID: 13696
		[DispId(2600)]
		bool OddAndEvenPagesHeaderFooter { [DispId(2600)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2600)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001A24 RID: 6692
		// (get) Token: 0x06003581 RID: 13697
		// (set) Token: 0x06003582 RID: 13698
		[DispId(2601)]
		bool DifferentFirstPageHeaderFooter { [DispId(2601)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2601)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001A25 RID: 6693
		// (get) Token: 0x06003583 RID: 13699
		// (set) Token: 0x06003584 RID: 13700
		[DispId(2602)]
		bool ScaleWithDocHeaderFooter { [DispId(2602)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2602)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001A26 RID: 6694
		// (get) Token: 0x06003585 RID: 13701
		// (set) Token: 0x06003586 RID: 13702
		[DispId(2603)]
		bool AlignMarginsHeaderFooter { [DispId(2603)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2603)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001A27 RID: 6695
		// (get) Token: 0x06003587 RID: 13703
		[DispId(2604)]
		Pages Pages { [DispId(2604)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001A28 RID: 6696
		// (get) Token: 0x06003588 RID: 13704
		[DispId(2605)]
		Page EvenPage { [DispId(2605)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001A29 RID: 6697
		// (get) Token: 0x06003589 RID: 13705
		[DispId(2606)]
		Page FirstPage { [DispId(2606)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
