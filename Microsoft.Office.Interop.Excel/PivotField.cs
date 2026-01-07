using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000244 RID: 580
	[InterfaceType(2)]
	[DefaultMember("_Default")]
	[Guid("00020874-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface PivotField
	{
		// Token: 0x17001491 RID: 5265
		// (get) Token: 0x06002960 RID: 10592
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001492 RID: 5266
		// (get) Token: 0x06002961 RID: 10593
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001493 RID: 5267
		// (get) Token: 0x06002962 RID: 10594
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001494 RID: 5268
		// (get) Token: 0x06002963 RID: 10595
		// (set) Token: 0x06002964 RID: 10596
		[DispId(316)]
		XlPivotFieldCalculation Calculation { [DispId(316)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(316)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001495 RID: 5269
		// (get) Token: 0x06002965 RID: 10597
		[DispId(736)]
		PivotField ChildField { [DispId(736)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001496 RID: 5270
		// (get) Token: 0x06002966 RID: 10598
		[DispId(730)]
		object ChildItems { [DispId(730)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17001497 RID: 5271
		// (get) Token: 0x06002967 RID: 10599
		// (set) Token: 0x06002968 RID: 10600
		[DispId(738)]
		object CurrentPage { [DispId(738)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(738)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001498 RID: 5272
		// (get) Token: 0x06002969 RID: 10601
		[DispId(720)]
		Range DataRange { [DispId(720)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001499 RID: 5273
		// (get) Token: 0x0600296A RID: 10602
		[DispId(722)]
		XlPivotFieldDataType DataType { [DispId(722)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700149A RID: 5274
		// (get) Token: 0x0600296B RID: 10603
		// (set) Token: 0x0600296C RID: 10604
		[DispId(0)]
		[IndexerName("_Default")]
		string _Default { [DispId(0)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(0)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700149B RID: 5275
		// (get) Token: 0x0600296D RID: 10605
		// (set) Token: 0x0600296E RID: 10606
		[DispId(899)]
		XlConsolidationFunction Function { [DispId(899)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(899)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700149C RID: 5276
		// (get) Token: 0x0600296F RID: 10607
		[DispId(723)]
		object GroupLevel { [DispId(723)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x1700149D RID: 5277
		// (get) Token: 0x06002970 RID: 10608
		[DispId(728)]
		object HiddenItems { [DispId(728)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x1700149E RID: 5278
		// (get) Token: 0x06002971 RID: 10609
		[DispId(719)]
		Range LabelRange { [DispId(719)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700149F RID: 5279
		// (get) Token: 0x06002972 RID: 10610
		// (set) Token: 0x06002973 RID: 10611
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170014A0 RID: 5280
		// (get) Token: 0x06002974 RID: 10612
		// (set) Token: 0x06002975 RID: 10613
		[DispId(193)]
		string NumberFormat { [DispId(193)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(193)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170014A1 RID: 5281
		// (get) Token: 0x06002976 RID: 10614
		// (set) Token: 0x06002977 RID: 10615
		[DispId(134)]
		XlPivotFieldOrientation Orientation { [DispId(134)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(134)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014A2 RID: 5282
		// (get) Token: 0x06002978 RID: 10616
		// (set) Token: 0x06002979 RID: 10617
		[DispId(452)]
		bool ShowAllItems { [DispId(452)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(452)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014A3 RID: 5283
		// (get) Token: 0x0600297A RID: 10618
		[DispId(732)]
		PivotField ParentField { [DispId(732)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170014A4 RID: 5284
		// (get) Token: 0x0600297B RID: 10619
		[DispId(729)]
		object ParentItems { [DispId(729)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x0600297C RID: 10620
		[DispId(737)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object PivotItems([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x170014A5 RID: 5285
		// (get) Token: 0x0600297D RID: 10621
		// (set) Token: 0x0600297E RID: 10622
		[DispId(133)]
		object Position { [DispId(133)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(133)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170014A6 RID: 5286
		// (get) Token: 0x0600297F RID: 10623
		[DispId(721)]
		string SourceName { [DispId(721)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170014A7 RID: 5287
		// (get) Token: 0x06002980 RID: 10624
		// (set) Token: 0x06002981 RID: 10625
		[DispId(733)]
		object Subtotals { [DispId(733)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(733)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] [param: Optional] set; }

		// Token: 0x170014A8 RID: 5288
		// (get) Token: 0x06002982 RID: 10626
		// (set) Token: 0x06002983 RID: 10627
		[DispId(734)]
		object BaseField { [DispId(734)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(734)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170014A9 RID: 5289
		// (get) Token: 0x06002984 RID: 10628
		// (set) Token: 0x06002985 RID: 10629
		[DispId(735)]
		object BaseItem { [DispId(735)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(735)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170014AA RID: 5290
		// (get) Token: 0x06002986 RID: 10630
		[DispId(724)]
		object TotalLevels { [DispId(724)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170014AB RID: 5291
		// (get) Token: 0x06002987 RID: 10631
		// (set) Token: 0x06002988 RID: 10632
		[DispId(6)]
		string Value { [DispId(6)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(6)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170014AC RID: 5292
		// (get) Token: 0x06002989 RID: 10633
		[DispId(727)]
		object VisibleItems { [DispId(727)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x0600298A RID: 10634
		[DispId(1507)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		CalculatedItems CalculatedItems();

		// Token: 0x0600298B RID: 10635
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x170014AD RID: 5293
		// (get) Token: 0x0600298C RID: 10636
		// (set) Token: 0x0600298D RID: 10637
		[DispId(1508)]
		bool DragToColumn { [DispId(1508)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1508)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014AE RID: 5294
		// (get) Token: 0x0600298E RID: 10638
		// (set) Token: 0x0600298F RID: 10639
		[DispId(1509)]
		bool DragToHide { [DispId(1509)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1509)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014AF RID: 5295
		// (get) Token: 0x06002990 RID: 10640
		// (set) Token: 0x06002991 RID: 10641
		[DispId(1510)]
		bool DragToPage { [DispId(1510)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1510)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014B0 RID: 5296
		// (get) Token: 0x06002992 RID: 10642
		// (set) Token: 0x06002993 RID: 10643
		[DispId(1511)]
		bool DragToRow { [DispId(1511)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1511)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014B1 RID: 5297
		// (get) Token: 0x06002994 RID: 10644
		// (set) Token: 0x06002995 RID: 10645
		[DispId(1844)]
		bool DragToData { [DispId(1844)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1844)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014B2 RID: 5298
		// (get) Token: 0x06002996 RID: 10646
		// (set) Token: 0x06002997 RID: 10647
		[DispId(261)]
		string Formula { [DispId(261)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(261)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170014B3 RID: 5299
		// (get) Token: 0x06002998 RID: 10648
		[DispId(1512)]
		bool IsCalculated { [DispId(1512)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170014B4 RID: 5300
		// (get) Token: 0x06002999 RID: 10649
		[DispId(372)]
		int MemoryUsed { [DispId(372)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170014B5 RID: 5301
		// (get) Token: 0x0600299A RID: 10650
		// (set) Token: 0x0600299B RID: 10651
		[DispId(1513)]
		bool ServerBased { [DispId(1513)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1513)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600299C RID: 10652
		[TypeLibFunc(1088)]
		[DispId(2579)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void AutoSort([In] int Order, [MarshalAs(UnmanagedType.BStr)] [In] string Field);

		// Token: 0x0600299D RID: 10653
		[DispId(1515)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void AutoShow([In] int Type, [In] int Range, [In] int Count, [MarshalAs(UnmanagedType.BStr)] [In] string Field);

		// Token: 0x170014B6 RID: 5302
		// (get) Token: 0x0600299E RID: 10654
		[DispId(1516)]
		int AutoSortOrder { [DispId(1516)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170014B7 RID: 5303
		// (get) Token: 0x0600299F RID: 10655
		[DispId(1517)]
		string AutoSortField { [DispId(1517)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170014B8 RID: 5304
		// (get) Token: 0x060029A0 RID: 10656
		[DispId(1518)]
		int AutoShowType { [DispId(1518)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170014B9 RID: 5305
		// (get) Token: 0x060029A1 RID: 10657
		[DispId(1519)]
		int AutoShowRange { [DispId(1519)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170014BA RID: 5306
		// (get) Token: 0x060029A2 RID: 10658
		[DispId(1520)]
		int AutoShowCount { [DispId(1520)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170014BB RID: 5307
		// (get) Token: 0x060029A3 RID: 10659
		[DispId(1521)]
		string AutoShowField { [DispId(1521)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170014BC RID: 5308
		// (get) Token: 0x060029A4 RID: 10660
		// (set) Token: 0x060029A5 RID: 10661
		[DispId(1845)]
		bool LayoutBlankLine { [DispId(1845)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1845)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014BD RID: 5309
		// (get) Token: 0x060029A6 RID: 10662
		// (set) Token: 0x060029A7 RID: 10663
		[DispId(1846)]
		XlSubtototalLocationType LayoutSubtotalLocation { [DispId(1846)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1846)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014BE RID: 5310
		// (get) Token: 0x060029A8 RID: 10664
		// (set) Token: 0x060029A9 RID: 10665
		[DispId(1847)]
		bool LayoutPageBreak { [DispId(1847)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1847)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014BF RID: 5311
		// (get) Token: 0x060029AA RID: 10666
		// (set) Token: 0x060029AB RID: 10667
		[DispId(1848)]
		XlLayoutFormType LayoutForm { [DispId(1848)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1848)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014C0 RID: 5312
		// (get) Token: 0x060029AC RID: 10668
		// (set) Token: 0x060029AD RID: 10669
		[DispId(1849)]
		string SubtotalName { [DispId(1849)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1849)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170014C1 RID: 5313
		// (get) Token: 0x060029AE RID: 10670
		// (set) Token: 0x060029AF RID: 10671
		[DispId(139)]
		string Caption { [DispId(139)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(139)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170014C2 RID: 5314
		// (get) Token: 0x060029B0 RID: 10672
		// (set) Token: 0x060029B1 RID: 10673
		[DispId(1850)]
		bool DrilledDown { [DispId(1850)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1850)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014C3 RID: 5315
		// (get) Token: 0x060029B2 RID: 10674
		[DispId(1851)]
		CubeField CubeField { [DispId(1851)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170014C4 RID: 5316
		// (get) Token: 0x060029B3 RID: 10675
		// (set) Token: 0x060029B4 RID: 10676
		[DispId(1852)]
		string CurrentPageName { [DispId(1852)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1852)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170014C5 RID: 5317
		// (get) Token: 0x060029B5 RID: 10677
		// (set) Token: 0x060029B6 RID: 10678
		[DispId(2084)]
		string StandardFormula { [DispId(2084)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2084)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170014C6 RID: 5318
		// (get) Token: 0x060029B7 RID: 10679
		// (set) Token: 0x060029B8 RID: 10680
		[DispId(2139)]
		object HiddenItemsList { [DispId(2139)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(2139)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170014C7 RID: 5319
		// (get) Token: 0x060029B9 RID: 10681
		// (set) Token: 0x060029BA RID: 10682
		[DispId(2140)]
		bool DatabaseSort { [DispId(2140)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2140)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014C8 RID: 5320
		// (get) Token: 0x060029BB RID: 10683
		[DispId(2141)]
		bool IsMemberProperty { [DispId(2141)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170014C9 RID: 5321
		// (get) Token: 0x060029BC RID: 10684
		[DispId(2142)]
		PivotField PropertyParentField { [DispId(2142)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170014CA RID: 5322
		// (get) Token: 0x060029BD RID: 10685
		// (set) Token: 0x060029BE RID: 10686
		[DispId(2143)]
		int PropertyOrder { [DispId(2143)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2143)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014CB RID: 5323
		// (get) Token: 0x060029BF RID: 10687
		// (set) Token: 0x060029C0 RID: 10688
		[DispId(2144)]
		bool EnableItemSelection { [DispId(2144)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2144)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014CC RID: 5324
		// (get) Token: 0x060029C1 RID: 10689
		// (set) Token: 0x060029C2 RID: 10690
		[DispId(2145)]
		object CurrentPageList { [DispId(2145)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(2145)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x060029C3 RID: 10691
		[DispId(2146)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void AddPageItem([MarshalAs(UnmanagedType.BStr)] [In] string Item, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ClearList);

		// Token: 0x170014CD RID: 5325
		// (get) Token: 0x060029C4 RID: 10692
		// (set) Token: 0x060029C5 RID: 10693
		[DispId(268)]
		bool Hidden { [DispId(268)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(268)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060029C6 RID: 10694
		[DispId(2580)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void DrillTo([MarshalAs(UnmanagedType.BStr)] [In] string Field);

		// Token: 0x170014CE RID: 5326
		// (get) Token: 0x060029C7 RID: 10695
		// (set) Token: 0x060029C8 RID: 10696
		[DispId(2581)]
		bool UseMemberPropertyAsCaption { [DispId(2581)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2581)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014CF RID: 5327
		// (get) Token: 0x060029C9 RID: 10697
		// (set) Token: 0x060029CA RID: 10698
		[DispId(2582)]
		string MemberPropertyCaption { [DispId(2582)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2582)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170014D0 RID: 5328
		// (get) Token: 0x060029CB RID: 10699
		// (set) Token: 0x060029CC RID: 10700
		[DispId(2583)]
		bool DisplayAsTooltip { [DispId(2583)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2583)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014D1 RID: 5329
		// (get) Token: 0x060029CD RID: 10701
		// (set) Token: 0x060029CE RID: 10702
		[DispId(2584)]
		bool DisplayInReport { [DispId(2584)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2584)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014D2 RID: 5330
		// (get) Token: 0x060029CF RID: 10703
		[DispId(2585)]
		bool DisplayAsCaption { [DispId(2585)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170014D3 RID: 5331
		// (get) Token: 0x060029D0 RID: 10704
		// (set) Token: 0x060029D1 RID: 10705
		[DispId(2586)]
		bool LayoutCompactRow { [DispId(2586)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2586)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014D4 RID: 5332
		// (get) Token: 0x060029D2 RID: 10706
		// (set) Token: 0x060029D3 RID: 10707
		[DispId(2587)]
		bool IncludeNewItemsInFilter { [DispId(2587)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2587)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014D5 RID: 5333
		// (get) Token: 0x060029D4 RID: 10708
		// (set) Token: 0x060029D5 RID: 10709
		[DispId(2588)]
		object VisibleItemsList { [DispId(2588)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(2588)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170014D6 RID: 5334
		// (get) Token: 0x060029D6 RID: 10710
		[DispId(2589)]
		PivotFilters PivotFilters { [DispId(2589)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170014D7 RID: 5335
		// (get) Token: 0x060029D7 RID: 10711
		[DispId(2590)]
		PivotLine AutoSortPivotLine { [DispId(2590)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170014D8 RID: 5336
		// (get) Token: 0x060029D8 RID: 10712
		[DispId(2591)]
		int AutoSortCustomSubtotal { [DispId(2591)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170014D9 RID: 5337
		// (get) Token: 0x060029D9 RID: 10713
		[DispId(2592)]
		bool ShowingInAxis { [DispId(2592)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170014DA RID: 5338
		// (get) Token: 0x060029DA RID: 10714
		// (set) Token: 0x060029DB RID: 10715
		[DispId(2184)]
		bool EnableMultiplePageItems { [DispId(2184)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2184)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014DB RID: 5339
		// (get) Token: 0x060029DC RID: 10716
		[DispId(2593)]
		bool AllItemsVisible { [DispId(2593)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x060029DD RID: 10717
		[DispId(2594)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ClearManualFilter();

		// Token: 0x060029DE RID: 10718
		[DispId(2561)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ClearAllFilters();

		// Token: 0x060029DF RID: 10719
		[DispId(2595)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ClearValueFilters();

		// Token: 0x060029E0 RID: 10720
		[DispId(2596)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ClearLabelFilters();

		// Token: 0x060029E1 RID: 10721
		[DispId(1514)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void AutoSortEx([In] int Order, [MarshalAs(UnmanagedType.BStr)] [In] string Field, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PivotLine, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CustomSubtotal);

		// Token: 0x170014DC RID: 5340
		// (get) Token: 0x060029E2 RID: 10722
		[DispId(2599)]
		string SourceCaption { [DispId(2599)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170014DD RID: 5341
		// (get) Token: 0x060029E3 RID: 10723
		// (set) Token: 0x060029E4 RID: 10724
		[DispId(585)]
		bool ShowDetail { [DispId(585)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(585)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
