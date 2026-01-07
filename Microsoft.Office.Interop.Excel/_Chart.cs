using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000102 RID: 258
	[TypeLibType(4288)]
	[Guid("000208D6-0000-0000-C000-000000000046")]
	[ComImport]
	public interface _Chart
	{
		// Token: 0x1700024B RID: 587
		// (get) Token: 0x060005B2 RID: 1458
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x060005B3 RID: 1459
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x060005B4 RID: 1460
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060005B5 RID: 1461
		[LCIDConversion(0)]
		[DispId(304)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Activate();

		// Token: 0x060005B6 RID: 1462
		[LCIDConversion(2)]
		[DispId(551)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Copy([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Before, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object After);

		// Token: 0x060005B7 RID: 1463
		[LCIDConversion(0)]
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x060005B8 RID: 1464
		[DispId(1373)]
		string CodeName { [DispId(1373)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x060005B9 RID: 1465
		// (set) Token: 0x060005BA RID: 1466
		[DispId(-2147418112)]
		string _CodeName { [TypeLibFunc(1024)] [DispId(-2147418112)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(-2147418112)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x060005BB RID: 1467
		[DispId(486)]
		int Index { [DispId(486)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060005BC RID: 1468
		[LCIDConversion(2)]
		[DispId(637)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Move([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Before, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object After);

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x060005BD RID: 1469
		// (set) Token: 0x060005BE RID: 1470
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x060005BF RID: 1471
		[DispId(502)]
		object Next { [DispId(502)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x060005C0 RID: 1472
		// (set) Token: 0x060005C1 RID: 1473
		[DispId(628)]
		string OnDoubleClick { [LCIDConversion(0)] [DispId(628)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(628)] [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x060005C2 RID: 1474
		// (set) Token: 0x060005C3 RID: 1475
		[DispId(1031)]
		string OnSheetActivate { [DispId(1031)] [LCIDConversion(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(64)] [LCIDConversion(0)] [DispId(1031)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x060005C4 RID: 1476
		// (set) Token: 0x060005C5 RID: 1477
		[DispId(1081)]
		string OnSheetDeactivate { [DispId(1081)] [LCIDConversion(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [LCIDConversion(0)] [TypeLibFunc(64)] [DispId(1081)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x060005C6 RID: 1478
		[DispId(998)]
		PageSetup PageSetup { [DispId(998)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x060005C7 RID: 1479
		[DispId(503)]
		object Previous { [DispId(503)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060005C8 RID: 1480
		[LCIDConversion(7)]
		[TypeLibFunc(1088)]
		[DispId(905)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void _PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Preview, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActivePrinter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Collate);

		// Token: 0x060005C9 RID: 1481
		[DispId(281)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PrintPreview([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object EnableChanges);

		// Token: 0x060005CA RID: 1482
		[LCIDConversion(5)]
		[TypeLibFunc(1088)]
		[DispId(282)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void _Protect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DrawingObjects, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Contents, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Scenarios, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object UserInterfaceOnly);

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x060005CB RID: 1483
		[DispId(292)]
		bool ProtectContents { [DispId(292)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000259 RID: 601
		// (get) Token: 0x060005CC RID: 1484
		[DispId(293)]
		bool ProtectDrawingObjects { [DispId(293)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x060005CD RID: 1485
		[DispId(1159)]
		bool ProtectionMode { [DispId(1159)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060005CE RID: 1486
		[DispId(65559)]
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy23();

		// Token: 0x060005CF RID: 1487
		[LCIDConversion(9)]
		[TypeLibFunc(1088)]
		[DispId(284)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void _SaveAs([MarshalAs(UnmanagedType.BStr)] [In] string Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FileFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object WriteResPassword, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReadOnlyRecommended, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CreateBackup, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AddToMru, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextCodepage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextVisualLayout);

		// Token: 0x060005D0 RID: 1488
		[DispId(235)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Replace);

		// Token: 0x060005D1 RID: 1489
		[DispId(285)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Unprotect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password);

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x060005D2 RID: 1490
		// (set) Token: 0x060005D3 RID: 1491
		[DispId(558)]
		XlSheetVisibility Visible { [LCIDConversion(0)] [DispId(558)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(558)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x060005D4 RID: 1492
		[DispId(1377)]
		Shapes Shapes { [DispId(1377)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060005D5 RID: 1493
		[DispId(151)]
		[TypeLibFunc(1088)]
		[LCIDConversion(4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void _ApplyDataLabels([In] XlDataLabelsType Type = XlDataLabelsType.xlDataLabelsShowValue, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LegendKey, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HasLeaderLines);

		// Token: 0x060005D6 RID: 1494
		[DispId(760)]
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Arcs([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x060005D7 RID: 1495
		[DispId(17)]
		ChartGroup Area3DGroup { [DispId(17)] [LCIDConversion(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060005D8 RID: 1496
		[DispId(9)]
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object AreaGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x060005D9 RID: 1497
		[DispId(114)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AutoFormat([In] int Gallery, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Format);

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x060005DA RID: 1498
		// (set) Token: 0x060005DB RID: 1499
		[DispId(107)]
		bool AutoScaling { [LCIDConversion(0)] [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(107)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060005DC RID: 1500
		[LCIDConversion(2)]
		[DispId(23)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Axes([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Type, [In] XlAxisGroup AxisGroup = XlAxisGroup.xlPrimary);

		// Token: 0x060005DD RID: 1501
		[DispId(1188)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetBackgroundPicture([MarshalAs(UnmanagedType.BStr)] [In] string Filename);

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x060005DE RID: 1502
		[DispId(18)]
		ChartGroup Bar3DGroup { [DispId(18)] [LCIDConversion(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060005DF RID: 1503
		[TypeLibFunc(64)]
		[DispId(10)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object BarGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x060005E0 RID: 1504
		[TypeLibFunc(64)]
		[DispId(557)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Buttons([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x060005E1 RID: 1505
		[DispId(80)]
		ChartArea ChartArea { [DispId(80)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060005E2 RID: 1506
		[DispId(8)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object ChartGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x060005E3 RID: 1507
		[DispId(1060)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object ChartObjects([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x060005E4 RID: 1508
		[DispId(81)]
		ChartTitle ChartTitle { [LCIDConversion(0)] [DispId(81)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060005E5 RID: 1509
		[LCIDConversion(11)]
		[DispId(196)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ChartWizard([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Source, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Gallery, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PlotBy, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CategoryLabels, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SeriesLabels, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HasLegend, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Title, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CategoryTitle, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ValueTitle, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ExtraTitle);

		// Token: 0x060005E6 RID: 1510
		[DispId(824)]
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object CheckBoxes([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x060005E7 RID: 1511
		[DispId(505)]
		[LCIDConversion(4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CheckSpelling([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CustomDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IgnoreUppercase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AlwaysSuggest, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SpellLang);

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x060005E8 RID: 1512
		[DispId(19)]
		ChartGroup Column3DGroup { [DispId(19)] [LCIDConversion(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060005E9 RID: 1513
		[TypeLibFunc(64)]
		[DispId(11)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object ColumnGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x060005EA RID: 1514
		[LCIDConversion(3)]
		[DispId(213)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CopyPicture([In] XlPictureAppearance Appearance = XlPictureAppearance.xlScreen, [In] XlCopyPictureFormat Format = XlCopyPictureFormat.xlPicture, [In] XlPictureAppearance Size = XlPictureAppearance.xlPrinter);

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x060005EB RID: 1515
		[DispId(79)]
		Corners Corners { [TypeLibFunc(64)] [DispId(79)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060005EC RID: 1516
		[TypeLibFunc(64)]
		[LCIDConversion(7)]
		[DispId(458)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CreatePublisher([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Edition, [In] XlPictureAppearance Appearance = XlPictureAppearance.xlScreen, [In] XlPictureAppearance Size = XlPictureAppearance.xlScreen, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ContainsPICT, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ContainsBIFF, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ContainsRTF, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ContainsVALU);

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x060005ED RID: 1517
		[DispId(1395)]
		DataTable DataTable { [DispId(1395)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x060005EE RID: 1518
		// (set) Token: 0x060005EF RID: 1519
		[DispId(48)]
		int DepthPercent { [DispId(48)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(48)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060005F0 RID: 1520
		[TypeLibFunc(64)]
		[DispId(1120)]
		[LCIDConversion(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Deselect();

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x060005F1 RID: 1521
		// (set) Token: 0x060005F2 RID: 1522
		[DispId(93)]
		XlDisplayBlanksAs DisplayBlanksAs { [DispId(93)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(93)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060005F3 RID: 1523
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[DispId(14)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object DoughnutGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x060005F4 RID: 1524
		[DispId(772)]
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Drawings([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x060005F5 RID: 1525
		[DispId(88)]
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object DrawingObjects([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x060005F6 RID: 1526
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[DispId(836)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object DropDowns([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x060005F7 RID: 1527
		// (set) Token: 0x060005F8 RID: 1528
		[DispId(49)]
		int Elevation { [DispId(49)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(49)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060005F9 RID: 1529
		[DispId(1)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Evaluate([MarshalAs(UnmanagedType.Struct)] [In] object Name);

		// Token: 0x060005FA RID: 1530
		[LCIDConversion(1)]
		[TypeLibFunc(1024)]
		[DispId(-5)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object _Evaluate([MarshalAs(UnmanagedType.Struct)] [In] object Name);

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x060005FB RID: 1531
		[DispId(83)]
		Floor Floor { [LCIDConversion(0)] [DispId(83)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x060005FC RID: 1532
		// (set) Token: 0x060005FD RID: 1533
		[DispId(50)]
		int GapDepth { [DispId(50)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060005FE RID: 1534
		[DispId(834)]
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object GroupBoxes([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x060005FF RID: 1535
		[TypeLibFunc(64)]
		[DispId(1113)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object GroupObjects([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x06000600 RID: 1536
		// (set) Token: 0x06000601 RID: 1537
		[DispId(52)]
		object HasAxis { [LCIDConversion(2)] [DispId(52)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(52)] [LCIDConversion(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] [param: Optional] set; }

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x06000602 RID: 1538
		// (set) Token: 0x06000603 RID: 1539
		[DispId(1396)]
		bool HasDataTable { [DispId(1396)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1396)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x06000604 RID: 1540
		// (set) Token: 0x06000605 RID: 1541
		[DispId(53)]
		bool HasLegend { [LCIDConversion(0)] [DispId(53)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(53)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x06000606 RID: 1542
		// (set) Token: 0x06000607 RID: 1543
		[DispId(54)]
		bool HasTitle { [LCIDConversion(0)] [DispId(54)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(54)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x06000608 RID: 1544
		// (set) Token: 0x06000609 RID: 1545
		[DispId(55)]
		int HeightPercent { [LCIDConversion(0)] [DispId(55)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(55)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x0600060A RID: 1546
		[DispId(1393)]
		Hyperlinks Hyperlinks { [DispId(1393)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600060B RID: 1547
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[DispId(841)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Labels([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x0600060C RID: 1548
		[DispId(84)]
		Legend Legend { [LCIDConversion(0)] [DispId(84)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x0600060D RID: 1549
		[DispId(20)]
		ChartGroup Line3DGroup { [DispId(20)] [LCIDConversion(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600060E RID: 1550
		[DispId(12)]
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object LineGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x0600060F RID: 1551
		[TypeLibFunc(64)]
		[DispId(767)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Lines([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06000610 RID: 1552
		[LCIDConversion(1)]
		[DispId(832)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object ListBoxes([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06000611 RID: 1553
		[DispId(1397)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Chart Location([In] XlChartLocation Where, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Name);

		// Token: 0x06000612 RID: 1554
		[DispId(799)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object OLEObjects([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06000613 RID: 1555
		[TypeLibFunc(64)]
		[DispId(826)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object OptionButtons([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06000614 RID: 1556
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[DispId(801)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Ovals([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06000615 RID: 1557
		[LCIDConversion(1)]
		[DispId(211)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Paste([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Type);

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x06000616 RID: 1558
		// (set) Token: 0x06000617 RID: 1559
		[DispId(57)]
		int Perspective { [LCIDConversion(0)] [DispId(57)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(57)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000618 RID: 1560
		[TypeLibFunc(64)]
		[DispId(771)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Pictures([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06000619 RID: 1561
		[DispId(21)]
		ChartGroup Pie3DGroup { [DispId(21)] [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600061A RID: 1562
		[TypeLibFunc(64)]
		[DispId(13)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object PieGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x0600061B RID: 1563
		[DispId(85)]
		PlotArea PlotArea { [DispId(85)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x0600061C RID: 1564
		// (set) Token: 0x0600061D RID: 1565
		[DispId(92)]
		bool PlotVisibleOnly { [DispId(92)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(92)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600061E RID: 1566
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[DispId(15)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object RadarGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x0600061F RID: 1567
		[TypeLibFunc(64)]
		[DispId(774)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Rectangles([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x06000620 RID: 1568
		// (set) Token: 0x06000621 RID: 1569
		[DispId(58)]
		object RightAngleAxes { [LCIDConversion(0)] [DispId(58)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [LCIDConversion(0)] [DispId(58)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x06000622 RID: 1570
		// (set) Token: 0x06000623 RID: 1571
		[DispId(59)]
		object Rotation { [DispId(59)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(59)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x06000624 RID: 1572
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[DispId(830)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object ScrollBars([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06000625 RID: 1573
		[LCIDConversion(1)]
		[DispId(68)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object SeriesCollection([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x06000626 RID: 1574
		// (set) Token: 0x06000627 RID: 1575
		[DispId(94)]
		bool SizeWithWindow { [LCIDConversion(0)] [DispId(94)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(94)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x06000628 RID: 1576
		// (set) Token: 0x06000629 RID: 1577
		[DispId(1399)]
		bool ShowWindow { [DispId(1399)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(1399)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600062A RID: 1578
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[DispId(838)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Spinners([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x0600062B RID: 1579
		// (set) Token: 0x0600062C RID: 1580
		[DispId(109)]
		int SubType { [LCIDConversion(0)] [TypeLibFunc(64)] [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [LCIDConversion(0)] [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x0600062D RID: 1581
		[DispId(22)]
		ChartGroup SurfaceGroup { [TypeLibFunc(64)] [DispId(22)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600062E RID: 1582
		[TypeLibFunc(64)]
		[DispId(777)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object TextBoxes([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x0600062F RID: 1583
		// (set) Token: 0x06000630 RID: 1584
		[DispId(108)]
		int Type { [TypeLibFunc(64)] [DispId(108)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(108)] [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x06000631 RID: 1585
		// (set) Token: 0x06000632 RID: 1586
		[DispId(1400)]
		XlChartType ChartType { [DispId(1400)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1400)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000633 RID: 1587
		[DispId(1401)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ApplyCustomType([In] XlChartType ChartType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TypeName);

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x06000634 RID: 1588
		[DispId(86)]
		Walls Walls { [DispId(86)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x06000635 RID: 1589
		// (set) Token: 0x06000636 RID: 1590
		[DispId(210)]
		bool WallsAndGridlines2D { [DispId(210)] [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(210)] [LCIDConversion(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000637 RID: 1591
		[DispId(16)]
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object XYGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x06000638 RID: 1592
		// (set) Token: 0x06000639 RID: 1593
		[DispId(1403)]
		XlBarShape BarShape { [DispId(1403)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1403)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x0600063A RID: 1594
		// (set) Token: 0x0600063B RID: 1595
		[DispId(202)]
		XlRowCol PlotBy { [DispId(202)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(202)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600063C RID: 1596
		[DispId(1404)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CopyChartBuild();

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x0600063D RID: 1597
		// (set) Token: 0x0600063E RID: 1598
		[DispId(1405)]
		bool ProtectFormatting { [DispId(1405)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1405)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x0600063F RID: 1599
		// (set) Token: 0x06000640 RID: 1600
		[DispId(1406)]
		bool ProtectData { [DispId(1406)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1406)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x06000641 RID: 1601
		// (set) Token: 0x06000642 RID: 1602
		[DispId(1407)]
		bool ProtectGoalSeek { [DispId(1407)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(1407)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x06000643 RID: 1603
		// (set) Token: 0x06000644 RID: 1604
		[DispId(1408)]
		bool ProtectSelection { [DispId(1408)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1408)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000645 RID: 1605
		[DispId(1409)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void GetChartElement([In] int x, [In] int y, [In] ref int ElementID, [In] ref int Arg1, [In] ref int Arg2);

		// Token: 0x06000646 RID: 1606
		[DispId(1413)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetSourceData([MarshalAs(UnmanagedType.Interface)] [In] Range Source, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PlotBy);

		// Token: 0x06000647 RID: 1607
		[DispId(1414)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool Export([MarshalAs(UnmanagedType.BStr)] [In] string Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FilterName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Interactive);

		// Token: 0x06000648 RID: 1608
		[DispId(1417)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Refresh();

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x06000649 RID: 1609
		[DispId(1814)]
		PivotLayout PivotLayout { [DispId(1814)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x0600064A RID: 1610
		// (set) Token: 0x0600064B RID: 1611
		[DispId(1815)]
		bool HasPivotFields { [DispId(1815)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1815)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x0600064C RID: 1612
		[DispId(1816)]
		Scripts Scripts { [TypeLibFunc(64)] [DispId(1816)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600064D RID: 1613
		[LCIDConversion(8)]
		[DispId(1772)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Preview, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActivePrinter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrToFileName);

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x0600064E RID: 1614
		[DispId(1041)]
		Tab Tab { [DispId(1041)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x0600064F RID: 1615
		[DispId(2021)]
		MsoEnvelope MailEnvelope { [DispId(2021)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000650 RID: 1616
		[DispId(1922)]
		[LCIDConversion(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ApplyDataLabels([In] XlDataLabelsType Type = XlDataLabelsType.xlDataLabelsShowValue, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LegendKey, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HasLeaderLines, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowSeriesName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowCategoryName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowValue, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowPercentage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowBubbleSize, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Separator);

		// Token: 0x06000651 RID: 1617
		[DispId(1925)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SaveAs([MarshalAs(UnmanagedType.BStr)] [In] string Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FileFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object WriteResPassword, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReadOnlyRecommended, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CreateBackup, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AddToMru, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextCodepage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextVisualLayout, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Local);

		// Token: 0x06000652 RID: 1618
		[DispId(2029)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Protect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DrawingObjects, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Contents, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Scenarios, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object UserInterfaceOnly);

		// Token: 0x06000653 RID: 1619
		[DispId(2500)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ApplyLayout([In] int Layout, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ChartType);

		// Token: 0x06000654 RID: 1620
		[DispId(2502)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetElement([In] MsoChartElementType Element);

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x06000655 RID: 1621
		// (set) Token: 0x06000656 RID: 1622
		[DispId(2504)]
		bool ShowDataLabelsOverMaximum { [DispId(2504)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2504)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x06000657 RID: 1623
		[DispId(2505)]
		Walls SideWall { [DispId(2505)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x06000658 RID: 1624
		[DispId(2506)]
		Walls BackWall { [DispId(2506)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000659 RID: 1625
		[DispId(2361)]
		[LCIDConversion(8)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PrintOutEx([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Preview, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActivePrinter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrToFileName);

		// Token: 0x0600065A RID: 1626
		[DispId(2507)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ApplyChartTemplate([MarshalAs(UnmanagedType.BStr)] [In] string Filename);

		// Token: 0x0600065B RID: 1627
		[DispId(2508)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SaveChartTemplate([MarshalAs(UnmanagedType.BStr)] [In] string Filename);

		// Token: 0x0600065C RID: 1628
		[DispId(219)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetDefaultChart([MarshalAs(UnmanagedType.Struct)] [In] object Name);

		// Token: 0x0600065D RID: 1629
		[DispId(2493)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ExportAsFixedFormat([In] XlFixedFormatType Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Quality, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IncludeDocProperties, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IgnorePrintAreas, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object OpenAfterPublish, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FixedFormatExtClassPtr);

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x0600065E RID: 1630
		// (set) Token: 0x0600065F RID: 1631
		[DispId(2509)]
		object ChartStyle { [DispId(2509)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(2509)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x06000660 RID: 1632
		[DispId(2510)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ClearToMatchStyle();
	}
}
