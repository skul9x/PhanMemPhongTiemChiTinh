using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020002A7 RID: 679
	[InterfaceType(2)]
	[TypeLibType(4096)]
	[Guid("0002086B-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Series
	{
		// Token: 0x17001C1D RID: 7197
		// (get) Token: 0x060038F2 RID: 14578
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001C1E RID: 7198
		// (get) Token: 0x060038F3 RID: 14579
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001C1F RID: 7199
		// (get) Token: 0x060038F4 RID: 14580
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060038F5 RID: 14581
		[DispId(151)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object _ApplyDataLabels([In] XlDataLabelsType Type = XlDataLabelsType.xlDataLabelsShowValue, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LegendKey, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HasLeaderLines);

		// Token: 0x17001C20 RID: 7200
		// (get) Token: 0x060038F6 RID: 14582
		// (set) Token: 0x060038F7 RID: 14583
		[DispId(47)]
		XlAxisGroup AxisGroup { [DispId(47)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(47)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C21 RID: 7201
		// (get) Token: 0x060038F8 RID: 14584
		[DispId(128)]
		Border Border { [DispId(128)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060038F9 RID: 14585
		[DispId(112)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearFormats();

		// Token: 0x060038FA RID: 14586
		[DispId(551)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Copy();

		// Token: 0x060038FB RID: 14587
		[DispId(157)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object DataLabels([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x060038FC RID: 14588
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x060038FD RID: 14589
		[DispId(152)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ErrorBar([In] XlErrorBarDirection Direction, [In] XlErrorBarInclude Include, [In] XlErrorBarType Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Amount, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object MinusValues);

		// Token: 0x17001C22 RID: 7202
		// (get) Token: 0x060038FE RID: 14590
		[DispId(159)]
		ErrorBars ErrorBars { [DispId(159)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001C23 RID: 7203
		// (get) Token: 0x060038FF RID: 14591
		// (set) Token: 0x06003900 RID: 14592
		[DispId(182)]
		int Explosion { [DispId(182)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(182)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C24 RID: 7204
		// (get) Token: 0x06003901 RID: 14593
		// (set) Token: 0x06003902 RID: 14594
		[DispId(261)]
		string Formula { [DispId(261)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(261)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001C25 RID: 7205
		// (get) Token: 0x06003903 RID: 14595
		// (set) Token: 0x06003904 RID: 14596
		[DispId(263)]
		string FormulaLocal { [DispId(263)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(263)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001C26 RID: 7206
		// (get) Token: 0x06003905 RID: 14597
		// (set) Token: 0x06003906 RID: 14598
		[DispId(264)]
		string FormulaR1C1 { [DispId(264)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(264)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001C27 RID: 7207
		// (get) Token: 0x06003907 RID: 14599
		// (set) Token: 0x06003908 RID: 14600
		[DispId(265)]
		string FormulaR1C1Local { [DispId(265)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(265)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001C28 RID: 7208
		// (get) Token: 0x06003909 RID: 14601
		// (set) Token: 0x0600390A RID: 14602
		[DispId(78)]
		bool HasDataLabels { [DispId(78)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(78)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C29 RID: 7209
		// (get) Token: 0x0600390B RID: 14603
		// (set) Token: 0x0600390C RID: 14604
		[DispId(160)]
		bool HasErrorBars { [DispId(160)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(160)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C2A RID: 7210
		// (get) Token: 0x0600390D RID: 14605
		[DispId(129)]
		Interior Interior { [DispId(129)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001C2B RID: 7211
		// (get) Token: 0x0600390E RID: 14606
		[DispId(1663)]
		ChartFillFormat Fill { [TypeLibFunc(64)] [DispId(1663)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001C2C RID: 7212
		// (get) Token: 0x0600390F RID: 14607
		// (set) Token: 0x06003910 RID: 14608
		[DispId(132)]
		bool InvertIfNegative { [DispId(132)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(132)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C2D RID: 7213
		// (get) Token: 0x06003911 RID: 14609
		// (set) Token: 0x06003912 RID: 14610
		[DispId(73)]
		int MarkerBackgroundColor { [DispId(73)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(73)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C2E RID: 7214
		// (get) Token: 0x06003913 RID: 14611
		// (set) Token: 0x06003914 RID: 14612
		[DispId(74)]
		XlColorIndex MarkerBackgroundColorIndex { [DispId(74)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(74)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C2F RID: 7215
		// (get) Token: 0x06003915 RID: 14613
		// (set) Token: 0x06003916 RID: 14614
		[DispId(75)]
		int MarkerForegroundColor { [DispId(75)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(75)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C30 RID: 7216
		// (get) Token: 0x06003917 RID: 14615
		// (set) Token: 0x06003918 RID: 14616
		[DispId(76)]
		XlColorIndex MarkerForegroundColorIndex { [DispId(76)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(76)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C31 RID: 7217
		// (get) Token: 0x06003919 RID: 14617
		// (set) Token: 0x0600391A RID: 14618
		[DispId(231)]
		int MarkerSize { [DispId(231)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(231)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C32 RID: 7218
		// (get) Token: 0x0600391B RID: 14619
		// (set) Token: 0x0600391C RID: 14620
		[DispId(72)]
		XlMarkerStyle MarkerStyle { [DispId(72)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(72)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C33 RID: 7219
		// (get) Token: 0x0600391D RID: 14621
		// (set) Token: 0x0600391E RID: 14622
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x0600391F RID: 14623
		[DispId(211)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Paste();

		// Token: 0x17001C34 RID: 7220
		// (get) Token: 0x06003920 RID: 14624
		// (set) Token: 0x06003921 RID: 14625
		[DispId(161)]
		XlChartPictureType PictureType { [DispId(161)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(161)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C35 RID: 7221
		// (get) Token: 0x06003922 RID: 14626
		// (set) Token: 0x06003923 RID: 14627
		[DispId(162)]
		int PictureUnit { [DispId(162)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(162)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C36 RID: 7222
		// (get) Token: 0x06003924 RID: 14628
		// (set) Token: 0x06003925 RID: 14629
		[DispId(228)]
		int PlotOrder { [DispId(228)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(228)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003926 RID: 14630
		[DispId(70)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Points([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06003927 RID: 14631
		[DispId(235)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17001C37 RID: 7223
		// (get) Token: 0x06003928 RID: 14632
		// (set) Token: 0x06003929 RID: 14633
		[DispId(163)]
		bool Smooth { [DispId(163)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(163)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600392A RID: 14634
		[DispId(154)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Trendlines([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17001C38 RID: 7224
		// (get) Token: 0x0600392B RID: 14635
		// (set) Token: 0x0600392C RID: 14636
		[DispId(108)]
		int Type { [DispId(108)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(108)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C39 RID: 7225
		// (get) Token: 0x0600392D RID: 14637
		// (set) Token: 0x0600392E RID: 14638
		[DispId(1400)]
		XlChartType ChartType { [DispId(1400)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1400)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600392F RID: 14639
		[DispId(1401)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ApplyCustomType([In] XlChartType ChartType);

		// Token: 0x17001C3A RID: 7226
		// (get) Token: 0x06003930 RID: 14640
		// (set) Token: 0x06003931 RID: 14641
		[DispId(164)]
		object Values { [DispId(164)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(164)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001C3B RID: 7227
		// (get) Token: 0x06003932 RID: 14642
		// (set) Token: 0x06003933 RID: 14643
		[DispId(1111)]
		object XValues { [DispId(1111)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1111)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001C3C RID: 7228
		// (get) Token: 0x06003934 RID: 14644
		// (set) Token: 0x06003935 RID: 14645
		[DispId(1664)]
		object BubbleSizes { [DispId(1664)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1664)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001C3D RID: 7229
		// (get) Token: 0x06003936 RID: 14646
		// (set) Token: 0x06003937 RID: 14647
		[DispId(1403)]
		XlBarShape BarShape { [DispId(1403)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1403)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C3E RID: 7230
		// (get) Token: 0x06003938 RID: 14648
		// (set) Token: 0x06003939 RID: 14649
		[DispId(1659)]
		bool ApplyPictToSides { [DispId(1659)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1659)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C3F RID: 7231
		// (get) Token: 0x0600393A RID: 14650
		// (set) Token: 0x0600393B RID: 14651
		[DispId(1660)]
		bool ApplyPictToFront { [DispId(1660)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1660)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C40 RID: 7232
		// (get) Token: 0x0600393C RID: 14652
		// (set) Token: 0x0600393D RID: 14653
		[DispId(1661)]
		bool ApplyPictToEnd { [DispId(1661)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1661)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C41 RID: 7233
		// (get) Token: 0x0600393E RID: 14654
		// (set) Token: 0x0600393F RID: 14655
		[DispId(1665)]
		bool Has3DEffect { [DispId(1665)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1665)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C42 RID: 7234
		// (get) Token: 0x06003940 RID: 14656
		// (set) Token: 0x06003941 RID: 14657
		[DispId(103)]
		bool Shadow { [DispId(103)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C43 RID: 7235
		// (get) Token: 0x06003942 RID: 14658
		// (set) Token: 0x06003943 RID: 14659
		[DispId(1394)]
		bool HasLeaderLines { [DispId(1394)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1394)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C44 RID: 7236
		// (get) Token: 0x06003944 RID: 14660
		[DispId(1666)]
		LeaderLines LeaderLines { [DispId(1666)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003945 RID: 14661
		[DispId(1922)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ApplyDataLabels([In] XlDataLabelsType Type = XlDataLabelsType.xlDataLabelsShowValue, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LegendKey, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HasLeaderLines, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowSeriesName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowCategoryName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowValue, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowPercentage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowBubbleSize, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Separator);

		// Token: 0x17001C45 RID: 7237
		// (get) Token: 0x06003946 RID: 14662
		// (set) Token: 0x06003947 RID: 14663
		[DispId(2649)]
		double PictureUnit2 { [DispId(2649)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2649)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C46 RID: 7238
		// (get) Token: 0x06003948 RID: 14664
		[DispId(116)]
		ChartFormat Format { [DispId(116)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
