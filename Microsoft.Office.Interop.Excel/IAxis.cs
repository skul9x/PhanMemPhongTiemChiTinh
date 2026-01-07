using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000183 RID: 387
	[Guid("00020848-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IAxis
	{
		// Token: 0x17000C01 RID: 3073
		// (get) Token: 0x060019BA RID: 6586
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C02 RID: 3074
		// (get) Token: 0x060019BB RID: 6587
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C03 RID: 3075
		// (get) Token: 0x060019BC RID: 6588
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000C04 RID: 3076
		// (get) Token: 0x060019BD RID: 6589
		// (set) Token: 0x060019BE RID: 6590
		[DispId(45)]
		bool AxisBetweenCategories { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C05 RID: 3077
		// (get) Token: 0x060019BF RID: 6591
		[DispId(47)]
		XlAxisGroup AxisGroup { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C06 RID: 3078
		// (get) Token: 0x060019C0 RID: 6592
		[DispId(82)]
		AxisTitle AxisTitle { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C07 RID: 3079
		// (get) Token: 0x060019C1 RID: 6593
		[DispId(128)]
		Border Border { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C08 RID: 3080
		// (get) Token: 0x060019C2 RID: 6594
		// (set) Token: 0x060019C3 RID: 6595
		[DispId(156)]
		object CategoryNames { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000C09 RID: 3081
		// (get) Token: 0x060019C4 RID: 6596
		// (set) Token: 0x060019C5 RID: 6597
		[DispId(42)]
		XlAxisCrosses Crosses { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C0A RID: 3082
		// (get) Token: 0x060019C6 RID: 6598
		// (set) Token: 0x060019C7 RID: 6599
		[DispId(43)]
		double CrossesAt { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060019C8 RID: 6600
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x17000C0B RID: 3083
		// (get) Token: 0x060019C9 RID: 6601
		// (set) Token: 0x060019CA RID: 6602
		[DispId(24)]
		bool HasMajorGridlines { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C0C RID: 3084
		// (get) Token: 0x060019CB RID: 6603
		// (set) Token: 0x060019CC RID: 6604
		[DispId(25)]
		bool HasMinorGridlines { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C0D RID: 3085
		// (get) Token: 0x060019CD RID: 6605
		// (set) Token: 0x060019CE RID: 6606
		[DispId(54)]
		bool HasTitle { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C0E RID: 3086
		// (get) Token: 0x060019CF RID: 6607
		[DispId(89)]
		Gridlines MajorGridlines { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C0F RID: 3087
		// (get) Token: 0x060019D0 RID: 6608
		// (set) Token: 0x060019D1 RID: 6609
		[DispId(26)]
		XlTickMark MajorTickMark { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C10 RID: 3088
		// (get) Token: 0x060019D2 RID: 6610
		// (set) Token: 0x060019D3 RID: 6611
		[DispId(37)]
		double MajorUnit { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C11 RID: 3089
		// (get) Token: 0x060019D4 RID: 6612
		// (set) Token: 0x060019D5 RID: 6613
		[DispId(38)]
		bool MajorUnitIsAuto { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C12 RID: 3090
		// (get) Token: 0x060019D6 RID: 6614
		// (set) Token: 0x060019D7 RID: 6615
		[DispId(35)]
		double MaximumScale { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C13 RID: 3091
		// (get) Token: 0x060019D8 RID: 6616
		// (set) Token: 0x060019D9 RID: 6617
		[DispId(36)]
		bool MaximumScaleIsAuto { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C14 RID: 3092
		// (get) Token: 0x060019DA RID: 6618
		// (set) Token: 0x060019DB RID: 6619
		[DispId(33)]
		double MinimumScale { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C15 RID: 3093
		// (get) Token: 0x060019DC RID: 6620
		// (set) Token: 0x060019DD RID: 6621
		[DispId(34)]
		bool MinimumScaleIsAuto { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C16 RID: 3094
		// (get) Token: 0x060019DE RID: 6622
		[DispId(90)]
		Gridlines MinorGridlines { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C17 RID: 3095
		// (get) Token: 0x060019DF RID: 6623
		// (set) Token: 0x060019E0 RID: 6624
		[DispId(27)]
		XlTickMark MinorTickMark { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C18 RID: 3096
		// (get) Token: 0x060019E1 RID: 6625
		// (set) Token: 0x060019E2 RID: 6626
		[DispId(39)]
		double MinorUnit { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C19 RID: 3097
		// (get) Token: 0x060019E3 RID: 6627
		// (set) Token: 0x060019E4 RID: 6628
		[DispId(40)]
		bool MinorUnitIsAuto { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C1A RID: 3098
		// (get) Token: 0x060019E5 RID: 6629
		// (set) Token: 0x060019E6 RID: 6630
		[DispId(44)]
		bool ReversePlotOrder { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C1B RID: 3099
		// (get) Token: 0x060019E7 RID: 6631
		// (set) Token: 0x060019E8 RID: 6632
		[DispId(41)]
		XlScaleType ScaleType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060019E9 RID: 6633
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17000C1C RID: 3100
		// (get) Token: 0x060019EA RID: 6634
		// (set) Token: 0x060019EB RID: 6635
		[DispId(28)]
		XlTickLabelPosition TickLabelPosition { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C1D RID: 3101
		// (get) Token: 0x060019EC RID: 6636
		[DispId(91)]
		TickLabels TickLabels { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C1E RID: 3102
		// (get) Token: 0x060019ED RID: 6637
		// (set) Token: 0x060019EE RID: 6638
		[DispId(29)]
		int TickLabelSpacing { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C1F RID: 3103
		// (get) Token: 0x060019EF RID: 6639
		// (set) Token: 0x060019F0 RID: 6640
		[DispId(31)]
		int TickMarkSpacing { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C20 RID: 3104
		// (get) Token: 0x060019F1 RID: 6641
		// (set) Token: 0x060019F2 RID: 6642
		[DispId(108)]
		XlAxisType Type { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C21 RID: 3105
		// (get) Token: 0x060019F3 RID: 6643
		// (set) Token: 0x060019F4 RID: 6644
		[DispId(1647)]
		XlTimeUnit BaseUnit { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C22 RID: 3106
		// (get) Token: 0x060019F5 RID: 6645
		// (set) Token: 0x060019F6 RID: 6646
		[DispId(1648)]
		bool BaseUnitIsAuto { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C23 RID: 3107
		// (get) Token: 0x060019F7 RID: 6647
		// (set) Token: 0x060019F8 RID: 6648
		[DispId(1649)]
		XlTimeUnit MajorUnitScale { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C24 RID: 3108
		// (get) Token: 0x060019F9 RID: 6649
		// (set) Token: 0x060019FA RID: 6650
		[DispId(1650)]
		XlTimeUnit MinorUnitScale { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C25 RID: 3109
		// (get) Token: 0x060019FB RID: 6651
		// (set) Token: 0x060019FC RID: 6652
		[DispId(1651)]
		XlCategoryType CategoryType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C26 RID: 3110
		// (get) Token: 0x060019FD RID: 6653
		[DispId(127)]
		double Left { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C27 RID: 3111
		// (get) Token: 0x060019FE RID: 6654
		[DispId(126)]
		double Top { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C28 RID: 3112
		// (get) Token: 0x060019FF RID: 6655
		[DispId(122)]
		double Width { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C29 RID: 3113
		// (get) Token: 0x06001A00 RID: 6656
		[DispId(123)]
		double Height { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C2A RID: 3114
		// (get) Token: 0x06001A01 RID: 6657
		// (set) Token: 0x06001A02 RID: 6658
		[DispId(1886)]
		XlDisplayUnit DisplayUnit { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C2B RID: 3115
		// (get) Token: 0x06001A03 RID: 6659
		// (set) Token: 0x06001A04 RID: 6660
		[DispId(1887)]
		double DisplayUnitCustom { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C2C RID: 3116
		// (get) Token: 0x06001A05 RID: 6661
		// (set) Token: 0x06001A06 RID: 6662
		[DispId(1888)]
		bool HasDisplayUnitLabel { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C2D RID: 3117
		// (get) Token: 0x06001A07 RID: 6663
		[DispId(1889)]
		DisplayUnitLabel DisplayUnitLabel { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C2E RID: 3118
		// (get) Token: 0x06001A08 RID: 6664
		// (set) Token: 0x06001A09 RID: 6665
		[DispId(2646)]
		double LogBase { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C2F RID: 3119
		// (get) Token: 0x06001A0A RID: 6666
		// (set) Token: 0x06001A0B RID: 6667
		[DispId(2647)]
		bool TickLabelSpacingIsAuto { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C30 RID: 3120
		// (get) Token: 0x06001A0C RID: 6668
		[DispId(116)]
		ChartFormat Format { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
