using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020002A2 RID: 674
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[Guid("00020859-0000-0000-C000-000000000046")]
	[ComImport]
	public interface ChartGroup
	{
		// Token: 0x17001BD9 RID: 7129
		// (get) Token: 0x06003878 RID: 14456
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001BDA RID: 7130
		// (get) Token: 0x06003879 RID: 14457
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001BDB RID: 7131
		// (get) Token: 0x0600387A RID: 14458
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001BDC RID: 7132
		// (get) Token: 0x0600387B RID: 14459
		// (set) Token: 0x0600387C RID: 14460
		[DispId(47)]
		XlAxisGroup AxisGroup { [DispId(47)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(47)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001BDD RID: 7133
		// (get) Token: 0x0600387D RID: 14461
		// (set) Token: 0x0600387E RID: 14462
		[DispId(1126)]
		int DoughnutHoleSize { [DispId(1126)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1126)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001BDE RID: 7134
		// (get) Token: 0x0600387F RID: 14463
		[DispId(141)]
		DownBars DownBars { [DispId(141)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001BDF RID: 7135
		// (get) Token: 0x06003880 RID: 14464
		[DispId(142)]
		DropLines DropLines { [DispId(142)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001BE0 RID: 7136
		// (get) Token: 0x06003881 RID: 14465
		// (set) Token: 0x06003882 RID: 14466
		[DispId(63)]
		int FirstSliceAngle { [DispId(63)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(63)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001BE1 RID: 7137
		// (get) Token: 0x06003883 RID: 14467
		// (set) Token: 0x06003884 RID: 14468
		[DispId(51)]
		int GapWidth { [DispId(51)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(51)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001BE2 RID: 7138
		// (get) Token: 0x06003885 RID: 14469
		// (set) Token: 0x06003886 RID: 14470
		[DispId(61)]
		bool HasDropLines { [DispId(61)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(61)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001BE3 RID: 7139
		// (get) Token: 0x06003887 RID: 14471
		// (set) Token: 0x06003888 RID: 14472
		[DispId(62)]
		bool HasHiLoLines { [DispId(62)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(62)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001BE4 RID: 7140
		// (get) Token: 0x06003889 RID: 14473
		// (set) Token: 0x0600388A RID: 14474
		[DispId(64)]
		bool HasRadarAxisLabels { [DispId(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001BE5 RID: 7141
		// (get) Token: 0x0600388B RID: 14475
		// (set) Token: 0x0600388C RID: 14476
		[DispId(65)]
		bool HasSeriesLines { [DispId(65)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(65)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001BE6 RID: 7142
		// (get) Token: 0x0600388D RID: 14477
		// (set) Token: 0x0600388E RID: 14478
		[DispId(66)]
		bool HasUpDownBars { [DispId(66)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(66)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001BE7 RID: 7143
		// (get) Token: 0x0600388F RID: 14479
		[DispId(143)]
		HiLoLines HiLoLines { [DispId(143)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001BE8 RID: 7144
		// (get) Token: 0x06003890 RID: 14480
		[DispId(486)]
		int Index { [DispId(486)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001BE9 RID: 7145
		// (get) Token: 0x06003891 RID: 14481
		// (set) Token: 0x06003892 RID: 14482
		[DispId(56)]
		int Overlap { [DispId(56)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(56)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001BEA RID: 7146
		// (get) Token: 0x06003893 RID: 14483
		[DispId(144)]
		TickLabels RadarAxisLabels { [DispId(144)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003894 RID: 14484
		[DispId(68)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object SeriesCollection([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17001BEB RID: 7147
		// (get) Token: 0x06003895 RID: 14485
		[DispId(145)]
		SeriesLines SeriesLines { [DispId(145)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001BEC RID: 7148
		// (get) Token: 0x06003896 RID: 14486
		// (set) Token: 0x06003897 RID: 14487
		[DispId(109)]
		int SubType { [DispId(109)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(109)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001BED RID: 7149
		// (get) Token: 0x06003898 RID: 14488
		// (set) Token: 0x06003899 RID: 14489
		[DispId(108)]
		int Type { [TypeLibFunc(64)] [DispId(108)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(108)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001BEE RID: 7150
		// (get) Token: 0x0600389A RID: 14490
		[DispId(140)]
		UpBars UpBars { [DispId(140)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001BEF RID: 7151
		// (get) Token: 0x0600389B RID: 14491
		// (set) Token: 0x0600389C RID: 14492
		[DispId(60)]
		bool VaryByCategories { [DispId(60)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(60)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001BF0 RID: 7152
		// (get) Token: 0x0600389D RID: 14493
		// (set) Token: 0x0600389E RID: 14494
		[DispId(1652)]
		XlSizeRepresents SizeRepresents { [DispId(1652)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1652)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001BF1 RID: 7153
		// (get) Token: 0x0600389F RID: 14495
		// (set) Token: 0x060038A0 RID: 14496
		[DispId(1653)]
		int BubbleScale { [DispId(1653)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1653)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001BF2 RID: 7154
		// (get) Token: 0x060038A1 RID: 14497
		// (set) Token: 0x060038A2 RID: 14498
		[DispId(1654)]
		bool ShowNegativeBubbles { [DispId(1654)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1654)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001BF3 RID: 7155
		// (get) Token: 0x060038A3 RID: 14499
		// (set) Token: 0x060038A4 RID: 14500
		[DispId(1655)]
		XlChartSplitType SplitType { [DispId(1655)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1655)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001BF4 RID: 7156
		// (get) Token: 0x060038A5 RID: 14501
		// (set) Token: 0x060038A6 RID: 14502
		[DispId(1656)]
		object SplitValue { [DispId(1656)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1656)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001BF5 RID: 7157
		// (get) Token: 0x060038A7 RID: 14503
		// (set) Token: 0x060038A8 RID: 14504
		[DispId(1657)]
		int SecondPlotSize { [DispId(1657)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1657)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001BF6 RID: 7158
		// (get) Token: 0x060038A9 RID: 14505
		// (set) Token: 0x060038AA RID: 14506
		[DispId(1658)]
		bool Has3DShading { [DispId(1658)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1658)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
