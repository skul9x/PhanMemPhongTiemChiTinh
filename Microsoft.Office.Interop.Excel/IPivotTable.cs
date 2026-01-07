using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000126 RID: 294
	[DefaultMember("_Default")]
	[Guid("00020872-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IPivotTable
	{
		// Token: 0x170004B5 RID: 1205
		// (get) Token: 0x06000A82 RID: 2690
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004B6 RID: 1206
		// (get) Token: 0x06000A83 RID: 2691
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004B7 RID: 1207
		// (get) Token: 0x06000A84 RID: 2692
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000A85 RID: 2693
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object AddFields([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RowFields, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnFields, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PageFields, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AddToTable);

		// Token: 0x170004B8 RID: 1208
		// (get) Token: 0x06000A86 RID: 2694
		[DispId(713)]
		object ColumnFields { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170004B9 RID: 1209
		// (get) Token: 0x06000A87 RID: 2695
		// (set) Token: 0x06000A88 RID: 2696
		[DispId(694)]
		bool ColumnGrand { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004BA RID: 1210
		// (get) Token: 0x06000A89 RID: 2697
		[DispId(702)]
		Range ColumnRange { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000A8A RID: 2698
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ShowPages([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PageField);

		// Token: 0x170004BB RID: 1211
		// (get) Token: 0x06000A8B RID: 2699
		[DispId(705)]
		Range DataBodyRange { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004BC RID: 1212
		// (get) Token: 0x06000A8C RID: 2700
		[DispId(715)]
		object DataFields { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170004BD RID: 1213
		// (get) Token: 0x06000A8D RID: 2701
		[DispId(704)]
		Range DataLabelRange { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004BE RID: 1214
		// (get) Token: 0x06000A8E RID: 2702
		// (set) Token: 0x06000A8F RID: 2703
		[DispId(0)]
		[IndexerName("_Default")]
		string _Default { [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004BF RID: 1215
		// (get) Token: 0x06000A90 RID: 2704
		// (set) Token: 0x06000A91 RID: 2705
		[DispId(695)]
		bool HasAutoFormat { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004C0 RID: 1216
		// (get) Token: 0x06000A92 RID: 2706
		[DispId(711)]
		object HiddenFields { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170004C1 RID: 1217
		// (get) Token: 0x06000A93 RID: 2707
		// (set) Token: 0x06000A94 RID: 2708
		[DispId(698)]
		string InnerDetail { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004C2 RID: 1218
		// (get) Token: 0x06000A95 RID: 2709
		// (set) Token: 0x06000A96 RID: 2710
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004C3 RID: 1219
		// (get) Token: 0x06000A97 RID: 2711
		[DispId(714)]
		object PageFields { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170004C4 RID: 1220
		// (get) Token: 0x06000A98 RID: 2712
		[DispId(703)]
		Range PageRange { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004C5 RID: 1221
		// (get) Token: 0x06000A99 RID: 2713
		[DispId(1482)]
		Range PageRangeCells { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000A9A RID: 2714
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object PivotFields([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x170004C6 RID: 1222
		// (get) Token: 0x06000A9B RID: 2715
		[DispId(696)]
		DateTime RefreshDate { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004C7 RID: 1223
		// (get) Token: 0x06000A9C RID: 2716
		[DispId(697)]
		string RefreshName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06000A9D RID: 2717
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool RefreshTable();

		// Token: 0x170004C8 RID: 1224
		// (get) Token: 0x06000A9E RID: 2718
		[DispId(712)]
		object RowFields { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170004C9 RID: 1225
		// (get) Token: 0x06000A9F RID: 2719
		// (set) Token: 0x06000AA0 RID: 2720
		[DispId(693)]
		bool RowGrand { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x06000AA1 RID: 2721
		[DispId(701)]
		Range RowRange { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004CB RID: 1227
		// (get) Token: 0x06000AA2 RID: 2722
		// (set) Token: 0x06000AA3 RID: 2723
		[DispId(692)]
		bool SaveData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004CC RID: 1228
		// (get) Token: 0x06000AA4 RID: 2724
		// (set) Token: 0x06000AA5 RID: 2725
		[DispId(686)]
		object SourceData { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170004CD RID: 1229
		// (get) Token: 0x06000AA6 RID: 2726
		[DispId(699)]
		Range TableRange1 { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004CE RID: 1230
		// (get) Token: 0x06000AA7 RID: 2727
		[DispId(700)]
		Range TableRange2 { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004CF RID: 1231
		// (get) Token: 0x06000AA8 RID: 2728
		// (set) Token: 0x06000AA9 RID: 2729
		[DispId(6)]
		string Value { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004D0 RID: 1232
		// (get) Token: 0x06000AAA RID: 2730
		[DispId(710)]
		object VisibleFields { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170004D1 RID: 1233
		// (get) Token: 0x06000AAB RID: 2731
		// (set) Token: 0x06000AAC RID: 2732
		[DispId(1483)]
		int CacheIndex { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000AAD RID: 2733
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		CalculatedFields CalculatedFields();

		// Token: 0x170004D2 RID: 1234
		// (get) Token: 0x06000AAE RID: 2734
		// (set) Token: 0x06000AAF RID: 2735
		[DispId(1485)]
		bool DisplayErrorString { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004D3 RID: 1235
		// (get) Token: 0x06000AB0 RID: 2736
		// (set) Token: 0x06000AB1 RID: 2737
		[DispId(1486)]
		bool DisplayNullString { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004D4 RID: 1236
		// (get) Token: 0x06000AB2 RID: 2738
		// (set) Token: 0x06000AB3 RID: 2739
		[DispId(1487)]
		bool EnableDrilldown { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004D5 RID: 1237
		// (get) Token: 0x06000AB4 RID: 2740
		// (set) Token: 0x06000AB5 RID: 2741
		[DispId(1488)]
		bool EnableFieldDialog { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004D6 RID: 1238
		// (get) Token: 0x06000AB6 RID: 2742
		// (set) Token: 0x06000AB7 RID: 2743
		[DispId(1489)]
		bool EnableWizard { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004D7 RID: 1239
		// (get) Token: 0x06000AB8 RID: 2744
		// (set) Token: 0x06000AB9 RID: 2745
		[DispId(1490)]
		string ErrorString { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06000ABA RID: 2746
		[MethodImpl(MethodImplOptions.InternalCall)]
		double GetData([MarshalAs(UnmanagedType.BStr)] [In] string Name);

		// Token: 0x06000ABB RID: 2747
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ListFormulas();

		// Token: 0x170004D8 RID: 1240
		// (get) Token: 0x06000ABC RID: 2748
		// (set) Token: 0x06000ABD RID: 2749
		[DispId(1493)]
		bool ManualUpdate { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004D9 RID: 1241
		// (get) Token: 0x06000ABE RID: 2750
		// (set) Token: 0x06000ABF RID: 2751
		[DispId(1494)]
		bool MergeLabels { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004DA RID: 1242
		// (get) Token: 0x06000AC0 RID: 2752
		// (set) Token: 0x06000AC1 RID: 2753
		[DispId(1495)]
		string NullString { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06000AC2 RID: 2754
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		PivotCache PivotCache();

		// Token: 0x170004DB RID: 1243
		// (get) Token: 0x06000AC3 RID: 2755
		[DispId(1497)]
		PivotFormulas PivotFormulas { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000AC4 RID: 2756
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PivotTableWizard([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SourceType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SourceData, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TableDestination, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TableName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RowGrand, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnGrand, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SaveData, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HasAutoFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AutoPage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Reserved, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object BackgroundQuery, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object OptimizeCache, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PageFieldOrder, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PageFieldWrapCount, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReadData, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Connection);

		// Token: 0x170004DC RID: 1244
		// (get) Token: 0x06000AC5 RID: 2757
		// (set) Token: 0x06000AC6 RID: 2758
		[DispId(1498)]
		bool SubtotalHiddenPageItems { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004DD RID: 1245
		// (get) Token: 0x06000AC7 RID: 2759
		// (set) Token: 0x06000AC8 RID: 2760
		[DispId(1429)]
		int PageFieldOrder { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004DE RID: 1246
		// (get) Token: 0x06000AC9 RID: 2761
		// (set) Token: 0x06000ACA RID: 2762
		[DispId(1499)]
		string PageFieldStyle { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004DF RID: 1247
		// (get) Token: 0x06000ACB RID: 2763
		// (set) Token: 0x06000ACC RID: 2764
		[DispId(1430)]
		int PageFieldWrapCount { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004E0 RID: 1248
		// (get) Token: 0x06000ACD RID: 2765
		// (set) Token: 0x06000ACE RID: 2766
		[DispId(1500)]
		bool PreserveFormatting { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000ACF RID: 2767
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void _PivotSelect([MarshalAs(UnmanagedType.BStr)] [In] string Name, [In] XlPTSelectionMode Mode = XlPTSelectionMode.xlDataAndLabel);

		// Token: 0x170004E1 RID: 1249
		// (get) Token: 0x06000AD0 RID: 2768
		// (set) Token: 0x06000AD1 RID: 2769
		[DispId(1502)]
		string PivotSelection { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004E2 RID: 1250
		// (get) Token: 0x06000AD2 RID: 2770
		// (set) Token: 0x06000AD3 RID: 2771
		[DispId(1503)]
		XlPTSelectionMode SelectionMode { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004E3 RID: 1251
		// (get) Token: 0x06000AD4 RID: 2772
		// (set) Token: 0x06000AD5 RID: 2773
		[DispId(1504)]
		string TableStyle { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004E4 RID: 1252
		// (get) Token: 0x06000AD6 RID: 2774
		// (set) Token: 0x06000AD7 RID: 2775
		[DispId(1505)]
		string Tag { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06000AD8 RID: 2776
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Update();

		// Token: 0x170004E5 RID: 1253
		// (get) Token: 0x06000AD9 RID: 2777
		// (set) Token: 0x06000ADA RID: 2778
		[DispId(1506)]
		string VacatedStyle { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06000ADB RID: 2779
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Format([In] XlPivotFormatType Format);

		// Token: 0x170004E6 RID: 1254
		// (get) Token: 0x06000ADC RID: 2780
		// (set) Token: 0x06000ADD RID: 2781
		[DispId(1838)]
		bool PrintTitles { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004E7 RID: 1255
		// (get) Token: 0x06000ADE RID: 2782
		[DispId(1839)]
		CubeFields CubeFields { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004E8 RID: 1256
		// (get) Token: 0x06000ADF RID: 2783
		// (set) Token: 0x06000AE0 RID: 2784
		[DispId(1840)]
		string GrandTotalName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004E9 RID: 1257
		// (get) Token: 0x06000AE1 RID: 2785
		// (set) Token: 0x06000AE2 RID: 2786
		[DispId(1841)]
		bool SmallGrid { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004EA RID: 1258
		// (get) Token: 0x06000AE3 RID: 2787
		// (set) Token: 0x06000AE4 RID: 2788
		[DispId(1842)]
		bool RepeatItemsOnEachPrintedPage { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004EB RID: 1259
		// (get) Token: 0x06000AE5 RID: 2789
		// (set) Token: 0x06000AE6 RID: 2790
		[DispId(1843)]
		bool TotalsAnnotation { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000AE7 RID: 2791
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PivotSelect([MarshalAs(UnmanagedType.BStr)] [In] string Name, [In] XlPTSelectionMode Mode = XlPTSelectionMode.xlDataAndLabel, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object UseStandardName);

		// Token: 0x170004EC RID: 1260
		// (get) Token: 0x06000AE8 RID: 2792
		// (set) Token: 0x06000AE9 RID: 2793
		[DispId(2089)]
		string PivotSelectionStandard { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06000AEA RID: 2794
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range GetPivotData([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DataField, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Field1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Item1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Field2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Item2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Field3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Item3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Field4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Item4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Field5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Item5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Field6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Item6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Field7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Item7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Field8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Item8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Field9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Item9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Field10, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Item10, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Field11, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Item11, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Field12, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Item12, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Field13, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Item13, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Field14, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Item14);

		// Token: 0x170004ED RID: 1261
		// (get) Token: 0x06000AEB RID: 2795
		[DispId(2120)]
		PivotField DataPivotField { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004EE RID: 1262
		// (get) Token: 0x06000AEC RID: 2796
		// (set) Token: 0x06000AED RID: 2797
		[DispId(2121)]
		bool EnableDataValueEditing { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000AEE RID: 2798
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		PivotField AddDataField([MarshalAs(UnmanagedType.IDispatch)] [In] object Field, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Caption, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Function);

		// Token: 0x170004EF RID: 1263
		// (get) Token: 0x06000AEF RID: 2799
		[DispId(2123)]
		string MDX { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170004F0 RID: 1264
		// (get) Token: 0x06000AF0 RID: 2800
		// (set) Token: 0x06000AF1 RID: 2801
		[DispId(2124)]
		bool ViewCalculatedMembers { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004F1 RID: 1265
		// (get) Token: 0x06000AF2 RID: 2802
		[DispId(2125)]
		CalculatedMembers CalculatedMembers { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004F2 RID: 1266
		// (get) Token: 0x06000AF3 RID: 2803
		// (set) Token: 0x06000AF4 RID: 2804
		[DispId(2126)]
		bool DisplayImmediateItems { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000AF5 RID: 2805
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Dummy15([MarshalAs(UnmanagedType.Struct)] [In] object Arg1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg10, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg11, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg12, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg13, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg14, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg15, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg16, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg17, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg18, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg19, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg20, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg21, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg22, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg23, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg24, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg25, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg26, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg27, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg28, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg29, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg30);

		// Token: 0x170004F3 RID: 1267
		// (get) Token: 0x06000AF6 RID: 2806
		// (set) Token: 0x06000AF7 RID: 2807
		[DispId(2128)]
		bool EnableFieldList { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004F4 RID: 1268
		// (get) Token: 0x06000AF8 RID: 2808
		// (set) Token: 0x06000AF9 RID: 2809
		[DispId(2129)]
		bool VisualTotals { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004F5 RID: 1269
		// (get) Token: 0x06000AFA RID: 2810
		// (set) Token: 0x06000AFB RID: 2811
		[DispId(2130)]
		bool ShowPageMultipleItemLabel { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004F6 RID: 1270
		// (get) Token: 0x06000AFC RID: 2812
		[DispId(392)]
		XlPivotTableVersionList Version { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000AFD RID: 2813
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string CreateCubeFile([MarshalAs(UnmanagedType.BStr)] [In] string File, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Measures, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Levels, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Members, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Properties);

		// Token: 0x170004F7 RID: 1271
		// (get) Token: 0x06000AFE RID: 2814
		// (set) Token: 0x06000AFF RID: 2815
		[DispId(2136)]
		bool DisplayEmptyRow { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004F8 RID: 1272
		// (get) Token: 0x06000B00 RID: 2816
		// (set) Token: 0x06000B01 RID: 2817
		[DispId(2137)]
		bool DisplayEmptyColumn { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004F9 RID: 1273
		// (get) Token: 0x06000B02 RID: 2818
		// (set) Token: 0x06000B03 RID: 2819
		[DispId(2138)]
		bool ShowCellBackgroundFromOLAP { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004FA RID: 1274
		// (get) Token: 0x06000B04 RID: 2820
		[DispId(2546)]
		PivotAxis PivotColumnAxis { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004FB RID: 1275
		// (get) Token: 0x06000B05 RID: 2821
		[DispId(2547)]
		PivotAxis PivotRowAxis { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004FC RID: 1276
		// (get) Token: 0x06000B06 RID: 2822
		// (set) Token: 0x06000B07 RID: 2823
		[DispId(2548)]
		bool ShowDrillIndicators { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004FD RID: 1277
		// (get) Token: 0x06000B08 RID: 2824
		// (set) Token: 0x06000B09 RID: 2825
		[DispId(2549)]
		bool PrintDrillIndicators { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004FE RID: 1278
		// (get) Token: 0x06000B0A RID: 2826
		// (set) Token: 0x06000B0B RID: 2827
		[DispId(2550)]
		bool DisplayMemberPropertyTooltips { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004FF RID: 1279
		// (get) Token: 0x06000B0C RID: 2828
		// (set) Token: 0x06000B0D RID: 2829
		[DispId(2551)]
		bool DisplayContextTooltips { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000B0E RID: 2830
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ClearTable();

		// Token: 0x17000500 RID: 1280
		// (get) Token: 0x06000B0F RID: 2831
		// (set) Token: 0x06000B10 RID: 2832
		[DispId(2553)]
		int CompactRowIndent { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000501 RID: 1281
		// (get) Token: 0x06000B11 RID: 2833
		// (set) Token: 0x06000B12 RID: 2834
		[DispId(2554)]
		XlLayoutRowType LayoutRowDefault { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000502 RID: 1282
		// (get) Token: 0x06000B13 RID: 2835
		// (set) Token: 0x06000B14 RID: 2836
		[DispId(2555)]
		bool DisplayFieldCaptions { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000B15 RID: 2837
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RowAxisLayout([In] XlLayoutRowType RowLayout);

		// Token: 0x06000B16 RID: 2838
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SubtotalLocation([In] XlSubtototalLocationType Location);

		// Token: 0x17000503 RID: 1283
		// (get) Token: 0x06000B17 RID: 2839
		[DispId(2559)]
		PivotFilters ActiveFilters { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000504 RID: 1284
		// (get) Token: 0x06000B18 RID: 2840
		// (set) Token: 0x06000B19 RID: 2841
		[DispId(2560)]
		bool InGridDropZones { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000B1A RID: 2842
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ClearAllFilters();

		// Token: 0x17000505 RID: 1285
		// (get) Token: 0x06000B1B RID: 2843
		// (set) Token: 0x06000B1C RID: 2844
		[DispId(2562)]
		object TableStyle2 { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000506 RID: 1286
		// (get) Token: 0x06000B1D RID: 2845
		// (set) Token: 0x06000B1E RID: 2846
		[DispId(2563)]
		bool ShowTableStyleLastColumn { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000507 RID: 1287
		// (get) Token: 0x06000B1F RID: 2847
		// (set) Token: 0x06000B20 RID: 2848
		[DispId(2564)]
		bool ShowTableStyleRowStripes { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000508 RID: 1288
		// (get) Token: 0x06000B21 RID: 2849
		// (set) Token: 0x06000B22 RID: 2850
		[DispId(2565)]
		bool ShowTableStyleColumnStripes { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000509 RID: 1289
		// (get) Token: 0x06000B23 RID: 2851
		// (set) Token: 0x06000B24 RID: 2852
		[DispId(2566)]
		bool ShowTableStyleRowHeaders { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700050A RID: 1290
		// (get) Token: 0x06000B25 RID: 2853
		// (set) Token: 0x06000B26 RID: 2854
		[DispId(2567)]
		bool ShowTableStyleColumnHeaders { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000B27 RID: 2855
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ConvertToFormulas([In] bool ConvertFilters);

		// Token: 0x1700050B RID: 1291
		// (get) Token: 0x06000B28 RID: 2856
		// (set) Token: 0x06000B29 RID: 2857
		[DispId(2570)]
		bool AllowMultipleFilters { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700050C RID: 1292
		// (get) Token: 0x06000B2A RID: 2858
		// (set) Token: 0x06000B2B RID: 2859
		[DispId(2571)]
		string CompactLayoutRowHeader { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700050D RID: 1293
		// (get) Token: 0x06000B2C RID: 2860
		// (set) Token: 0x06000B2D RID: 2861
		[DispId(2572)]
		string CompactLayoutColumnHeader { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700050E RID: 1294
		// (get) Token: 0x06000B2E RID: 2862
		// (set) Token: 0x06000B2F RID: 2863
		[DispId(2573)]
		bool FieldListSortAscending { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700050F RID: 1295
		// (get) Token: 0x06000B30 RID: 2864
		// (set) Token: 0x06000B31 RID: 2865
		[DispId(2574)]
		bool SortUsingCustomLists { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000B32 RID: 2866
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ChangeConnection([MarshalAs(UnmanagedType.Interface)] [In] WorkbookConnection conn);

		// Token: 0x06000B33 RID: 2867
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ChangePivotCache([MarshalAs(UnmanagedType.Struct)] [In] object PivotCache);

		// Token: 0x17000510 RID: 1296
		// (get) Token: 0x06000B34 RID: 2868
		// (set) Token: 0x06000B35 RID: 2869
		[DispId(1397)]
		string Location { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
