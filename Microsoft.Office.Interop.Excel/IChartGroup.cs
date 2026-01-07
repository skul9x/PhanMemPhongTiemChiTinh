using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000186 RID: 390
	[Guid("00020859-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IChartGroup
	{
		// Token: 0x17000C5D RID: 3165
		// (get) Token: 0x06001A55 RID: 6741
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C5E RID: 3166
		// (get) Token: 0x06001A56 RID: 6742
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C5F RID: 3167
		// (get) Token: 0x06001A57 RID: 6743
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000C60 RID: 3168
		// (get) Token: 0x06001A58 RID: 6744
		// (set) Token: 0x06001A59 RID: 6745
		[DispId(47)]
		XlAxisGroup AxisGroup { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C61 RID: 3169
		// (get) Token: 0x06001A5A RID: 6746
		// (set) Token: 0x06001A5B RID: 6747
		[DispId(1126)]
		int DoughnutHoleSize { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C62 RID: 3170
		// (get) Token: 0x06001A5C RID: 6748
		[DispId(141)]
		DownBars DownBars { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C63 RID: 3171
		// (get) Token: 0x06001A5D RID: 6749
		[DispId(142)]
		DropLines DropLines { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C64 RID: 3172
		// (get) Token: 0x06001A5E RID: 6750
		// (set) Token: 0x06001A5F RID: 6751
		[DispId(63)]
		int FirstSliceAngle { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C65 RID: 3173
		// (get) Token: 0x06001A60 RID: 6752
		// (set) Token: 0x06001A61 RID: 6753
		[DispId(51)]
		int GapWidth { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C66 RID: 3174
		// (get) Token: 0x06001A62 RID: 6754
		// (set) Token: 0x06001A63 RID: 6755
		[DispId(61)]
		bool HasDropLines { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C67 RID: 3175
		// (get) Token: 0x06001A64 RID: 6756
		// (set) Token: 0x06001A65 RID: 6757
		[DispId(62)]
		bool HasHiLoLines { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C68 RID: 3176
		// (get) Token: 0x06001A66 RID: 6758
		// (set) Token: 0x06001A67 RID: 6759
		[DispId(64)]
		bool HasRadarAxisLabels { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C69 RID: 3177
		// (get) Token: 0x06001A68 RID: 6760
		// (set) Token: 0x06001A69 RID: 6761
		[DispId(65)]
		bool HasSeriesLines { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C6A RID: 3178
		// (get) Token: 0x06001A6A RID: 6762
		// (set) Token: 0x06001A6B RID: 6763
		[DispId(66)]
		bool HasUpDownBars { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C6B RID: 3179
		// (get) Token: 0x06001A6C RID: 6764
		[DispId(143)]
		HiLoLines HiLoLines { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C6C RID: 3180
		// (get) Token: 0x06001A6D RID: 6765
		[DispId(486)]
		int Index { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C6D RID: 3181
		// (get) Token: 0x06001A6E RID: 6766
		// (set) Token: 0x06001A6F RID: 6767
		[DispId(56)]
		int Overlap { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C6E RID: 3182
		// (get) Token: 0x06001A70 RID: 6768
		[DispId(144)]
		TickLabels RadarAxisLabels { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001A71 RID: 6769
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object SeriesCollection([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17000C6F RID: 3183
		// (get) Token: 0x06001A72 RID: 6770
		[DispId(145)]
		SeriesLines SeriesLines { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C70 RID: 3184
		// (get) Token: 0x06001A73 RID: 6771
		// (set) Token: 0x06001A74 RID: 6772
		[DispId(109)]
		int SubType { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C71 RID: 3185
		// (get) Token: 0x06001A75 RID: 6773
		// (set) Token: 0x06001A76 RID: 6774
		[DispId(108)]
		int Type { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C72 RID: 3186
		// (get) Token: 0x06001A77 RID: 6775
		[DispId(140)]
		UpBars UpBars { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C73 RID: 3187
		// (get) Token: 0x06001A78 RID: 6776
		// (set) Token: 0x06001A79 RID: 6777
		[DispId(60)]
		bool VaryByCategories { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C74 RID: 3188
		// (get) Token: 0x06001A7A RID: 6778
		// (set) Token: 0x06001A7B RID: 6779
		[DispId(1652)]
		XlSizeRepresents SizeRepresents { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C75 RID: 3189
		// (get) Token: 0x06001A7C RID: 6780
		// (set) Token: 0x06001A7D RID: 6781
		[DispId(1653)]
		int BubbleScale { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C76 RID: 3190
		// (get) Token: 0x06001A7E RID: 6782
		// (set) Token: 0x06001A7F RID: 6783
		[DispId(1654)]
		bool ShowNegativeBubbles { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C77 RID: 3191
		// (get) Token: 0x06001A80 RID: 6784
		// (set) Token: 0x06001A81 RID: 6785
		[DispId(1655)]
		XlChartSplitType SplitType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C78 RID: 3192
		// (get) Token: 0x06001A82 RID: 6786
		// (set) Token: 0x06001A83 RID: 6787
		[DispId(1656)]
		object SplitValue { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000C79 RID: 3193
		// (get) Token: 0x06001A84 RID: 6788
		// (set) Token: 0x06001A85 RID: 6789
		[DispId(1657)]
		int SecondPlotSize { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C7A RID: 3194
		// (get) Token: 0x06001A86 RID: 6790
		// (set) Token: 0x06001A87 RID: 6791
		[DispId(1658)]
		bool Has3DShading { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
