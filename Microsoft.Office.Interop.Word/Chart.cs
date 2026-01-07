using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020002E0 RID: 736
	[TypeLibType(4288)]
	[Guid("6FFA84BB-A350-4442-BB53-A43653459A84")]
	[ComImport]
	public interface Chart
	{
		// Token: 0x17001109 RID: 4361
		// (get) Token: 0x06002106 RID: 8454
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700110A RID: 4362
		// (get) Token: 0x06002107 RID: 8455
		// (set) Token: 0x06002108 RID: 8456
		[DispId(1610743809)]
		bool HasTitle { [LCIDConversion(0)] [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700110B RID: 4363
		// (get) Token: 0x06002109 RID: 8457
		[DispId(1610743811)]
		ChartTitle ChartTitle { [DispId(1610743811)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700110C RID: 4364
		// (get) Token: 0x0600210A RID: 8458
		// (set) Token: 0x0600210B RID: 8459
		[DispId(1610743812)]
		int DepthPercent { [LCIDConversion(0)] [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743812)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700110D RID: 4365
		// (get) Token: 0x0600210C RID: 8460
		// (set) Token: 0x0600210D RID: 8461
		[DispId(1610743814)]
		int Elevation { [LCIDConversion(0)] [DispId(1610743814)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743814)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700110E RID: 4366
		// (get) Token: 0x0600210E RID: 8462
		// (set) Token: 0x0600210F RID: 8463
		[DispId(1610743816)]
		int GapDepth { [LCIDConversion(0)] [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700110F RID: 4367
		// (get) Token: 0x06002110 RID: 8464
		// (set) Token: 0x06002111 RID: 8465
		[DispId(1610743818)]
		int HeightPercent { [DispId(1610743818)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(1610743818)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001110 RID: 4368
		// (get) Token: 0x06002112 RID: 8466
		// (set) Token: 0x06002113 RID: 8467
		[DispId(1610743820)]
		int Perspective { [LCIDConversion(0)] [DispId(1610743820)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743820)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001111 RID: 4369
		// (get) Token: 0x06002114 RID: 8468
		// (set) Token: 0x06002115 RID: 8469
		[DispId(1610743822)]
		object RightAngleAxes { [LCIDConversion(0)] [DispId(1610743822)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [LCIDConversion(0)] [DispId(1610743822)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001112 RID: 4370
		// (get) Token: 0x06002116 RID: 8470
		// (set) Token: 0x06002117 RID: 8471
		[DispId(1610743824)]
		object Rotation { [DispId(1610743824)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743824)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001113 RID: 4371
		// (get) Token: 0x06002118 RID: 8472
		// (set) Token: 0x06002119 RID: 8473
		[DispId(1610743826)]
		XlDisplayBlanksAs DisplayBlanksAs { [DispId(1610743826)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(1610743826)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001114 RID: 4372
		// (get) Token: 0x0600211A RID: 8474
		[DispId(8)]
		object ChartGroups { [LCIDConversion(1)] [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600211B RID: 8475
		[LCIDConversion(1)]
		[DispId(68)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object SeriesCollection([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17001115 RID: 4373
		// (get) Token: 0x0600211C RID: 8476
		// (set) Token: 0x0600211D RID: 8477
		[DispId(109)]
		int SubType { [TypeLibFunc(64)] [LCIDConversion(0)] [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(109)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001116 RID: 4374
		// (get) Token: 0x0600211E RID: 8478
		// (set) Token: 0x0600211F RID: 8479
		[DispId(108)]
		int Type { [DispId(108)] [LCIDConversion(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [LCIDConversion(0)] [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001117 RID: 4375
		// (get) Token: 0x06002120 RID: 8480
		[DispId(79)]
		Corners Corners { [DispId(79)] [LCIDConversion(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002121 RID: 8481
		[LCIDConversion(10)]
		[DispId(1922)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ApplyDataLabels([In] XlDataLabelsType Type = XlDataLabelsType.xlDataLabelsShowValue, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LegendKey, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HasLeaderLines, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowSeriesName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowCategoryName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowValue, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowPercentage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowBubbleSize, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Separator);

		// Token: 0x17001118 RID: 4376
		// (get) Token: 0x06002122 RID: 8482
		// (set) Token: 0x06002123 RID: 8483
		[DispId(1400)]
		XlChartType ChartType { [DispId(1400)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1400)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001119 RID: 4377
		// (get) Token: 0x06002124 RID: 8484
		// (set) Token: 0x06002125 RID: 8485
		[DispId(1396)]
		bool HasDataTable { [DispId(1396)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1396)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002126 RID: 8486
		[DispId(1401)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ApplyCustomType([In] XlChartType ChartType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TypeName);

		// Token: 0x06002127 RID: 8487
		[DispId(1409)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void GetChartElement([In] int x, [In] int y, out int ElementID, out int Arg1, out int Arg2);

		// Token: 0x06002128 RID: 8488
		[DispId(1413)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetSourceData([MarshalAs(UnmanagedType.BStr)] [In] string Source, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PlotBy);

		// Token: 0x1700111A RID: 4378
		// (get) Token: 0x06002129 RID: 8489
		// (set) Token: 0x0600212A RID: 8490
		[DispId(202)]
		XlRowCol PlotBy { [DispId(202)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(202)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700111B RID: 4379
		// (get) Token: 0x0600212B RID: 8491
		// (set) Token: 0x0600212C RID: 8492
		[DispId(53)]
		bool HasLegend { [LCIDConversion(0)] [DispId(53)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(53)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700111C RID: 4380
		// (get) Token: 0x0600212D RID: 8493
		[DispId(84)]
		Legend Legend { [DispId(84)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600212E RID: 8494
		[DispId(1610743861)]
		[LCIDConversion(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Axes([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Type, [In] XlAxisGroup AxisGroup = XlAxisGroup.xlPrimary);

		// Token: 0x1700111D RID: 4381
		// (get) Token: 0x0600212F RID: 8495
		// (set) Token: 0x06002130 RID: 8496
		[DispId(1610743862)]
		object HasAxis { [LCIDConversion(2)] [DispId(1610743862)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743862)] [LCIDConversion(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] [param: Optional] set; }

		// Token: 0x1700111E RID: 4382
		// (get) Token: 0x06002131 RID: 8497
		[DispId(1610743864)]
		Walls Walls { [DispId(1610743864)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700111F RID: 4383
		// (get) Token: 0x06002132 RID: 8498
		[DispId(1610743865)]
		Floor Floor { [LCIDConversion(0)] [DispId(1610743865)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001120 RID: 4384
		// (get) Token: 0x06002133 RID: 8499
		[DispId(1610743866)]
		PlotArea PlotArea { [DispId(1610743866)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001121 RID: 4385
		// (get) Token: 0x06002134 RID: 8500
		// (set) Token: 0x06002135 RID: 8501
		[DispId(92)]
		bool PlotVisibleOnly { [DispId(92)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(92)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001122 RID: 4386
		// (get) Token: 0x06002136 RID: 8502
		[DispId(1610743869)]
		ChartArea ChartArea { [LCIDConversion(0)] [DispId(1610743869)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002137 RID: 8503
		[DispId(1610743870)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AutoFormat([In] int Gallery, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Format);

		// Token: 0x17001123 RID: 4387
		// (get) Token: 0x06002138 RID: 8504
		// (set) Token: 0x06002139 RID: 8505
		[DispId(1610743871)]
		bool AutoScaling { [LCIDConversion(0)] [DispId(1610743871)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(1610743871)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600213A RID: 8506
		[DispId(1610743873)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetBackgroundPicture([MarshalAs(UnmanagedType.BStr)] [In] string FileName);

		// Token: 0x0600213B RID: 8507
		[LCIDConversion(11)]
		[DispId(1610743874)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ChartWizard([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Source, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Gallery, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PlotBy, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CategoryLabels, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SeriesLabels, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HasLegend, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Title, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CategoryTitle, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ValueTitle, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ExtraTitle);

		// Token: 0x0600213C RID: 8508
		[LCIDConversion(3)]
		[DispId(1610743875)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CopyPicture([In] XlPictureAppearance Appearance = XlPictureAppearance.xlScreen, [In] XlCopyPictureFormat Format = XlCopyPictureFormat.xlPicture, [In] XlPictureAppearance Size = XlPictureAppearance.xlPrinter);

		// Token: 0x17001124 RID: 4388
		// (get) Token: 0x0600213D RID: 8509
		[DispId(1610743876)]
		DataTable DataTable { [DispId(1610743876)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600213E RID: 8510
		[DispId(1610743879)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Paste([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Type);

		// Token: 0x17001125 RID: 4389
		// (get) Token: 0x0600213F RID: 8511
		// (set) Token: 0x06002140 RID: 8512
		[DispId(1610743880)]
		XlBarShape BarShape { [DispId(1610743880)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743880)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002141 RID: 8513
		[DispId(1610743882)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool Export([MarshalAs(UnmanagedType.BStr)] [In] string FileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FilterName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Interactive);

		// Token: 0x06002142 RID: 8514
		[DispId(1610743883)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetDefaultChart([MarshalAs(UnmanagedType.Struct)] [In] object Name);

		// Token: 0x06002143 RID: 8515
		[DispId(1610743884)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ApplyChartTemplate([MarshalAs(UnmanagedType.BStr)] [In] string FileName);

		// Token: 0x06002144 RID: 8516
		[DispId(1610743885)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SaveChartTemplate([MarshalAs(UnmanagedType.BStr)] [In] string FileName);

		// Token: 0x17001126 RID: 4390
		// (get) Token: 0x06002145 RID: 8517
		[DispId(2377)]
		Walls SideWall { [DispId(2377)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001127 RID: 4391
		// (get) Token: 0x06002146 RID: 8518
		[DispId(2378)]
		Walls BackWall { [DispId(2378)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001128 RID: 4392
		// (get) Token: 0x06002147 RID: 8519
		// (set) Token: 0x06002148 RID: 8520
		[DispId(2465)]
		object ChartStyle { [DispId(2465)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(2465)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x06002149 RID: 8521
		[DispId(2466)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ClearToMatchStyle();

		// Token: 0x17001129 RID: 4393
		// (get) Token: 0x0600214A RID: 8522
		[DispId(1814)]
		object PivotLayout { [DispId(1814)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700112A RID: 4394
		// (get) Token: 0x0600214B RID: 8523
		// (set) Token: 0x0600214C RID: 8524
		[DispId(1815)]
		bool HasPivotFields { [DispId(1815)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1815)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700112B RID: 4395
		// (get) Token: 0x0600214D RID: 8525
		// (set) Token: 0x0600214E RID: 8526
		[DispId(1610743895)]
		bool ShowDataLabelsOverMaximum { [DispId(1610743895)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743895)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600214F RID: 8527
		[DispId(2468)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ApplyLayout([In] int Layout, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ChartType);

		// Token: 0x06002150 RID: 8528
		[DispId(1610743899)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Refresh();

		// Token: 0x06002151 RID: 8529
		[DispId(1610743900)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetElement([In] MsoChartElementType Element);

		// Token: 0x1700112C RID: 4396
		// (get) Token: 0x06002152 RID: 8530
		[DispId(1610743901)]
		ChartData ChartData { [DispId(1610743901)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700112D RID: 4397
		// (get) Token: 0x06002153 RID: 8531
		[DispId(1610743903)]
		object Shapes { [DispId(1610743903)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700112E RID: 4398
		// (get) Token: 0x06002154 RID: 8532
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700112F RID: 4399
		// (get) Token: 0x06002155 RID: 8533
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001130 RID: 4400
		// (get) Token: 0x06002156 RID: 8534
		[DispId(17)]
		ChartGroup Area3DGroup { [TypeLibFunc(64)] [LCIDConversion(0)] [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002157 RID: 8535
		[DispId(9)]
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object AreaGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17001131 RID: 4401
		// (get) Token: 0x06002158 RID: 8536
		[DispId(18)]
		ChartGroup Bar3DGroup { [LCIDConversion(0)] [DispId(18)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002159 RID: 8537
		[LCIDConversion(1)]
		[DispId(10)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object BarGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17001132 RID: 4402
		// (get) Token: 0x0600215A RID: 8538
		[DispId(19)]
		ChartGroup Column3DGroup { [LCIDConversion(0)] [DispId(19)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600215B RID: 8539
		[DispId(11)]
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object ColumnGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17001133 RID: 4403
		// (get) Token: 0x0600215C RID: 8540
		[DispId(20)]
		ChartGroup Line3DGroup { [DispId(20)] [LCIDConversion(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600215D RID: 8541
		[DispId(12)]
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object LineGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17001134 RID: 4404
		// (get) Token: 0x0600215E RID: 8542
		[DispId(21)]
		ChartGroup Pie3DGroup { [LCIDConversion(0)] [DispId(21)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600215F RID: 8543
		[LCIDConversion(1)]
		[DispId(13)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object PieGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06002160 RID: 8544
		[DispId(14)]
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object DoughnutGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06002161 RID: 8545
		[TypeLibFunc(64)]
		[DispId(15)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object RadarGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17001135 RID: 4405
		// (get) Token: 0x06002162 RID: 8546
		[DispId(22)]
		ChartGroup SurfaceGroup { [DispId(22)] [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002163 RID: 8547
		[DispId(16)]
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object XYGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06002164 RID: 8548
		[DispId(117)]
		[LCIDConversion(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x06002165 RID: 8549
		[DispId(551)]
		[LCIDConversion(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Copy([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Before, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object After);

		// Token: 0x06002166 RID: 8550
		[DispId(235)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Replace);

		// Token: 0x17001136 RID: 4406
		// (get) Token: 0x06002167 RID: 8551
		// (set) Token: 0x06002168 RID: 8552
		[DispId(2844)]
		bool ShowReportFilterFieldButtons { [DispId(2844)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2844)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001137 RID: 4407
		// (get) Token: 0x06002169 RID: 8553
		// (set) Token: 0x0600216A RID: 8554
		[DispId(2845)]
		bool ShowLegendFieldButtons { [DispId(2845)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2845)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001138 RID: 4408
		// (get) Token: 0x0600216B RID: 8555
		// (set) Token: 0x0600216C RID: 8556
		[DispId(2846)]
		bool ShowAxisFieldButtons { [DispId(2846)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2846)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001139 RID: 4409
		// (get) Token: 0x0600216D RID: 8557
		// (set) Token: 0x0600216E RID: 8558
		[DispId(2847)]
		bool ShowValueFieldButtons { [DispId(2847)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2847)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700113A RID: 4410
		// (get) Token: 0x0600216F RID: 8559
		// (set) Token: 0x06002170 RID: 8560
		[DispId(2848)]
		bool ShowAllFieldButtons { [DispId(2848)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2848)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
