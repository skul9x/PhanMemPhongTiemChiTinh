using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020002F5 RID: 757
	[Guid("40810760-068A-4486-BEC9-8EA58C7029F5")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Series
	{
		// Token: 0x1700120B RID: 4619
		// (get) Token: 0x060022B4 RID: 8884
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700120C RID: 4620
		// (get) Token: 0x060022B5 RID: 8885
		// (set) Token: 0x060022B6 RID: 8886
		[DispId(47)]
		XlAxisGroup AxisGroup { [DispId(47)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(47)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700120D RID: 4621
		// (get) Token: 0x060022B7 RID: 8887
		[DispId(128)]
		ChartBorder Border { [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060022B8 RID: 8888
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearFormats();

		// Token: 0x060022B9 RID: 8889
		[DispId(551)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Copy();

		// Token: 0x060022BA RID: 8890
		[DispId(157)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object DataLabels([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x060022BB RID: 8891
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x060022BC RID: 8892
		[DispId(152)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ErrorBar([In] XlErrorBarDirection Direction, [In] XlErrorBarInclude Include, [In] XlErrorBarType Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Amount, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object MinusValues);

		// Token: 0x1700120E RID: 4622
		// (get) Token: 0x060022BD RID: 8893
		[DispId(159)]
		ErrorBars ErrorBars { [DispId(159)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700120F RID: 4623
		// (get) Token: 0x060022BE RID: 8894
		// (set) Token: 0x060022BF RID: 8895
		[DispId(182)]
		int Explosion { [DispId(182)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(182)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001210 RID: 4624
		// (get) Token: 0x060022C0 RID: 8896
		// (set) Token: 0x060022C1 RID: 8897
		[DispId(261)]
		string Formula { [DispId(261)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(261)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001211 RID: 4625
		// (get) Token: 0x060022C2 RID: 8898
		// (set) Token: 0x060022C3 RID: 8899
		[DispId(263)]
		string FormulaLocal { [DispId(263)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(263)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001212 RID: 4626
		// (get) Token: 0x060022C4 RID: 8900
		// (set) Token: 0x060022C5 RID: 8901
		[DispId(264)]
		string FormulaR1C1 { [DispId(264)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(264)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001213 RID: 4627
		// (get) Token: 0x060022C6 RID: 8902
		// (set) Token: 0x060022C7 RID: 8903
		[DispId(265)]
		string FormulaR1C1Local { [DispId(265)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(265)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001214 RID: 4628
		// (get) Token: 0x060022C8 RID: 8904
		// (set) Token: 0x060022C9 RID: 8905
		[DispId(78)]
		bool HasDataLabels { [DispId(78)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(78)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001215 RID: 4629
		// (get) Token: 0x060022CA RID: 8906
		// (set) Token: 0x060022CB RID: 8907
		[DispId(160)]
		bool HasErrorBars { [DispId(160)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(160)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001216 RID: 4630
		// (get) Token: 0x060022CC RID: 8908
		[DispId(129)]
		Interior Interior { [TypeLibFunc(64)] [DispId(129)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001217 RID: 4631
		// (get) Token: 0x060022CD RID: 8909
		[DispId(1663)]
		ChartFillFormat Fill { [TypeLibFunc(64)] [DispId(1663)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001218 RID: 4632
		// (get) Token: 0x060022CE RID: 8910
		// (set) Token: 0x060022CF RID: 8911
		[DispId(132)]
		bool InvertIfNegative { [DispId(132)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(132)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001219 RID: 4633
		// (get) Token: 0x060022D0 RID: 8912
		// (set) Token: 0x060022D1 RID: 8913
		[DispId(73)]
		int MarkerBackgroundColor { [DispId(73)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(73)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700121A RID: 4634
		// (get) Token: 0x060022D2 RID: 8914
		// (set) Token: 0x060022D3 RID: 8915
		[DispId(74)]
		XlColorIndex MarkerBackgroundColorIndex { [DispId(74)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(74)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700121B RID: 4635
		// (get) Token: 0x060022D4 RID: 8916
		// (set) Token: 0x060022D5 RID: 8917
		[DispId(75)]
		int MarkerForegroundColor { [DispId(75)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(75)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700121C RID: 4636
		// (get) Token: 0x060022D6 RID: 8918
		// (set) Token: 0x060022D7 RID: 8919
		[DispId(76)]
		XlColorIndex MarkerForegroundColorIndex { [DispId(76)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(76)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700121D RID: 4637
		// (get) Token: 0x060022D8 RID: 8920
		// (set) Token: 0x060022D9 RID: 8921
		[DispId(231)]
		int MarkerSize { [DispId(231)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(231)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700121E RID: 4638
		// (get) Token: 0x060022DA RID: 8922
		// (set) Token: 0x060022DB RID: 8923
		[DispId(72)]
		XlMarkerStyle MarkerStyle { [DispId(72)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(72)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700121F RID: 4639
		// (get) Token: 0x060022DC RID: 8924
		// (set) Token: 0x060022DD RID: 8925
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060022DE RID: 8926
		[DispId(211)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Paste();

		// Token: 0x17001220 RID: 4640
		// (get) Token: 0x060022DF RID: 8927
		// (set) Token: 0x060022E0 RID: 8928
		[DispId(161)]
		XlChartPictureType PictureType { [DispId(161)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(161)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001221 RID: 4641
		// (get) Token: 0x060022E1 RID: 8929
		// (set) Token: 0x060022E2 RID: 8930
		[DispId(162)]
		double PictureUnit { [DispId(162)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(162)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001222 RID: 4642
		// (get) Token: 0x060022E3 RID: 8931
		// (set) Token: 0x060022E4 RID: 8932
		[DispId(228)]
		int PlotOrder { [DispId(228)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(228)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060022E5 RID: 8933
		[DispId(70)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Points([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x060022E6 RID: 8934
		[DispId(235)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17001223 RID: 4643
		// (get) Token: 0x060022E7 RID: 8935
		// (set) Token: 0x060022E8 RID: 8936
		[DispId(163)]
		bool Smooth { [DispId(163)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(163)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060022E9 RID: 8937
		[DispId(154)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Trendlines([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17001224 RID: 4644
		// (get) Token: 0x060022EA RID: 8938
		// (set) Token: 0x060022EB RID: 8939
		[DispId(108)]
		int Type { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001225 RID: 4645
		// (get) Token: 0x060022EC RID: 8940
		// (set) Token: 0x060022ED RID: 8941
		[DispId(1400)]
		XlChartType ChartType { [DispId(1400)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1400)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060022EE RID: 8942
		[TypeLibFunc(64)]
		[DispId(1401)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ApplyCustomType([In] XlChartType ChartType);

		// Token: 0x17001226 RID: 4646
		// (get) Token: 0x060022EF RID: 8943
		// (set) Token: 0x060022F0 RID: 8944
		[DispId(164)]
		object Values { [DispId(164)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(164)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001227 RID: 4647
		// (get) Token: 0x060022F1 RID: 8945
		// (set) Token: 0x060022F2 RID: 8946
		[DispId(1111)]
		object XValues { [DispId(1111)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1111)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001228 RID: 4648
		// (get) Token: 0x060022F3 RID: 8947
		// (set) Token: 0x060022F4 RID: 8948
		[DispId(1664)]
		object BubbleSizes { [DispId(1664)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1664)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001229 RID: 4649
		// (get) Token: 0x060022F5 RID: 8949
		// (set) Token: 0x060022F6 RID: 8950
		[DispId(1403)]
		XlBarShape BarShape { [DispId(1403)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1403)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700122A RID: 4650
		// (get) Token: 0x060022F7 RID: 8951
		// (set) Token: 0x060022F8 RID: 8952
		[DispId(1659)]
		bool ApplyPictToSides { [DispId(1659)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1659)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700122B RID: 4651
		// (get) Token: 0x060022F9 RID: 8953
		// (set) Token: 0x060022FA RID: 8954
		[DispId(1660)]
		bool ApplyPictToFront { [DispId(1660)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1660)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700122C RID: 4652
		// (get) Token: 0x060022FB RID: 8955
		// (set) Token: 0x060022FC RID: 8956
		[DispId(1661)]
		bool ApplyPictToEnd { [DispId(1661)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1661)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700122D RID: 4653
		// (get) Token: 0x060022FD RID: 8957
		// (set) Token: 0x060022FE RID: 8958
		[DispId(1665)]
		bool Has3DEffect { [DispId(1665)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1665)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700122E RID: 4654
		// (get) Token: 0x060022FF RID: 8959
		// (set) Token: 0x06002300 RID: 8960
		[DispId(103)]
		bool Shadow { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700122F RID: 4655
		// (get) Token: 0x06002301 RID: 8961
		// (set) Token: 0x06002302 RID: 8962
		[DispId(1394)]
		bool HasLeaderLines { [DispId(1394)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1394)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001230 RID: 4656
		// (get) Token: 0x06002303 RID: 8963
		[DispId(1666)]
		LeaderLines LeaderLines { [DispId(1666)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002304 RID: 8964
		[DispId(1922)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ApplyDataLabels([In] XlDataLabelsType Type = XlDataLabelsType.xlDataLabelsShowValue, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LegendKey, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HasLeaderLines, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowSeriesName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowCategoryName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowValue, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowPercentage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowBubbleSize, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Separator);

		// Token: 0x17001231 RID: 4657
		// (get) Token: 0x06002305 RID: 8965
		[DispId(1610743890)]
		ChartFormat Format { [DispId(1610743890)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001232 RID: 4658
		// (get) Token: 0x06002306 RID: 8966
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001233 RID: 4659
		// (get) Token: 0x06002307 RID: 8967
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001234 RID: 4660
		// (get) Token: 0x06002308 RID: 8968
		// (set) Token: 0x06002309 RID: 8969
		[DispId(2649)]
		double PictureUnit2 { [DispId(2649)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2649)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001235 RID: 4661
		// (get) Token: 0x0600230A RID: 8970
		[DispId(1924)]
		int PlotColorIndex { [DispId(1924)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001236 RID: 4662
		// (get) Token: 0x0600230B RID: 8971
		// (set) Token: 0x0600230C RID: 8972
		[DispId(2884)]
		int InvertColor { [DispId(2884)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2884)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001237 RID: 4663
		// (get) Token: 0x0600230D RID: 8973
		// (set) Token: 0x0600230E RID: 8974
		[DispId(2885)]
		XlColorIndex InvertColorIndex { [DispId(2885)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2885)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
