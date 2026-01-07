using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200018A RID: 394
	[Guid("0002086A-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IPoint
	{
		// Token: 0x17000C87 RID: 3207
		// (get) Token: 0x06001A9C RID: 6812
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C88 RID: 3208
		// (get) Token: 0x06001A9D RID: 6813
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C89 RID: 3209
		// (get) Token: 0x06001A9E RID: 6814
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001A9F RID: 6815
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object _ApplyDataLabels([In] XlDataLabelsType Type = XlDataLabelsType.xlDataLabelsShowValue, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LegendKey, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HasLeaderLines);

		// Token: 0x17000C8A RID: 3210
		// (get) Token: 0x06001AA0 RID: 6816
		[DispId(128)]
		Border Border { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001AA1 RID: 6817
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearFormats();

		// Token: 0x06001AA2 RID: 6818
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Copy();

		// Token: 0x17000C8B RID: 3211
		// (get) Token: 0x06001AA3 RID: 6819
		[DispId(158)]
		DataLabel DataLabel { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001AA4 RID: 6820
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x17000C8C RID: 3212
		// (get) Token: 0x06001AA5 RID: 6821
		// (set) Token: 0x06001AA6 RID: 6822
		[DispId(182)]
		int Explosion { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C8D RID: 3213
		// (get) Token: 0x06001AA7 RID: 6823
		// (set) Token: 0x06001AA8 RID: 6824
		[DispId(77)]
		bool HasDataLabel { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C8E RID: 3214
		// (get) Token: 0x06001AA9 RID: 6825
		[DispId(129)]
		Interior Interior { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C8F RID: 3215
		// (get) Token: 0x06001AAA RID: 6826
		// (set) Token: 0x06001AAB RID: 6827
		[DispId(132)]
		bool InvertIfNegative { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C90 RID: 3216
		// (get) Token: 0x06001AAC RID: 6828
		// (set) Token: 0x06001AAD RID: 6829
		[DispId(73)]
		int MarkerBackgroundColor { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C91 RID: 3217
		// (get) Token: 0x06001AAE RID: 6830
		// (set) Token: 0x06001AAF RID: 6831
		[DispId(74)]
		XlColorIndex MarkerBackgroundColorIndex { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C92 RID: 3218
		// (get) Token: 0x06001AB0 RID: 6832
		// (set) Token: 0x06001AB1 RID: 6833
		[DispId(75)]
		int MarkerForegroundColor { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C93 RID: 3219
		// (get) Token: 0x06001AB2 RID: 6834
		// (set) Token: 0x06001AB3 RID: 6835
		[DispId(76)]
		XlColorIndex MarkerForegroundColorIndex { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C94 RID: 3220
		// (get) Token: 0x06001AB4 RID: 6836
		// (set) Token: 0x06001AB5 RID: 6837
		[DispId(231)]
		int MarkerSize { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C95 RID: 3221
		// (get) Token: 0x06001AB6 RID: 6838
		// (set) Token: 0x06001AB7 RID: 6839
		[DispId(72)]
		XlMarkerStyle MarkerStyle { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001AB8 RID: 6840
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Paste();

		// Token: 0x17000C96 RID: 3222
		// (get) Token: 0x06001AB9 RID: 6841
		// (set) Token: 0x06001ABA RID: 6842
		[DispId(161)]
		XlChartPictureType PictureType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C97 RID: 3223
		// (get) Token: 0x06001ABB RID: 6843
		// (set) Token: 0x06001ABC RID: 6844
		[DispId(162)]
		int PictureUnit { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001ABD RID: 6845
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17000C98 RID: 3224
		// (get) Token: 0x06001ABE RID: 6846
		// (set) Token: 0x06001ABF RID: 6847
		[DispId(1659)]
		bool ApplyPictToSides { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C99 RID: 3225
		// (get) Token: 0x06001AC0 RID: 6848
		// (set) Token: 0x06001AC1 RID: 6849
		[DispId(1660)]
		bool ApplyPictToFront { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C9A RID: 3226
		// (get) Token: 0x06001AC2 RID: 6850
		// (set) Token: 0x06001AC3 RID: 6851
		[DispId(1661)]
		bool ApplyPictToEnd { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C9B RID: 3227
		// (get) Token: 0x06001AC4 RID: 6852
		// (set) Token: 0x06001AC5 RID: 6853
		[DispId(103)]
		bool Shadow { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C9C RID: 3228
		// (get) Token: 0x06001AC6 RID: 6854
		// (set) Token: 0x06001AC7 RID: 6855
		[DispId(1662)]
		bool SecondaryPlot { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C9D RID: 3229
		// (get) Token: 0x06001AC8 RID: 6856
		[DispId(1663)]
		ChartFillFormat Fill { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001AC9 RID: 6857
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ApplyDataLabels([In] XlDataLabelsType Type = XlDataLabelsType.xlDataLabelsShowValue, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LegendKey, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HasLeaderLines, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowSeriesName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowCategoryName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowValue, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowPercentage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowBubbleSize, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Separator);

		// Token: 0x17000C9E RID: 3230
		// (get) Token: 0x06001ACA RID: 6858
		// (set) Token: 0x06001ACB RID: 6859
		[DispId(1665)]
		bool Has3DEffect { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C9F RID: 3231
		// (get) Token: 0x06001ACC RID: 6860
		// (set) Token: 0x06001ACD RID: 6861
		[DispId(2649)]
		double PictureUnit2 { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CA0 RID: 3232
		// (get) Token: 0x06001ACE RID: 6862
		[DispId(116)]
		ChartFormat Format { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
