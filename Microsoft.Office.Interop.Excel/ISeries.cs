using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200018B RID: 395
	[TypeLibType(4112)]
	[Guid("0002086B-0001-0000-C000-000000000046")]
	[ComImport]
	public interface ISeries
	{
		// Token: 0x17000CA1 RID: 3233
		// (get) Token: 0x06001ACF RID: 6863
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CA2 RID: 3234
		// (get) Token: 0x06001AD0 RID: 6864
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000CA3 RID: 3235
		// (get) Token: 0x06001AD1 RID: 6865
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001AD2 RID: 6866
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object _ApplyDataLabels([In] XlDataLabelsType Type = XlDataLabelsType.xlDataLabelsShowValue, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LegendKey, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HasLeaderLines);

		// Token: 0x17000CA4 RID: 3236
		// (get) Token: 0x06001AD3 RID: 6867
		// (set) Token: 0x06001AD4 RID: 6868
		[DispId(47)]
		XlAxisGroup AxisGroup { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CA5 RID: 3237
		// (get) Token: 0x06001AD5 RID: 6869
		[DispId(128)]
		Border Border { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001AD6 RID: 6870
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearFormats();

		// Token: 0x06001AD7 RID: 6871
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Copy();

		// Token: 0x06001AD8 RID: 6872
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object DataLabels([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06001AD9 RID: 6873
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x06001ADA RID: 6874
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ErrorBar([In] XlErrorBarDirection Direction, [In] XlErrorBarInclude Include, [In] XlErrorBarType Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Amount, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object MinusValues);

		// Token: 0x17000CA6 RID: 3238
		// (get) Token: 0x06001ADB RID: 6875
		[DispId(159)]
		ErrorBars ErrorBars { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CA7 RID: 3239
		// (get) Token: 0x06001ADC RID: 6876
		// (set) Token: 0x06001ADD RID: 6877
		[DispId(182)]
		int Explosion { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CA8 RID: 3240
		// (get) Token: 0x06001ADE RID: 6878
		// (set) Token: 0x06001ADF RID: 6879
		[DispId(261)]
		string Formula { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000CA9 RID: 3241
		// (get) Token: 0x06001AE0 RID: 6880
		// (set) Token: 0x06001AE1 RID: 6881
		[DispId(263)]
		string FormulaLocal { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000CAA RID: 3242
		// (get) Token: 0x06001AE2 RID: 6882
		// (set) Token: 0x06001AE3 RID: 6883
		[DispId(264)]
		string FormulaR1C1 { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000CAB RID: 3243
		// (get) Token: 0x06001AE4 RID: 6884
		// (set) Token: 0x06001AE5 RID: 6885
		[DispId(265)]
		string FormulaR1C1Local { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000CAC RID: 3244
		// (get) Token: 0x06001AE6 RID: 6886
		// (set) Token: 0x06001AE7 RID: 6887
		[DispId(78)]
		bool HasDataLabels { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CAD RID: 3245
		// (get) Token: 0x06001AE8 RID: 6888
		// (set) Token: 0x06001AE9 RID: 6889
		[DispId(160)]
		bool HasErrorBars { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CAE RID: 3246
		// (get) Token: 0x06001AEA RID: 6890
		[DispId(129)]
		Interior Interior { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CAF RID: 3247
		// (get) Token: 0x06001AEB RID: 6891
		[DispId(1663)]
		ChartFillFormat Fill { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CB0 RID: 3248
		// (get) Token: 0x06001AEC RID: 6892
		// (set) Token: 0x06001AED RID: 6893
		[DispId(132)]
		bool InvertIfNegative { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CB1 RID: 3249
		// (get) Token: 0x06001AEE RID: 6894
		// (set) Token: 0x06001AEF RID: 6895
		[DispId(73)]
		int MarkerBackgroundColor { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CB2 RID: 3250
		// (get) Token: 0x06001AF0 RID: 6896
		// (set) Token: 0x06001AF1 RID: 6897
		[DispId(74)]
		XlColorIndex MarkerBackgroundColorIndex { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CB3 RID: 3251
		// (get) Token: 0x06001AF2 RID: 6898
		// (set) Token: 0x06001AF3 RID: 6899
		[DispId(75)]
		int MarkerForegroundColor { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CB4 RID: 3252
		// (get) Token: 0x06001AF4 RID: 6900
		// (set) Token: 0x06001AF5 RID: 6901
		[DispId(76)]
		XlColorIndex MarkerForegroundColorIndex { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CB5 RID: 3253
		// (get) Token: 0x06001AF6 RID: 6902
		// (set) Token: 0x06001AF7 RID: 6903
		[DispId(231)]
		int MarkerSize { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CB6 RID: 3254
		// (get) Token: 0x06001AF8 RID: 6904
		// (set) Token: 0x06001AF9 RID: 6905
		[DispId(72)]
		XlMarkerStyle MarkerStyle { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CB7 RID: 3255
		// (get) Token: 0x06001AFA RID: 6906
		// (set) Token: 0x06001AFB RID: 6907
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06001AFC RID: 6908
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Paste();

		// Token: 0x17000CB8 RID: 3256
		// (get) Token: 0x06001AFD RID: 6909
		// (set) Token: 0x06001AFE RID: 6910
		[DispId(161)]
		XlChartPictureType PictureType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CB9 RID: 3257
		// (get) Token: 0x06001AFF RID: 6911
		// (set) Token: 0x06001B00 RID: 6912
		[DispId(162)]
		int PictureUnit { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CBA RID: 3258
		// (get) Token: 0x06001B01 RID: 6913
		// (set) Token: 0x06001B02 RID: 6914
		[DispId(228)]
		int PlotOrder { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001B03 RID: 6915
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Points([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06001B04 RID: 6916
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17000CBB RID: 3259
		// (get) Token: 0x06001B05 RID: 6917
		// (set) Token: 0x06001B06 RID: 6918
		[DispId(163)]
		bool Smooth { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001B07 RID: 6919
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Trendlines([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17000CBC RID: 3260
		// (get) Token: 0x06001B08 RID: 6920
		// (set) Token: 0x06001B09 RID: 6921
		[DispId(108)]
		int Type { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CBD RID: 3261
		// (get) Token: 0x06001B0A RID: 6922
		// (set) Token: 0x06001B0B RID: 6923
		[DispId(1400)]
		XlChartType ChartType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001B0C RID: 6924
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ApplyCustomType([In] XlChartType ChartType);

		// Token: 0x17000CBE RID: 3262
		// (get) Token: 0x06001B0D RID: 6925
		// (set) Token: 0x06001B0E RID: 6926
		[DispId(164)]
		object Values { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000CBF RID: 3263
		// (get) Token: 0x06001B0F RID: 6927
		// (set) Token: 0x06001B10 RID: 6928
		[DispId(1111)]
		object XValues { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000CC0 RID: 3264
		// (get) Token: 0x06001B11 RID: 6929
		// (set) Token: 0x06001B12 RID: 6930
		[DispId(1664)]
		object BubbleSizes { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000CC1 RID: 3265
		// (get) Token: 0x06001B13 RID: 6931
		// (set) Token: 0x06001B14 RID: 6932
		[DispId(1403)]
		XlBarShape BarShape { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CC2 RID: 3266
		// (get) Token: 0x06001B15 RID: 6933
		// (set) Token: 0x06001B16 RID: 6934
		[DispId(1659)]
		bool ApplyPictToSides { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CC3 RID: 3267
		// (get) Token: 0x06001B17 RID: 6935
		// (set) Token: 0x06001B18 RID: 6936
		[DispId(1660)]
		bool ApplyPictToFront { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CC4 RID: 3268
		// (get) Token: 0x06001B19 RID: 6937
		// (set) Token: 0x06001B1A RID: 6938
		[DispId(1661)]
		bool ApplyPictToEnd { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CC5 RID: 3269
		// (get) Token: 0x06001B1B RID: 6939
		// (set) Token: 0x06001B1C RID: 6940
		[DispId(1665)]
		bool Has3DEffect { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CC6 RID: 3270
		// (get) Token: 0x06001B1D RID: 6941
		// (set) Token: 0x06001B1E RID: 6942
		[DispId(103)]
		bool Shadow { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CC7 RID: 3271
		// (get) Token: 0x06001B1F RID: 6943
		// (set) Token: 0x06001B20 RID: 6944
		[DispId(1394)]
		bool HasLeaderLines { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CC8 RID: 3272
		// (get) Token: 0x06001B21 RID: 6945
		[DispId(1666)]
		LeaderLines LeaderLines { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001B22 RID: 6946
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ApplyDataLabels([In] XlDataLabelsType Type = XlDataLabelsType.xlDataLabelsShowValue, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LegendKey, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HasLeaderLines, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowSeriesName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowCategoryName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowValue, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowPercentage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowBubbleSize, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Separator);

		// Token: 0x17000CC9 RID: 3273
		// (get) Token: 0x06001B23 RID: 6947
		// (set) Token: 0x06001B24 RID: 6948
		[DispId(2649)]
		double PictureUnit2 { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CCA RID: 3274
		// (get) Token: 0x06001B25 RID: 6949
		[DispId(116)]
		ChartFormat Format { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
