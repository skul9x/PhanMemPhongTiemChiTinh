using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000242 RID: 578
	[InterfaceType(2)]
	[TypeLibType(4096)]
	[DefaultMember("_Default")]
	[Guid("00020872-0000-0000-C000-000000000046")]
	[ComImport]
	public interface PivotTable
	{
		// Token: 0x17001431 RID: 5169
		// (get) Token: 0x060028A5 RID: 10405
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001432 RID: 5170
		// (get) Token: 0x060028A6 RID: 10406
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001433 RID: 5171
		// (get) Token: 0x060028A7 RID: 10407
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060028A8 RID: 10408
		[DispId(708)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object AddFields([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RowFields, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnFields, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PageFields, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AddToTable);

		// Token: 0x17001434 RID: 5172
		// (get) Token: 0x060028A9 RID: 10409
		[DispId(713)]
		object ColumnFields { [DispId(713)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001435 RID: 5173
		// (get) Token: 0x060028AA RID: 10410
		// (set) Token: 0x060028AB RID: 10411
		[DispId(694)]
		bool ColumnGrand { [DispId(694)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(694)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001436 RID: 5174
		// (get) Token: 0x060028AC RID: 10412
		[DispId(702)]
		Range ColumnRange { [DispId(702)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060028AD RID: 10413
		[DispId(706)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ShowPages([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PageField);

		// Token: 0x17001437 RID: 5175
		// (get) Token: 0x060028AE RID: 10414
		[DispId(705)]
		Range DataBodyRange { [DispId(705)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001438 RID: 5176
		// (get) Token: 0x060028AF RID: 10415
		[DispId(715)]
		object DataFields { [DispId(715)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001439 RID: 5177
		// (get) Token: 0x060028B0 RID: 10416
		[DispId(704)]
		Range DataLabelRange { [DispId(704)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700143A RID: 5178
		// (get) Token: 0x060028B1 RID: 10417
		// (set) Token: 0x060028B2 RID: 10418
		[DispId(0)]
		[IndexerName("_Default")]
		string _Default { [DispId(0)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(1024)] [DispId(0)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700143B RID: 5179
		// (get) Token: 0x060028B3 RID: 10419
		// (set) Token: 0x060028B4 RID: 10420
		[DispId(695)]
		bool HasAutoFormat { [DispId(695)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(695)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700143C RID: 5180
		// (get) Token: 0x060028B5 RID: 10421
		[DispId(711)]
		object HiddenFields { [DispId(711)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700143D RID: 5181
		// (get) Token: 0x060028B6 RID: 10422
		// (set) Token: 0x060028B7 RID: 10423
		[DispId(698)]
		string InnerDetail { [DispId(698)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(698)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700143E RID: 5182
		// (get) Token: 0x060028B8 RID: 10424
		// (set) Token: 0x060028B9 RID: 10425
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700143F RID: 5183
		// (get) Token: 0x060028BA RID: 10426
		[DispId(714)]
		object PageFields { [DispId(714)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001440 RID: 5184
		// (get) Token: 0x060028BB RID: 10427
		[DispId(703)]
		Range PageRange { [DispId(703)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001441 RID: 5185
		// (get) Token: 0x060028BC RID: 10428
		[DispId(1482)]
		Range PageRangeCells { [DispId(1482)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060028BD RID: 10429
		[DispId(718)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object PivotFields([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17001442 RID: 5186
		// (get) Token: 0x060028BE RID: 10430
		[DispId(696)]
		DateTime RefreshDate { [DispId(696)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001443 RID: 5187
		// (get) Token: 0x060028BF RID: 10431
		[DispId(697)]
		string RefreshName { [DispId(697)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x060028C0 RID: 10432
		[DispId(717)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		bool RefreshTable();

		// Token: 0x17001444 RID: 5188
		// (get) Token: 0x060028C1 RID: 10433
		[DispId(712)]
		object RowFields { [DispId(712)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001445 RID: 5189
		// (get) Token: 0x060028C2 RID: 10434
		// (set) Token: 0x060028C3 RID: 10435
		[DispId(693)]
		bool RowGrand { [DispId(693)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(693)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001446 RID: 5190
		// (get) Token: 0x060028C4 RID: 10436
		[DispId(701)]
		Range RowRange { [DispId(701)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001447 RID: 5191
		// (get) Token: 0x060028C5 RID: 10437
		// (set) Token: 0x060028C6 RID: 10438
		[DispId(692)]
		bool SaveData { [DispId(692)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(692)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001448 RID: 5192
		// (get) Token: 0x060028C7 RID: 10439
		// (set) Token: 0x060028C8 RID: 10440
		[DispId(686)]
		object SourceData { [DispId(686)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(686)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001449 RID: 5193
		// (get) Token: 0x060028C9 RID: 10441
		[DispId(699)]
		Range TableRange1 { [DispId(699)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700144A RID: 5194
		// (get) Token: 0x060028CA RID: 10442
		[DispId(700)]
		Range TableRange2 { [DispId(700)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700144B RID: 5195
		// (get) Token: 0x060028CB RID: 10443
		// (set) Token: 0x060028CC RID: 10444
		[DispId(6)]
		string Value { [DispId(6)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(6)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700144C RID: 5196
		// (get) Token: 0x060028CD RID: 10445
		[DispId(710)]
		object VisibleFields { [DispId(710)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700144D RID: 5197
		// (get) Token: 0x060028CE RID: 10446
		// (set) Token: 0x060028CF RID: 10447
		[DispId(1483)]
		int CacheIndex { [DispId(1483)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1483)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060028D0 RID: 10448
		[DispId(1484)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		CalculatedFields CalculatedFields();

		// Token: 0x1700144E RID: 5198
		// (get) Token: 0x060028D1 RID: 10449
		// (set) Token: 0x060028D2 RID: 10450
		[DispId(1485)]
		bool DisplayErrorString { [DispId(1485)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1485)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700144F RID: 5199
		// (get) Token: 0x060028D3 RID: 10451
		// (set) Token: 0x060028D4 RID: 10452
		[DispId(1486)]
		bool DisplayNullString { [DispId(1486)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1486)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001450 RID: 5200
		// (get) Token: 0x060028D5 RID: 10453
		// (set) Token: 0x060028D6 RID: 10454
		[DispId(1487)]
		bool EnableDrilldown { [DispId(1487)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1487)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001451 RID: 5201
		// (get) Token: 0x060028D7 RID: 10455
		// (set) Token: 0x060028D8 RID: 10456
		[DispId(1488)]
		bool EnableFieldDialog { [DispId(1488)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1488)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001452 RID: 5202
		// (get) Token: 0x060028D9 RID: 10457
		// (set) Token: 0x060028DA RID: 10458
		[DispId(1489)]
		bool EnableWizard { [DispId(1489)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1489)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001453 RID: 5203
		// (get) Token: 0x060028DB RID: 10459
		// (set) Token: 0x060028DC RID: 10460
		[DispId(1490)]
		string ErrorString { [DispId(1490)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1490)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060028DD RID: 10461
		[DispId(1491)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		double GetData([MarshalAs(UnmanagedType.BStr)] [In] string Name);

		// Token: 0x060028DE RID: 10462
		[DispId(1492)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ListFormulas();

		// Token: 0x17001454 RID: 5204
		// (get) Token: 0x060028DF RID: 10463
		// (set) Token: 0x060028E0 RID: 10464
		[DispId(1493)]
		bool ManualUpdate { [DispId(1493)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1493)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001455 RID: 5205
		// (get) Token: 0x060028E1 RID: 10465
		// (set) Token: 0x060028E2 RID: 10466
		[DispId(1494)]
		bool MergeLabels { [DispId(1494)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1494)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001456 RID: 5206
		// (get) Token: 0x060028E3 RID: 10467
		// (set) Token: 0x060028E4 RID: 10468
		[DispId(1495)]
		string NullString { [DispId(1495)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1495)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060028E5 RID: 10469
		[DispId(1496)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		PivotCache PivotCache();

		// Token: 0x17001457 RID: 5207
		// (get) Token: 0x060028E6 RID: 10470
		[DispId(1497)]
		PivotFormulas PivotFormulas { [DispId(1497)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060028E7 RID: 10471
		[DispId(684)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void PivotTableWizard([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SourceType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SourceData, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TableDestination, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TableName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RowGrand, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnGrand, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SaveData, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HasAutoFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AutoPage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Reserved, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object BackgroundQuery, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object OptimizeCache, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PageFieldOrder, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PageFieldWrapCount, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReadData, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Connection);

		// Token: 0x17001458 RID: 5208
		// (get) Token: 0x060028E8 RID: 10472
		// (set) Token: 0x060028E9 RID: 10473
		[DispId(1498)]
		bool SubtotalHiddenPageItems { [DispId(1498)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1498)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001459 RID: 5209
		// (get) Token: 0x060028EA RID: 10474
		// (set) Token: 0x060028EB RID: 10475
		[DispId(1429)]
		int PageFieldOrder { [DispId(1429)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1429)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700145A RID: 5210
		// (get) Token: 0x060028EC RID: 10476
		// (set) Token: 0x060028ED RID: 10477
		[DispId(1499)]
		string PageFieldStyle { [DispId(1499)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1499)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700145B RID: 5211
		// (get) Token: 0x060028EE RID: 10478
		// (set) Token: 0x060028EF RID: 10479
		[DispId(1430)]
		int PageFieldWrapCount { [DispId(1430)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1430)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700145C RID: 5212
		// (get) Token: 0x060028F0 RID: 10480
		// (set) Token: 0x060028F1 RID: 10481
		[DispId(1500)]
		bool PreserveFormatting { [DispId(1500)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1500)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060028F2 RID: 10482
		[DispId(2087)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _PivotSelect([MarshalAs(UnmanagedType.BStr)] [In] string Name, [In] XlPTSelectionMode Mode = XlPTSelectionMode.xlDataAndLabel);

		// Token: 0x1700145D RID: 5213
		// (get) Token: 0x060028F3 RID: 10483
		// (set) Token: 0x060028F4 RID: 10484
		[DispId(1502)]
		string PivotSelection { [DispId(1502)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1502)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700145E RID: 5214
		// (get) Token: 0x060028F5 RID: 10485
		// (set) Token: 0x060028F6 RID: 10486
		[DispId(1503)]
		XlPTSelectionMode SelectionMode { [DispId(1503)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1503)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700145F RID: 5215
		// (get) Token: 0x060028F7 RID: 10487
		// (set) Token: 0x060028F8 RID: 10488
		[DispId(1504)]
		string TableStyle { [DispId(1504)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1504)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001460 RID: 5216
		// (get) Token: 0x060028F9 RID: 10489
		// (set) Token: 0x060028FA RID: 10490
		[DispId(1505)]
		string Tag { [DispId(1505)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1505)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060028FB RID: 10491
		[DispId(680)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Update();

		// Token: 0x17001461 RID: 5217
		// (get) Token: 0x060028FC RID: 10492
		// (set) Token: 0x060028FD RID: 10493
		[DispId(1506)]
		string VacatedStyle { [DispId(1506)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1506)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060028FE RID: 10494
		[DispId(116)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Format([In] XlPivotFormatType Format);

		// Token: 0x17001462 RID: 5218
		// (get) Token: 0x060028FF RID: 10495
		// (set) Token: 0x06002900 RID: 10496
		[DispId(1838)]
		bool PrintTitles { [DispId(1838)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1838)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001463 RID: 5219
		// (get) Token: 0x06002901 RID: 10497
		[DispId(1839)]
		CubeFields CubeFields { [DispId(1839)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001464 RID: 5220
		// (get) Token: 0x06002902 RID: 10498
		// (set) Token: 0x06002903 RID: 10499
		[DispId(1840)]
		string GrandTotalName { [DispId(1840)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1840)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001465 RID: 5221
		// (get) Token: 0x06002904 RID: 10500
		// (set) Token: 0x06002905 RID: 10501
		[DispId(1841)]
		bool SmallGrid { [DispId(1841)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1841)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001466 RID: 5222
		// (get) Token: 0x06002906 RID: 10502
		// (set) Token: 0x06002907 RID: 10503
		[DispId(1842)]
		bool RepeatItemsOnEachPrintedPage { [DispId(1842)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1842)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001467 RID: 5223
		// (get) Token: 0x06002908 RID: 10504
		// (set) Token: 0x06002909 RID: 10505
		[DispId(1843)]
		bool TotalsAnnotation { [DispId(1843)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1843)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600290A RID: 10506
		[DispId(1501)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void PivotSelect([MarshalAs(UnmanagedType.BStr)] [In] string Name, [In] XlPTSelectionMode Mode = XlPTSelectionMode.xlDataAndLabel, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object UseStandardName);

		// Token: 0x17001468 RID: 5224
		// (get) Token: 0x0600290B RID: 10507
		// (set) Token: 0x0600290C RID: 10508
		[DispId(2089)]
		string PivotSelectionStandard { [DispId(2089)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2089)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x0600290D RID: 10509
		[DispId(2090)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range GetPivotData([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DataField, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Field1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Item1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Field2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Item2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Field3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Item3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Field4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Item4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Field5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Item5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Field6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Item6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Field7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Item7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Field8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Item8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Field9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Item9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Field10, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Item10, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Field11, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Item11, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Field12, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Item12, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Field13, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Item13, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Field14, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Item14);

		// Token: 0x17001469 RID: 5225
		// (get) Token: 0x0600290E RID: 10510
		[DispId(2120)]
		PivotField DataPivotField { [DispId(2120)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700146A RID: 5226
		// (get) Token: 0x0600290F RID: 10511
		// (set) Token: 0x06002910 RID: 10512
		[DispId(2121)]
		bool EnableDataValueEditing { [DispId(2121)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2121)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002911 RID: 10513
		[DispId(2122)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		PivotField AddDataField([MarshalAs(UnmanagedType.IDispatch)] [In] object Field, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Caption, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Function);

		// Token: 0x1700146B RID: 5227
		// (get) Token: 0x06002912 RID: 10514
		[DispId(2123)]
		string MDX { [DispId(2123)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700146C RID: 5228
		// (get) Token: 0x06002913 RID: 10515
		// (set) Token: 0x06002914 RID: 10516
		[DispId(2124)]
		bool ViewCalculatedMembers { [DispId(2124)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2124)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700146D RID: 5229
		// (get) Token: 0x06002915 RID: 10517
		[DispId(2125)]
		CalculatedMembers CalculatedMembers { [DispId(2125)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700146E RID: 5230
		// (get) Token: 0x06002916 RID: 10518
		// (set) Token: 0x06002917 RID: 10519
		[DispId(2126)]
		bool DisplayImmediateItems { [DispId(2126)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2126)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002918 RID: 10520
		[TypeLibFunc(64)]
		[DispId(2127)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Dummy15([MarshalAs(UnmanagedType.Struct)] [In] object Arg1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg10, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg11, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg12, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg13, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg14, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg15, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg16, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg17, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg18, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg19, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg20, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg21, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg22, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg23, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg24, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg25, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg26, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg27, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg28, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg29, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg30);

		// Token: 0x1700146F RID: 5231
		// (get) Token: 0x06002919 RID: 10521
		// (set) Token: 0x0600291A RID: 10522
		[DispId(2128)]
		bool EnableFieldList { [DispId(2128)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2128)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001470 RID: 5232
		// (get) Token: 0x0600291B RID: 10523
		// (set) Token: 0x0600291C RID: 10524
		[DispId(2129)]
		bool VisualTotals { [DispId(2129)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2129)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001471 RID: 5233
		// (get) Token: 0x0600291D RID: 10525
		// (set) Token: 0x0600291E RID: 10526
		[DispId(2130)]
		bool ShowPageMultipleItemLabel { [DispId(2130)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2130)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001472 RID: 5234
		// (get) Token: 0x0600291F RID: 10527
		[DispId(392)]
		XlPivotTableVersionList Version { [DispId(392)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x06002920 RID: 10528
		[DispId(2131)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string CreateCubeFile([MarshalAs(UnmanagedType.BStr)] [In] string File, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Measures, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Levels, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Members, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Properties);

		// Token: 0x17001473 RID: 5235
		// (get) Token: 0x06002921 RID: 10529
		// (set) Token: 0x06002922 RID: 10530
		[DispId(2136)]
		bool DisplayEmptyRow { [DispId(2136)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2136)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001474 RID: 5236
		// (get) Token: 0x06002923 RID: 10531
		// (set) Token: 0x06002924 RID: 10532
		[DispId(2137)]
		bool DisplayEmptyColumn { [DispId(2137)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2137)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001475 RID: 5237
		// (get) Token: 0x06002925 RID: 10533
		// (set) Token: 0x06002926 RID: 10534
		[DispId(2138)]
		bool ShowCellBackgroundFromOLAP { [DispId(2138)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(2138)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001476 RID: 5238
		// (get) Token: 0x06002927 RID: 10535
		[DispId(2546)]
		PivotAxis PivotColumnAxis { [DispId(2546)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001477 RID: 5239
		// (get) Token: 0x06002928 RID: 10536
		[DispId(2547)]
		PivotAxis PivotRowAxis { [DispId(2547)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001478 RID: 5240
		// (get) Token: 0x06002929 RID: 10537
		// (set) Token: 0x0600292A RID: 10538
		[DispId(2548)]
		bool ShowDrillIndicators { [DispId(2548)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2548)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001479 RID: 5241
		// (get) Token: 0x0600292B RID: 10539
		// (set) Token: 0x0600292C RID: 10540
		[DispId(2549)]
		bool PrintDrillIndicators { [DispId(2549)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2549)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700147A RID: 5242
		// (get) Token: 0x0600292D RID: 10541
		// (set) Token: 0x0600292E RID: 10542
		[DispId(2550)]
		bool DisplayMemberPropertyTooltips { [DispId(2550)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2550)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700147B RID: 5243
		// (get) Token: 0x0600292F RID: 10543
		// (set) Token: 0x06002930 RID: 10544
		[DispId(2551)]
		bool DisplayContextTooltips { [DispId(2551)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2551)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002931 RID: 10545
		[DispId(2552)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ClearTable();

		// Token: 0x1700147C RID: 5244
		// (get) Token: 0x06002932 RID: 10546
		// (set) Token: 0x06002933 RID: 10547
		[DispId(2553)]
		int CompactRowIndent { [DispId(2553)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2553)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700147D RID: 5245
		// (get) Token: 0x06002934 RID: 10548
		// (set) Token: 0x06002935 RID: 10549
		[DispId(2554)]
		XlLayoutRowType LayoutRowDefault { [DispId(2554)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2554)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700147E RID: 5246
		// (get) Token: 0x06002936 RID: 10550
		// (set) Token: 0x06002937 RID: 10551
		[DispId(2555)]
		bool DisplayFieldCaptions { [DispId(2555)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2555)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002938 RID: 10552
		[DispId(2556)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void RowAxisLayout([In] XlLayoutRowType RowLayout);

		// Token: 0x06002939 RID: 10553
		[DispId(2558)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SubtotalLocation([In] XlSubtototalLocationType Location);

		// Token: 0x1700147F RID: 5247
		// (get) Token: 0x0600293A RID: 10554
		[DispId(2559)]
		PivotFilters ActiveFilters { [DispId(2559)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001480 RID: 5248
		// (get) Token: 0x0600293B RID: 10555
		// (set) Token: 0x0600293C RID: 10556
		[DispId(2560)]
		bool InGridDropZones { [DispId(2560)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2560)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600293D RID: 10557
		[DispId(2561)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ClearAllFilters();

		// Token: 0x17001481 RID: 5249
		// (get) Token: 0x0600293E RID: 10558
		// (set) Token: 0x0600293F RID: 10559
		[DispId(2562)]
		object TableStyle2 { [DispId(2562)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(2562)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001482 RID: 5250
		// (get) Token: 0x06002940 RID: 10560
		// (set) Token: 0x06002941 RID: 10561
		[DispId(2563)]
		bool ShowTableStyleLastColumn { [DispId(2563)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2563)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001483 RID: 5251
		// (get) Token: 0x06002942 RID: 10562
		// (set) Token: 0x06002943 RID: 10563
		[DispId(2564)]
		bool ShowTableStyleRowStripes { [DispId(2564)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2564)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001484 RID: 5252
		// (get) Token: 0x06002944 RID: 10564
		// (set) Token: 0x06002945 RID: 10565
		[DispId(2565)]
		bool ShowTableStyleColumnStripes { [DispId(2565)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2565)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001485 RID: 5253
		// (get) Token: 0x06002946 RID: 10566
		// (set) Token: 0x06002947 RID: 10567
		[DispId(2566)]
		bool ShowTableStyleRowHeaders { [DispId(2566)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2566)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001486 RID: 5254
		// (get) Token: 0x06002948 RID: 10568
		// (set) Token: 0x06002949 RID: 10569
		[DispId(2567)]
		bool ShowTableStyleColumnHeaders { [DispId(2567)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2567)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600294A RID: 10570
		[DispId(2568)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ConvertToFormulas([In] bool ConvertFilters);

		// Token: 0x17001487 RID: 5255
		// (get) Token: 0x0600294B RID: 10571
		// (set) Token: 0x0600294C RID: 10572
		[DispId(2570)]
		bool AllowMultipleFilters { [DispId(2570)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2570)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001488 RID: 5256
		// (get) Token: 0x0600294D RID: 10573
		// (set) Token: 0x0600294E RID: 10574
		[DispId(2571)]
		string CompactLayoutRowHeader { [DispId(2571)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2571)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001489 RID: 5257
		// (get) Token: 0x0600294F RID: 10575
		// (set) Token: 0x06002950 RID: 10576
		[DispId(2572)]
		string CompactLayoutColumnHeader { [DispId(2572)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2572)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700148A RID: 5258
		// (get) Token: 0x06002951 RID: 10577
		// (set) Token: 0x06002952 RID: 10578
		[DispId(2573)]
		bool FieldListSortAscending { [DispId(2573)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2573)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700148B RID: 5259
		// (get) Token: 0x06002953 RID: 10579
		// (set) Token: 0x06002954 RID: 10580
		[DispId(2574)]
		bool SortUsingCustomLists { [DispId(2574)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2574)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002955 RID: 10581
		[DispId(2575)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ChangeConnection([MarshalAs(UnmanagedType.Interface)] [In] WorkbookConnection conn);

		// Token: 0x06002956 RID: 10582
		[DispId(2577)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ChangePivotCache([MarshalAs(UnmanagedType.Struct)] [In] object PivotCache);

		// Token: 0x1700148C RID: 5260
		// (get) Token: 0x06002957 RID: 10583
		// (set) Token: 0x06002958 RID: 10584
		[DispId(1397)]
		string Location { [DispId(1397)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1397)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
