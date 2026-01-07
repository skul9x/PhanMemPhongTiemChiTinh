using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020002F9 RID: 761
	[Guid("D8252C5E-EB9F-4D74-AA72-C178B128FAC4")]
	[TypeLibType(4288)]
	[ComImport]
	public interface DataLabels : IEnumerable
	{
		// Token: 0x17001258 RID: 4696
		// (get) Token: 0x06002346 RID: 9030
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001259 RID: 4697
		// (get) Token: 0x06002347 RID: 9031
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06002348 RID: 9032
		[DispId(235)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x1700125A RID: 4698
		// (get) Token: 0x06002349 RID: 9033
		[DispId(128)]
		ChartBorder Border { [TypeLibFunc(64)] [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600234A RID: 9034
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x1700125B RID: 4699
		// (get) Token: 0x0600234B RID: 9035
		[DispId(129)]
		Interior Interior { [DispId(129)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700125C RID: 4700
		// (get) Token: 0x0600234C RID: 9036
		[DispId(1663)]
		ChartFillFormat Fill { [TypeLibFunc(64)] [DispId(1663)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700125D RID: 4701
		// (get) Token: 0x0600234D RID: 9037
		[DispId(146)]
		ChartFont Font { [TypeLibFunc(64)] [DispId(146)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700125E RID: 4702
		// (get) Token: 0x0600234E RID: 9038
		// (set) Token: 0x0600234F RID: 9039
		[DispId(136)]
		object HorizontalAlignment { [DispId(136)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(136)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700125F RID: 4703
		// (get) Token: 0x06002350 RID: 9040
		// (set) Token: 0x06002351 RID: 9041
		[DispId(134)]
		object Orientation { [DispId(134)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(134)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001260 RID: 4704
		// (get) Token: 0x06002352 RID: 9042
		// (set) Token: 0x06002353 RID: 9043
		[DispId(103)]
		bool Shadow { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001261 RID: 4705
		// (get) Token: 0x06002354 RID: 9044
		// (set) Token: 0x06002355 RID: 9045
		[DispId(137)]
		object VerticalAlignment { [DispId(137)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(137)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001262 RID: 4706
		// (get) Token: 0x06002356 RID: 9046
		// (set) Token: 0x06002357 RID: 9047
		[DispId(975)]
		int ReadingOrder { [DispId(975)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(975)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001263 RID: 4707
		// (get) Token: 0x06002358 RID: 9048
		// (set) Token: 0x06002359 RID: 9049
		[DispId(1525)]
		object AutoScaleFont { [DispId(1525)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1525)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001264 RID: 4708
		// (get) Token: 0x0600235A RID: 9050
		// (set) Token: 0x0600235B RID: 9051
		[DispId(135)]
		bool AutoText { [DispId(135)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(135)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001265 RID: 4709
		// (get) Token: 0x0600235C RID: 9052
		// (set) Token: 0x0600235D RID: 9053
		[DispId(193)]
		string NumberFormat { [DispId(193)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(193)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001266 RID: 4710
		// (get) Token: 0x0600235E RID: 9054
		// (set) Token: 0x0600235F RID: 9055
		[DispId(194)]
		bool NumberFormatLinked { [DispId(194)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(194)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001267 RID: 4711
		// (get) Token: 0x06002360 RID: 9056
		// (set) Token: 0x06002361 RID: 9057
		[DispId(1097)]
		object NumberFormatLocal { [DispId(1097)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1097)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001268 RID: 4712
		// (get) Token: 0x06002362 RID: 9058
		// (set) Token: 0x06002363 RID: 9059
		[DispId(171)]
		bool ShowLegendKey { [DispId(171)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(171)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001269 RID: 4713
		// (get) Token: 0x06002364 RID: 9060
		// (set) Token: 0x06002365 RID: 9061
		[DispId(108)]
		object Type { [DispId(108)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(108)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700126A RID: 4714
		// (get) Token: 0x06002366 RID: 9062
		// (set) Token: 0x06002367 RID: 9063
		[DispId(133)]
		XlDataLabelPosition Position { [DispId(133)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(133)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700126B RID: 4715
		// (get) Token: 0x06002368 RID: 9064
		// (set) Token: 0x06002369 RID: 9065
		[DispId(2022)]
		bool ShowSeriesName { [DispId(2022)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2022)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700126C RID: 4716
		// (get) Token: 0x0600236A RID: 9066
		// (set) Token: 0x0600236B RID: 9067
		[DispId(2023)]
		bool ShowCategoryName { [DispId(2023)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2023)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700126D RID: 4717
		// (get) Token: 0x0600236C RID: 9068
		// (set) Token: 0x0600236D RID: 9069
		[DispId(2024)]
		bool ShowValue { [DispId(2024)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2024)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700126E RID: 4718
		// (get) Token: 0x0600236E RID: 9070
		// (set) Token: 0x0600236F RID: 9071
		[DispId(2025)]
		bool ShowPercentage { [DispId(2025)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2025)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700126F RID: 4719
		// (get) Token: 0x06002370 RID: 9072
		// (set) Token: 0x06002371 RID: 9073
		[DispId(2026)]
		bool ShowBubbleSize { [DispId(2026)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2026)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001270 RID: 4720
		// (get) Token: 0x06002372 RID: 9074
		// (set) Token: 0x06002373 RID: 9075
		[DispId(2027)]
		object Separator { [DispId(2027)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(2027)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001271 RID: 4721
		// (get) Token: 0x06002374 RID: 9076
		[DispId(118)]
		int Count { [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001272 RID: 4722
		[DispId(0)]
		DataLabel this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06002376 RID: 9078
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17001273 RID: 4723
		// (get) Token: 0x06002377 RID: 9079
		[DispId(1610743858)]
		ChartFormat Format { [DispId(1610743858)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001274 RID: 4724
		// (get) Token: 0x06002378 RID: 9080
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001275 RID: 4725
		// (get) Token: 0x06002379 RID: 9081
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600237A RID: 9082
		[DispId(1610743861)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		DataLabel _Default([MarshalAs(UnmanagedType.Struct)] [In] object Index);
	}
}
