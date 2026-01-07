using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000165 RID: 357
	[TypeLibType(4112)]
	[Guid("000208B4-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IPageSetup
	{
		// Token: 0x17000A7D RID: 2685
		// (get) Token: 0x06001711 RID: 5905
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A7E RID: 2686
		// (get) Token: 0x06001712 RID: 5906
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A7F RID: 2687
		// (get) Token: 0x06001713 RID: 5907
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000A80 RID: 2688
		// (get) Token: 0x06001714 RID: 5908
		// (set) Token: 0x06001715 RID: 5909
		[DispId(1009)]
		bool BlackAndWhite { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A81 RID: 2689
		// (get) Token: 0x06001716 RID: 5910
		// (set) Token: 0x06001717 RID: 5911
		[DispId(1002)]
		double BottomMargin { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A82 RID: 2690
		// (get) Token: 0x06001718 RID: 5912
		// (set) Token: 0x06001719 RID: 5913
		[DispId(1010)]
		string CenterFooter { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A83 RID: 2691
		// (get) Token: 0x0600171A RID: 5914
		// (set) Token: 0x0600171B RID: 5915
		[DispId(1011)]
		string CenterHeader { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A84 RID: 2692
		// (get) Token: 0x0600171C RID: 5916
		// (set) Token: 0x0600171D RID: 5917
		[DispId(1005)]
		bool CenterHorizontally { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A85 RID: 2693
		// (get) Token: 0x0600171E RID: 5918
		// (set) Token: 0x0600171F RID: 5919
		[DispId(1006)]
		bool CenterVertically { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A86 RID: 2694
		// (get) Token: 0x06001720 RID: 5920
		// (set) Token: 0x06001721 RID: 5921
		[DispId(1012)]
		XlObjectSize ChartSize { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A87 RID: 2695
		// (get) Token: 0x06001722 RID: 5922
		// (set) Token: 0x06001723 RID: 5923
		[DispId(1020)]
		bool Draft { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A88 RID: 2696
		// (get) Token: 0x06001724 RID: 5924
		// (set) Token: 0x06001725 RID: 5925
		[DispId(1008)]
		int FirstPageNumber { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A89 RID: 2697
		// (get) Token: 0x06001726 RID: 5926
		// (set) Token: 0x06001727 RID: 5927
		[DispId(1013)]
		object FitToPagesTall { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000A8A RID: 2698
		// (get) Token: 0x06001728 RID: 5928
		// (set) Token: 0x06001729 RID: 5929
		[DispId(1014)]
		object FitToPagesWide { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000A8B RID: 2699
		// (get) Token: 0x0600172A RID: 5930
		// (set) Token: 0x0600172B RID: 5931
		[DispId(1015)]
		double FooterMargin { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A8C RID: 2700
		// (get) Token: 0x0600172C RID: 5932
		// (set) Token: 0x0600172D RID: 5933
		[DispId(1016)]
		double HeaderMargin { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A8D RID: 2701
		// (get) Token: 0x0600172E RID: 5934
		// (set) Token: 0x0600172F RID: 5935
		[DispId(1017)]
		string LeftFooter { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A8E RID: 2702
		// (get) Token: 0x06001730 RID: 5936
		// (set) Token: 0x06001731 RID: 5937
		[DispId(1018)]
		string LeftHeader { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A8F RID: 2703
		// (get) Token: 0x06001732 RID: 5938
		// (set) Token: 0x06001733 RID: 5939
		[DispId(999)]
		double LeftMargin { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A90 RID: 2704
		// (get) Token: 0x06001734 RID: 5940
		// (set) Token: 0x06001735 RID: 5941
		[DispId(192)]
		XlOrder Order { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A91 RID: 2705
		// (get) Token: 0x06001736 RID: 5942
		// (set) Token: 0x06001737 RID: 5943
		[DispId(134)]
		XlPageOrientation Orientation { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A92 RID: 2706
		// (get) Token: 0x06001738 RID: 5944
		// (set) Token: 0x06001739 RID: 5945
		[DispId(1007)]
		XlPaperSize PaperSize { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A93 RID: 2707
		// (get) Token: 0x0600173A RID: 5946
		// (set) Token: 0x0600173B RID: 5947
		[DispId(1019)]
		string PrintArea { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A94 RID: 2708
		// (get) Token: 0x0600173C RID: 5948
		// (set) Token: 0x0600173D RID: 5949
		[DispId(1004)]
		bool PrintGridlines { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A95 RID: 2709
		// (get) Token: 0x0600173E RID: 5950
		// (set) Token: 0x0600173F RID: 5951
		[DispId(1003)]
		bool PrintHeadings { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A96 RID: 2710
		// (get) Token: 0x06001740 RID: 5952
		// (set) Token: 0x06001741 RID: 5953
		[DispId(1021)]
		bool PrintNotes { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A97 RID: 2711
		// (get) Token: 0x06001742 RID: 5954
		// (set) Token: 0x06001743 RID: 5955
		[DispId(1022)]
		object PrintQuality { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] [param: Optional] set; }

		// Token: 0x17000A98 RID: 2712
		// (get) Token: 0x06001744 RID: 5956
		// (set) Token: 0x06001745 RID: 5957
		[DispId(1023)]
		string PrintTitleColumns { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A99 RID: 2713
		// (get) Token: 0x06001746 RID: 5958
		// (set) Token: 0x06001747 RID: 5959
		[DispId(1024)]
		string PrintTitleRows { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A9A RID: 2714
		// (get) Token: 0x06001748 RID: 5960
		// (set) Token: 0x06001749 RID: 5961
		[DispId(1025)]
		string RightFooter { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A9B RID: 2715
		// (get) Token: 0x0600174A RID: 5962
		// (set) Token: 0x0600174B RID: 5963
		[DispId(1026)]
		string RightHeader { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A9C RID: 2716
		// (get) Token: 0x0600174C RID: 5964
		// (set) Token: 0x0600174D RID: 5965
		[DispId(1000)]
		double RightMargin { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A9D RID: 2717
		// (get) Token: 0x0600174E RID: 5966
		// (set) Token: 0x0600174F RID: 5967
		[DispId(1001)]
		double TopMargin { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A9E RID: 2718
		// (get) Token: 0x06001750 RID: 5968
		// (set) Token: 0x06001751 RID: 5969
		[DispId(663)]
		object Zoom { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000A9F RID: 2719
		// (get) Token: 0x06001752 RID: 5970
		// (set) Token: 0x06001753 RID: 5971
		[DispId(1524)]
		XlPrintLocation PrintComments { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AA0 RID: 2720
		// (get) Token: 0x06001754 RID: 5972
		// (set) Token: 0x06001755 RID: 5973
		[DispId(2149)]
		XlPrintErrors PrintErrors { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AA1 RID: 2721
		// (get) Token: 0x06001756 RID: 5974
		[DispId(2150)]
		Graphic CenterHeaderPicture { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AA2 RID: 2722
		// (get) Token: 0x06001757 RID: 5975
		[DispId(2151)]
		Graphic CenterFooterPicture { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AA3 RID: 2723
		// (get) Token: 0x06001758 RID: 5976
		[DispId(2152)]
		Graphic LeftHeaderPicture { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AA4 RID: 2724
		// (get) Token: 0x06001759 RID: 5977
		[DispId(2153)]
		Graphic LeftFooterPicture { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AA5 RID: 2725
		// (get) Token: 0x0600175A RID: 5978
		[DispId(2154)]
		Graphic RightHeaderPicture { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AA6 RID: 2726
		// (get) Token: 0x0600175B RID: 5979
		[DispId(2155)]
		Graphic RightFooterPicture { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AA7 RID: 2727
		// (get) Token: 0x0600175C RID: 5980
		// (set) Token: 0x0600175D RID: 5981
		[DispId(2600)]
		bool OddAndEvenPagesHeaderFooter { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AA8 RID: 2728
		// (get) Token: 0x0600175E RID: 5982
		// (set) Token: 0x0600175F RID: 5983
		[DispId(2601)]
		bool DifferentFirstPageHeaderFooter { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AA9 RID: 2729
		// (get) Token: 0x06001760 RID: 5984
		// (set) Token: 0x06001761 RID: 5985
		[DispId(2602)]
		bool ScaleWithDocHeaderFooter { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AAA RID: 2730
		// (get) Token: 0x06001762 RID: 5986
		// (set) Token: 0x06001763 RID: 5987
		[DispId(2603)]
		bool AlignMarginsHeaderFooter { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AAB RID: 2731
		// (get) Token: 0x06001764 RID: 5988
		[DispId(2604)]
		Pages Pages { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AAC RID: 2732
		// (get) Token: 0x06001765 RID: 5989
		[DispId(2605)]
		Page EvenPage { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AAD RID: 2733
		// (get) Token: 0x06001766 RID: 5990
		[DispId(2606)]
		Page FirstPage { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
