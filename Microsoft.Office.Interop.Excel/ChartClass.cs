using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200035C RID: 860
	[ComSourceInterfaces("Microsoft.Office.Interop.Excel.ChartEvents\0\0")]
	[TypeLibType(2)]
	[ClassInterface(0)]
	[Guid("00020821-0000-0000-C000-000000000046")]
	[ComImport]
	public class ChartClass : _Chart, Chart, ChartEvents_Event
	{
		// Token: 0x06004423 RID: 17443
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern ChartClass();

		// Token: 0x17002283 RID: 8835
		// (get) Token: 0x06004424 RID: 17444
		[DispId(148)]
		public virtual extern Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002284 RID: 8836
		// (get) Token: 0x06004425 RID: 17445
		[DispId(149)]
		public virtual extern XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17002285 RID: 8837
		// (get) Token: 0x06004426 RID: 17446
		[DispId(150)]
		public virtual extern object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06004427 RID: 17447
		[DispId(304)]
		[LCIDConversion(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Activate();

		// Token: 0x06004428 RID: 17448
		[DispId(551)]
		[LCIDConversion(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Copy([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Before, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object After);

		// Token: 0x06004429 RID: 17449
		[LCIDConversion(0)]
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Delete();

		// Token: 0x17002286 RID: 8838
		// (get) Token: 0x0600442A RID: 17450
		[DispId(1373)]
		public virtual extern string CodeName { [DispId(1373)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17002287 RID: 8839
		// (get) Token: 0x0600442B RID: 17451
		// (set) Token: 0x0600442C RID: 17452
		[DispId(-2147418112)]
		public virtual extern string _CodeName { [TypeLibFunc(1024)] [DispId(-2147418112)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(-2147418112)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17002288 RID: 8840
		// (get) Token: 0x0600442D RID: 17453
		[DispId(486)]
		public virtual extern int Index { [LCIDConversion(0)] [DispId(486)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600442E RID: 17454
		[DispId(637)]
		[LCIDConversion(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Move([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Before, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object After);

		// Token: 0x17002289 RID: 8841
		// (get) Token: 0x0600442F RID: 17455
		// (set) Token: 0x06004430 RID: 17456
		[DispId(110)]
		public virtual extern string Name { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700228A RID: 8842
		// (get) Token: 0x06004431 RID: 17457
		[DispId(502)]
		public virtual extern object Next { [DispId(502)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700228B RID: 8843
		// (get) Token: 0x06004432 RID: 17458
		// (set) Token: 0x06004433 RID: 17459
		[DispId(628)]
		public virtual extern string OnDoubleClick { [LCIDConversion(0)] [DispId(628)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(64)] [DispId(628)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700228C RID: 8844
		// (get) Token: 0x06004434 RID: 17460
		// (set) Token: 0x06004435 RID: 17461
		[DispId(1031)]
		public virtual extern string OnSheetActivate { [DispId(1031)] [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1031)] [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700228D RID: 8845
		// (get) Token: 0x06004436 RID: 17462
		// (set) Token: 0x06004437 RID: 17463
		[DispId(1081)]
		public virtual extern string OnSheetDeactivate { [TypeLibFunc(64)] [DispId(1081)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(64)] [DispId(1081)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700228E RID: 8846
		// (get) Token: 0x06004438 RID: 17464
		[DispId(998)]
		public virtual extern PageSetup PageSetup { [DispId(998)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700228F RID: 8847
		// (get) Token: 0x06004439 RID: 17465
		[DispId(503)]
		public virtual extern object Previous { [DispId(503)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600443A RID: 17466
		[DispId(905)]
		[LCIDConversion(7)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Preview, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActivePrinter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Collate);

		// Token: 0x0600443B RID: 17467
		[DispId(281)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void PrintPreview([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object EnableChanges);

		// Token: 0x0600443C RID: 17468
		[TypeLibFunc(1088)]
		[LCIDConversion(5)]
		[DispId(282)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Protect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DrawingObjects, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Contents, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Scenarios, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object UserInterfaceOnly);

		// Token: 0x17002290 RID: 8848
		// (get) Token: 0x0600443D RID: 17469
		[DispId(292)]
		public virtual extern bool ProtectContents { [DispId(292)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17002291 RID: 8849
		// (get) Token: 0x0600443E RID: 17470
		[DispId(293)]
		public virtual extern bool ProtectDrawingObjects { [DispId(293)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17002292 RID: 8850
		// (get) Token: 0x0600443F RID: 17471
		[DispId(1159)]
		public virtual extern bool ProtectionMode { [DispId(1159)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06004440 RID: 17472
		[DispId(65559)]
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		public virtual extern void _Dummy23();

		// Token: 0x06004441 RID: 17473
		[TypeLibFunc(1088)]
		[DispId(284)]
		[LCIDConversion(9)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _SaveAs([MarshalAs(UnmanagedType.BStr)] [In] string Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FileFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object WriteResPassword, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReadOnlyRecommended, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CreateBackup, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AddToMru, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextCodepage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextVisualLayout);

		// Token: 0x06004442 RID: 17474
		[LCIDConversion(1)]
		[DispId(235)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Select([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Replace);

		// Token: 0x06004443 RID: 17475
		[DispId(285)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Unprotect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password);

		// Token: 0x17002293 RID: 8851
		// (get) Token: 0x06004444 RID: 17476
		// (set) Token: 0x06004445 RID: 17477
		[DispId(558)]
		public virtual extern XlSheetVisibility Visible { [LCIDConversion(0)] [DispId(558)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(558)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002294 RID: 8852
		// (get) Token: 0x06004446 RID: 17478
		[DispId(1377)]
		public virtual extern Shapes Shapes { [DispId(1377)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06004447 RID: 17479
		[TypeLibFunc(1088)]
		[DispId(151)]
		[LCIDConversion(4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _ApplyDataLabels([In] XlDataLabelsType Type = XlDataLabelsType.xlDataLabelsShowValue, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LegendKey, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HasLeaderLines);

		// Token: 0x06004448 RID: 17480
		[TypeLibFunc(64)]
		[DispId(760)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object Arcs([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17002295 RID: 8853
		// (get) Token: 0x06004449 RID: 17481
		[DispId(17)]
		public virtual extern ChartGroup Area3DGroup { [DispId(17)] [LCIDConversion(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600444A RID: 17482
		[LCIDConversion(1)]
		[DispId(9)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object AreaGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x0600444B RID: 17483
		[TypeLibFunc(64)]
		[DispId(114)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void AutoFormat([In] int Gallery, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Format);

		// Token: 0x17002296 RID: 8854
		// (get) Token: 0x0600444C RID: 17484
		// (set) Token: 0x0600444D RID: 17485
		[DispId(107)]
		public virtual extern bool AutoScaling { [LCIDConversion(0)] [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(107)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600444E RID: 17486
		[LCIDConversion(2)]
		[DispId(23)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object Axes([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Type, [In] XlAxisGroup AxisGroup = XlAxisGroup.xlPrimary);

		// Token: 0x0600444F RID: 17487
		[DispId(1188)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SetBackgroundPicture([MarshalAs(UnmanagedType.BStr)] [In] string Filename);

		// Token: 0x17002297 RID: 8855
		// (get) Token: 0x06004450 RID: 17488
		[DispId(18)]
		public virtual extern ChartGroup Bar3DGroup { [LCIDConversion(0)] [DispId(18)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06004451 RID: 17489
		[DispId(10)]
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object BarGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06004452 RID: 17490
		[DispId(557)]
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object Buttons([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17002298 RID: 8856
		// (get) Token: 0x06004453 RID: 17491
		[DispId(80)]
		public virtual extern ChartArea ChartArea { [LCIDConversion(0)] [DispId(80)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06004454 RID: 17492
		[LCIDConversion(1)]
		[DispId(8)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object ChartGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06004455 RID: 17493
		[DispId(1060)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object ChartObjects([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17002299 RID: 8857
		// (get) Token: 0x06004456 RID: 17494
		[DispId(81)]
		public virtual extern ChartTitle ChartTitle { [LCIDConversion(0)] [DispId(81)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06004457 RID: 17495
		[LCIDConversion(11)]
		[DispId(196)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ChartWizard([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Source, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Gallery, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PlotBy, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CategoryLabels, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SeriesLabels, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HasLegend, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Title, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CategoryTitle, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ValueTitle, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ExtraTitle);

		// Token: 0x06004458 RID: 17496
		[DispId(824)]
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object CheckBoxes([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06004459 RID: 17497
		[LCIDConversion(4)]
		[DispId(505)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CheckSpelling([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CustomDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IgnoreUppercase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AlwaysSuggest, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SpellLang);

		// Token: 0x1700229A RID: 8858
		// (get) Token: 0x0600445A RID: 17498
		[DispId(19)]
		public virtual extern ChartGroup Column3DGroup { [DispId(19)] [LCIDConversion(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600445B RID: 17499
		[DispId(11)]
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object ColumnGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x0600445C RID: 17500
		[DispId(213)]
		[LCIDConversion(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CopyPicture([In] XlPictureAppearance Appearance = XlPictureAppearance.xlScreen, [In] XlCopyPictureFormat Format = XlCopyPictureFormat.xlPicture, [In] XlPictureAppearance Size = XlPictureAppearance.xlPrinter);

		// Token: 0x1700229B RID: 8859
		// (get) Token: 0x0600445D RID: 17501
		[DispId(79)]
		public virtual extern Corners Corners { [LCIDConversion(0)] [DispId(79)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600445E RID: 17502
		[LCIDConversion(7)]
		[DispId(458)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CreatePublisher([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Edition, [In] XlPictureAppearance Appearance = XlPictureAppearance.xlScreen, [In] XlPictureAppearance Size = XlPictureAppearance.xlScreen, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ContainsPICT, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ContainsBIFF, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ContainsRTF, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ContainsVALU);

		// Token: 0x1700229C RID: 8860
		// (get) Token: 0x0600445F RID: 17503
		[DispId(1395)]
		public virtual extern DataTable DataTable { [DispId(1395)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700229D RID: 8861
		// (get) Token: 0x06004460 RID: 17504
		// (set) Token: 0x06004461 RID: 17505
		[DispId(48)]
		public virtual extern int DepthPercent { [DispId(48)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(48)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06004462 RID: 17506
		[TypeLibFunc(64)]
		[DispId(1120)]
		[LCIDConversion(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Deselect();

		// Token: 0x1700229E RID: 8862
		// (get) Token: 0x06004463 RID: 17507
		// (set) Token: 0x06004464 RID: 17508
		[DispId(93)]
		public virtual extern XlDisplayBlanksAs DisplayBlanksAs { [DispId(93)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(93)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06004465 RID: 17509
		[TypeLibFunc(64)]
		[DispId(14)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object DoughnutGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06004466 RID: 17510
		[LCIDConversion(1)]
		[DispId(772)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object Drawings([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06004467 RID: 17511
		[DispId(88)]
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object DrawingObjects([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06004468 RID: 17512
		[LCIDConversion(1)]
		[DispId(836)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object DropDowns([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x1700229F RID: 8863
		// (get) Token: 0x06004469 RID: 17513
		// (set) Token: 0x0600446A RID: 17514
		[DispId(49)]
		public virtual extern int Elevation { [LCIDConversion(0)] [DispId(49)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(49)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600446B RID: 17515
		[DispId(1)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object Evaluate([MarshalAs(UnmanagedType.Struct)] [In] object Name);

		// Token: 0x0600446C RID: 17516
		[TypeLibFunc(1024)]
		[LCIDConversion(1)]
		[DispId(-5)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object _Evaluate([MarshalAs(UnmanagedType.Struct)] [In] object Name);

		// Token: 0x170022A0 RID: 8864
		// (get) Token: 0x0600446D RID: 17517
		[DispId(83)]
		public virtual extern Floor Floor { [LCIDConversion(0)] [DispId(83)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170022A1 RID: 8865
		// (get) Token: 0x0600446E RID: 17518
		// (set) Token: 0x0600446F RID: 17519
		[DispId(50)]
		public virtual extern int GapDepth { [LCIDConversion(0)] [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(50)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06004470 RID: 17520
		[DispId(834)]
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object GroupBoxes([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06004471 RID: 17521
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[DispId(1113)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object GroupObjects([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x170022A2 RID: 8866
		// (get) Token: 0x06004472 RID: 17522
		// (set) Token: 0x06004473 RID: 17523
		[DispId(52)]
		public virtual extern object HasAxis { [DispId(52)] [LCIDConversion(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(52)] [LCIDConversion(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] [param: Optional] set; }

		// Token: 0x170022A3 RID: 8867
		// (get) Token: 0x06004474 RID: 17524
		// (set) Token: 0x06004475 RID: 17525
		[DispId(1396)]
		public virtual extern bool HasDataTable { [DispId(1396)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1396)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170022A4 RID: 8868
		// (get) Token: 0x06004476 RID: 17526
		// (set) Token: 0x06004477 RID: 17527
		[DispId(53)]
		public virtual extern bool HasLegend { [LCIDConversion(0)] [DispId(53)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(53)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170022A5 RID: 8869
		// (get) Token: 0x06004478 RID: 17528
		// (set) Token: 0x06004479 RID: 17529
		[DispId(54)]
		public virtual extern bool HasTitle { [LCIDConversion(0)] [DispId(54)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(54)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170022A6 RID: 8870
		// (get) Token: 0x0600447A RID: 17530
		// (set) Token: 0x0600447B RID: 17531
		[DispId(55)]
		public virtual extern int HeightPercent { [DispId(55)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(55)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170022A7 RID: 8871
		// (get) Token: 0x0600447C RID: 17532
		[DispId(1393)]
		public virtual extern Hyperlinks Hyperlinks { [DispId(1393)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600447D RID: 17533
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[DispId(841)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object Labels([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x170022A8 RID: 8872
		// (get) Token: 0x0600447E RID: 17534
		[DispId(84)]
		public virtual extern Legend Legend { [LCIDConversion(0)] [DispId(84)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170022A9 RID: 8873
		// (get) Token: 0x0600447F RID: 17535
		[DispId(20)]
		public virtual extern ChartGroup Line3DGroup { [DispId(20)] [LCIDConversion(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06004480 RID: 17536
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object LineGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06004481 RID: 17537
		[DispId(767)]
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object Lines([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06004482 RID: 17538
		[DispId(832)]
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object ListBoxes([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06004483 RID: 17539
		[DispId(1397)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern Chart Location([In] XlChartLocation Where, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Name);

		// Token: 0x06004484 RID: 17540
		[DispId(799)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object OLEObjects([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06004485 RID: 17541
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[DispId(826)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object OptionButtons([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06004486 RID: 17542
		[TypeLibFunc(64)]
		[DispId(801)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object Ovals([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06004487 RID: 17543
		[DispId(211)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Paste([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Type);

		// Token: 0x170022AA RID: 8874
		// (get) Token: 0x06004488 RID: 17544
		// (set) Token: 0x06004489 RID: 17545
		[DispId(57)]
		public virtual extern int Perspective { [LCIDConversion(0)] [DispId(57)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(57)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600448A RID: 17546
		[TypeLibFunc(64)]
		[DispId(771)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object Pictures([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x170022AB RID: 8875
		// (get) Token: 0x0600448B RID: 17547
		[DispId(21)]
		public virtual extern ChartGroup Pie3DGroup { [LCIDConversion(0)] [DispId(21)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600448C RID: 17548
		[LCIDConversion(1)]
		[DispId(13)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object PieGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x170022AC RID: 8876
		// (get) Token: 0x0600448D RID: 17549
		[DispId(85)]
		public virtual extern PlotArea PlotArea { [DispId(85)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170022AD RID: 8877
		// (get) Token: 0x0600448E RID: 17550
		// (set) Token: 0x0600448F RID: 17551
		[DispId(92)]
		public virtual extern bool PlotVisibleOnly { [LCIDConversion(0)] [DispId(92)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(92)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06004490 RID: 17552
		[LCIDConversion(1)]
		[DispId(15)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object RadarGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06004491 RID: 17553
		[DispId(774)]
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object Rectangles([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x170022AE RID: 8878
		// (get) Token: 0x06004492 RID: 17554
		// (set) Token: 0x06004493 RID: 17555
		[DispId(58)]
		public virtual extern object RightAngleAxes { [LCIDConversion(0)] [DispId(58)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(58)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170022AF RID: 8879
		// (get) Token: 0x06004494 RID: 17556
		// (set) Token: 0x06004495 RID: 17557
		[DispId(59)]
		public virtual extern object Rotation { [DispId(59)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [LCIDConversion(0)] [DispId(59)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x06004496 RID: 17558
		[LCIDConversion(1)]
		[DispId(830)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object ScrollBars([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06004497 RID: 17559
		[LCIDConversion(1)]
		[DispId(68)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object SeriesCollection([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x170022B0 RID: 8880
		// (get) Token: 0x06004498 RID: 17560
		// (set) Token: 0x06004499 RID: 17561
		[DispId(94)]
		public virtual extern bool SizeWithWindow { [LCIDConversion(0)] [DispId(94)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(94)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170022B1 RID: 8881
		// (get) Token: 0x0600449A RID: 17562
		// (set) Token: 0x0600449B RID: 17563
		[DispId(1399)]
		public virtual extern bool ShowWindow { [TypeLibFunc(64)] [DispId(1399)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1399)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600449C RID: 17564
		[TypeLibFunc(64)]
		[DispId(838)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object Spinners([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x170022B2 RID: 8882
		// (get) Token: 0x0600449D RID: 17565
		// (set) Token: 0x0600449E RID: 17566
		[DispId(109)]
		public virtual extern int SubType { [TypeLibFunc(64)] [LCIDConversion(0)] [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(109)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170022B3 RID: 8883
		// (get) Token: 0x0600449F RID: 17567
		[DispId(22)]
		public virtual extern ChartGroup SurfaceGroup { [DispId(22)] [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060044A0 RID: 17568
		[DispId(777)]
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object TextBoxes([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x170022B4 RID: 8884
		// (get) Token: 0x060044A1 RID: 17569
		// (set) Token: 0x060044A2 RID: 17570
		[DispId(108)]
		public virtual extern int Type { [TypeLibFunc(64)] [DispId(108)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(108)] [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170022B5 RID: 8885
		// (get) Token: 0x060044A3 RID: 17571
		// (set) Token: 0x060044A4 RID: 17572
		[DispId(1400)]
		public virtual extern XlChartType ChartType { [DispId(1400)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1400)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060044A5 RID: 17573
		[DispId(1401)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ApplyCustomType([In] XlChartType ChartType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TypeName);

		// Token: 0x170022B6 RID: 8886
		// (get) Token: 0x060044A6 RID: 17574
		[DispId(86)]
		public virtual extern Walls Walls { [DispId(86)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170022B7 RID: 8887
		// (get) Token: 0x060044A7 RID: 17575
		// (set) Token: 0x060044A8 RID: 17576
		[DispId(210)]
		public virtual extern bool WallsAndGridlines2D { [DispId(210)] [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(210)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060044A9 RID: 17577
		[DispId(16)]
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object XYGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x170022B8 RID: 8888
		// (get) Token: 0x060044AA RID: 17578
		// (set) Token: 0x060044AB RID: 17579
		[DispId(1403)]
		public virtual extern XlBarShape BarShape { [DispId(1403)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1403)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170022B9 RID: 8889
		// (get) Token: 0x060044AC RID: 17580
		// (set) Token: 0x060044AD RID: 17581
		[DispId(202)]
		public virtual extern XlRowCol PlotBy { [DispId(202)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(202)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060044AE RID: 17582
		[TypeLibFunc(64)]
		[DispId(1404)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CopyChartBuild();

		// Token: 0x170022BA RID: 8890
		// (get) Token: 0x060044AF RID: 17583
		// (set) Token: 0x060044B0 RID: 17584
		[DispId(1405)]
		public virtual extern bool ProtectFormatting { [DispId(1405)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1405)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170022BB RID: 8891
		// (get) Token: 0x060044B1 RID: 17585
		// (set) Token: 0x060044B2 RID: 17586
		[DispId(1406)]
		public virtual extern bool ProtectData { [DispId(1406)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1406)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170022BC RID: 8892
		// (get) Token: 0x060044B3 RID: 17587
		// (set) Token: 0x060044B4 RID: 17588
		[DispId(1407)]
		public virtual extern bool ProtectGoalSeek { [TypeLibFunc(64)] [DispId(1407)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(1407)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170022BD RID: 8893
		// (get) Token: 0x060044B5 RID: 17589
		// (set) Token: 0x060044B6 RID: 17590
		[DispId(1408)]
		public virtual extern bool ProtectSelection { [DispId(1408)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1408)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060044B7 RID: 17591
		[DispId(1409)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void GetChartElement([In] int x, [In] int y, [In] ref int ElementID, [In] ref int Arg1, [In] ref int Arg2);

		// Token: 0x060044B8 RID: 17592
		[DispId(1413)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SetSourceData([MarshalAs(UnmanagedType.Interface)] [In] Range Source, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PlotBy);

		// Token: 0x060044B9 RID: 17593
		[DispId(1414)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool Export([MarshalAs(UnmanagedType.BStr)] [In] string Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FilterName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Interactive);

		// Token: 0x060044BA RID: 17594
		[DispId(1417)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Refresh();

		// Token: 0x170022BE RID: 8894
		// (get) Token: 0x060044BB RID: 17595
		[DispId(1814)]
		public virtual extern PivotLayout PivotLayout { [DispId(1814)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170022BF RID: 8895
		// (get) Token: 0x060044BC RID: 17596
		// (set) Token: 0x060044BD RID: 17597
		[DispId(1815)]
		public virtual extern bool HasPivotFields { [TypeLibFunc(64)] [DispId(1815)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1815)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170022C0 RID: 8896
		// (get) Token: 0x060044BE RID: 17598
		[DispId(1816)]
		public virtual extern Scripts Scripts { [TypeLibFunc(64)] [DispId(1816)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060044BF RID: 17599
		[LCIDConversion(8)]
		[TypeLibFunc(1088)]
		[DispId(1772)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Preview, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActivePrinter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrToFileName);

		// Token: 0x170022C1 RID: 8897
		// (get) Token: 0x060044C0 RID: 17600
		[DispId(1041)]
		public virtual extern Tab Tab { [DispId(1041)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170022C2 RID: 8898
		// (get) Token: 0x060044C1 RID: 17601
		[DispId(2021)]
		public virtual extern MsoEnvelope MailEnvelope { [DispId(2021)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060044C2 RID: 17602
		[LCIDConversion(10)]
		[DispId(1922)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ApplyDataLabels([In] XlDataLabelsType Type = XlDataLabelsType.xlDataLabelsShowValue, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LegendKey, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HasLeaderLines, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowSeriesName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowCategoryName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowValue, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowPercentage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowBubbleSize, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Separator);

		// Token: 0x060044C3 RID: 17603
		[DispId(1925)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SaveAs([MarshalAs(UnmanagedType.BStr)] [In] string Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FileFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object WriteResPassword, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReadOnlyRecommended, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CreateBackup, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AddToMru, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextCodepage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextVisualLayout, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Local);

		// Token: 0x060044C4 RID: 17604
		[DispId(2029)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Protect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DrawingObjects, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Contents, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Scenarios, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object UserInterfaceOnly);

		// Token: 0x060044C5 RID: 17605
		[DispId(2500)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ApplyLayout([In] int Layout, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ChartType);

		// Token: 0x060044C6 RID: 17606
		[DispId(2502)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SetElement([In] MsoChartElementType Element);

		// Token: 0x170022C3 RID: 8899
		// (get) Token: 0x060044C7 RID: 17607
		// (set) Token: 0x060044C8 RID: 17608
		[DispId(2504)]
		public virtual extern bool ShowDataLabelsOverMaximum { [DispId(2504)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2504)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170022C4 RID: 8900
		// (get) Token: 0x060044C9 RID: 17609
		[DispId(2505)]
		public virtual extern Walls SideWall { [DispId(2505)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170022C5 RID: 8901
		// (get) Token: 0x060044CA RID: 17610
		[DispId(2506)]
		public virtual extern Walls BackWall { [DispId(2506)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060044CB RID: 17611
		[DispId(2361)]
		[LCIDConversion(8)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void PrintOutEx([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Preview, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActivePrinter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrToFileName);

		// Token: 0x060044CC RID: 17612
		[DispId(2507)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ApplyChartTemplate([MarshalAs(UnmanagedType.BStr)] [In] string Filename);

		// Token: 0x060044CD RID: 17613
		[DispId(2508)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SaveChartTemplate([MarshalAs(UnmanagedType.BStr)] [In] string Filename);

		// Token: 0x060044CE RID: 17614
		[DispId(219)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SetDefaultChart([MarshalAs(UnmanagedType.Struct)] [In] object Name);

		// Token: 0x060044CF RID: 17615
		[DispId(2493)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ExportAsFixedFormat([In] XlFixedFormatType Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Quality, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IncludeDocProperties, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IgnorePrintAreas, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object OpenAfterPublish, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FixedFormatExtClassPtr);

		// Token: 0x170022C6 RID: 8902
		// (get) Token: 0x060044D0 RID: 17616
		// (set) Token: 0x060044D1 RID: 17617
		[DispId(2509)]
		public virtual extern object ChartStyle { [DispId(2509)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(2509)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x060044D2 RID: 17618
		[DispId(2510)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ClearToMatchStyle();

		// Token: 0x14000043 RID: 67
		// (add) Token: 0x060044D3 RID: 17619
		// (remove) Token: 0x060044D4 RID: 17620
		public virtual extern event ChartEvents_ActivateEventHandler ChartEvents_Event_Activate;

		// Token: 0x14000044 RID: 68
		// (add) Token: 0x060044D5 RID: 17621
		// (remove) Token: 0x060044D6 RID: 17622
		public virtual extern event ChartEvents_DeactivateEventHandler Deactivate;

		// Token: 0x14000045 RID: 69
		// (add) Token: 0x060044D7 RID: 17623
		// (remove) Token: 0x060044D8 RID: 17624
		public virtual extern event ChartEvents_ResizeEventHandler Resize;

		// Token: 0x14000046 RID: 70
		// (add) Token: 0x060044D9 RID: 17625
		// (remove) Token: 0x060044DA RID: 17626
		public virtual extern event ChartEvents_MouseDownEventHandler MouseDown;

		// Token: 0x14000047 RID: 71
		// (add) Token: 0x060044DB RID: 17627
		// (remove) Token: 0x060044DC RID: 17628
		public virtual extern event ChartEvents_MouseUpEventHandler MouseUp;

		// Token: 0x14000048 RID: 72
		// (add) Token: 0x060044DD RID: 17629
		// (remove) Token: 0x060044DE RID: 17630
		public virtual extern event ChartEvents_MouseMoveEventHandler MouseMove;

		// Token: 0x14000049 RID: 73
		// (add) Token: 0x060044DF RID: 17631
		// (remove) Token: 0x060044E0 RID: 17632
		public virtual extern event ChartEvents_BeforeRightClickEventHandler BeforeRightClick;

		// Token: 0x1400004A RID: 74
		// (add) Token: 0x060044E1 RID: 17633
		// (remove) Token: 0x060044E2 RID: 17634
		public virtual extern event ChartEvents_DragPlotEventHandler DragPlot;

		// Token: 0x1400004B RID: 75
		// (add) Token: 0x060044E3 RID: 17635
		// (remove) Token: 0x060044E4 RID: 17636
		public virtual extern event ChartEvents_DragOverEventHandler DragOver;

		// Token: 0x1400004C RID: 76
		// (add) Token: 0x060044E5 RID: 17637
		// (remove) Token: 0x060044E6 RID: 17638
		public virtual extern event ChartEvents_BeforeDoubleClickEventHandler BeforeDoubleClick;

		// Token: 0x1400004D RID: 77
		// (add) Token: 0x060044E7 RID: 17639
		// (remove) Token: 0x060044E8 RID: 17640
		public virtual extern event ChartEvents_SelectEventHandler ChartEvents_Event_Select;

		// Token: 0x1400004E RID: 78
		// (add) Token: 0x060044E9 RID: 17641
		// (remove) Token: 0x060044EA RID: 17642
		public virtual extern event ChartEvents_SeriesChangeEventHandler SeriesChange;

		// Token: 0x1400004F RID: 79
		// (add) Token: 0x060044EB RID: 17643
		// (remove) Token: 0x060044EC RID: 17644
		public virtual extern event ChartEvents_CalculateEventHandler Calculate;
	}
}
