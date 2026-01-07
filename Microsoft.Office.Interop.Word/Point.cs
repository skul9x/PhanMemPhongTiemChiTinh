using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020002FC RID: 764
	[Guid("8A342FA0-5831-4B5E-82E1-003D0A0C635D")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Point
	{
		// Token: 0x170012A2 RID: 4770
		// (get) Token: 0x060023C6 RID: 9158
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170012A3 RID: 4771
		// (get) Token: 0x060023C7 RID: 9159
		[DispId(128)]
		ChartBorder Border { [DispId(128)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060023C8 RID: 9160
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearFormats();

		// Token: 0x060023C9 RID: 9161
		[DispId(551)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Copy();

		// Token: 0x170012A4 RID: 4772
		// (get) Token: 0x060023CA RID: 9162
		[DispId(158)]
		DataLabel DataLabel { [DispId(158)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060023CB RID: 9163
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x170012A5 RID: 4773
		// (get) Token: 0x060023CC RID: 9164
		// (set) Token: 0x060023CD RID: 9165
		[DispId(182)]
		int Explosion { [DispId(182)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(182)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012A6 RID: 4774
		// (get) Token: 0x060023CE RID: 9166
		// (set) Token: 0x060023CF RID: 9167
		[DispId(77)]
		bool HasDataLabel { [DispId(77)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(77)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012A7 RID: 4775
		// (get) Token: 0x060023D0 RID: 9168
		[DispId(129)]
		Interior Interior { [DispId(129)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170012A8 RID: 4776
		// (get) Token: 0x060023D1 RID: 9169
		// (set) Token: 0x060023D2 RID: 9170
		[DispId(132)]
		bool InvertIfNegative { [DispId(132)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(132)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012A9 RID: 4777
		// (get) Token: 0x060023D3 RID: 9171
		// (set) Token: 0x060023D4 RID: 9172
		[DispId(73)]
		int MarkerBackgroundColor { [DispId(73)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(73)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012AA RID: 4778
		// (get) Token: 0x060023D5 RID: 9173
		// (set) Token: 0x060023D6 RID: 9174
		[DispId(74)]
		XlColorIndex MarkerBackgroundColorIndex { [DispId(74)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(74)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012AB RID: 4779
		// (get) Token: 0x060023D7 RID: 9175
		// (set) Token: 0x060023D8 RID: 9176
		[DispId(75)]
		int MarkerForegroundColor { [DispId(75)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(75)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012AC RID: 4780
		// (get) Token: 0x060023D9 RID: 9177
		// (set) Token: 0x060023DA RID: 9178
		[DispId(76)]
		XlColorIndex MarkerForegroundColorIndex { [DispId(76)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(76)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012AD RID: 4781
		// (get) Token: 0x060023DB RID: 9179
		// (set) Token: 0x060023DC RID: 9180
		[DispId(231)]
		int MarkerSize { [DispId(231)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(231)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012AE RID: 4782
		// (get) Token: 0x060023DD RID: 9181
		// (set) Token: 0x060023DE RID: 9182
		[DispId(72)]
		XlMarkerStyle MarkerStyle { [DispId(72)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(72)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060023DF RID: 9183
		[DispId(211)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Paste();

		// Token: 0x170012AF RID: 4783
		// (get) Token: 0x060023E0 RID: 9184
		// (set) Token: 0x060023E1 RID: 9185
		[DispId(161)]
		XlChartPictureType PictureType { [DispId(161)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(161)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012B0 RID: 4784
		// (get) Token: 0x060023E2 RID: 9186
		// (set) Token: 0x060023E3 RID: 9187
		[DispId(162)]
		double PictureUnit { [TypeLibFunc(64)] [DispId(162)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(162)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060023E4 RID: 9188
		[DispId(235)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x170012B1 RID: 4785
		// (get) Token: 0x060023E5 RID: 9189
		// (set) Token: 0x060023E6 RID: 9190
		[DispId(1659)]
		bool ApplyPictToSides { [DispId(1659)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1659)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012B2 RID: 4786
		// (get) Token: 0x060023E7 RID: 9191
		// (set) Token: 0x060023E8 RID: 9192
		[DispId(1660)]
		bool ApplyPictToFront { [DispId(1660)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1660)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012B3 RID: 4787
		// (get) Token: 0x060023E9 RID: 9193
		// (set) Token: 0x060023EA RID: 9194
		[DispId(1661)]
		bool ApplyPictToEnd { [DispId(1661)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1661)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012B4 RID: 4788
		// (get) Token: 0x060023EB RID: 9195
		// (set) Token: 0x060023EC RID: 9196
		[DispId(103)]
		bool Shadow { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012B5 RID: 4789
		// (get) Token: 0x060023ED RID: 9197
		// (set) Token: 0x060023EE RID: 9198
		[DispId(1662)]
		bool SecondaryPlot { [DispId(1662)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1662)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012B6 RID: 4790
		// (get) Token: 0x060023EF RID: 9199
		[DispId(1663)]
		ChartFillFormat Fill { [TypeLibFunc(64)] [DispId(1663)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060023F0 RID: 9200
		[DispId(1922)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ApplyDataLabels([In] XlDataLabelsType Type = XlDataLabelsType.xlDataLabelsShowValue, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LegendKey, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HasLeaderLines, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowSeriesName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowCategoryName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowValue, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowPercentage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowBubbleSize, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Separator);

		// Token: 0x170012B7 RID: 4791
		// (get) Token: 0x060023F1 RID: 9201
		// (set) Token: 0x060023F2 RID: 9202
		[DispId(1665)]
		bool Has3DEffect { [DispId(1665)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1665)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012B8 RID: 4792
		// (get) Token: 0x060023F3 RID: 9203
		[DispId(1610743854)]
		ChartFormat Format { [DispId(1610743854)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170012B9 RID: 4793
		// (get) Token: 0x060023F4 RID: 9204
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170012BA RID: 4794
		// (get) Token: 0x060023F5 RID: 9205
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170012BB RID: 4795
		// (get) Token: 0x060023F6 RID: 9206
		// (set) Token: 0x060023F7 RID: 9207
		[DispId(2649)]
		double PictureUnit2 { [DispId(2649)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2649)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012BC RID: 4796
		// (get) Token: 0x060023F8 RID: 9208
		[DispId(2652)]
		double Height { [DispId(2652)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170012BD RID: 4797
		// (get) Token: 0x060023F9 RID: 9209
		[DispId(2653)]
		double Width { [DispId(2653)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170012BE RID: 4798
		// (get) Token: 0x060023FA RID: 9210
		[DispId(2655)]
		double Top { [DispId(2655)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170012BF RID: 4799
		// (get) Token: 0x060023FB RID: 9211
		[DispId(2654)]
		double Left { [DispId(2654)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170012C0 RID: 4800
		// (get) Token: 0x060023FC RID: 9212
		[DispId(2651)]
		string Name { [DispId(2651)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x060023FD RID: 9213
		[DispId(2656)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		double PieSliceLocation([In] XlPieSliceLocation loc, [In] XlPieSliceIndex Index = XlPieSliceIndex.xlOuterCenterPoint);
	}
}
