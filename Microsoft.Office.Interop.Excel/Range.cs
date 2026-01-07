using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000222 RID: 546
	[Guid("00020846-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[ComImport]
	public interface Range
	{
		// Token: 0x17001298 RID: 4760
		// (get) Token: 0x06002583 RID: 9603
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001299 RID: 4761
		// (get) Token: 0x06002584 RID: 9604
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700129A RID: 4762
		// (get) Token: 0x06002585 RID: 9605
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06002586 RID: 9606
		[DispId(304)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Activate();

		// Token: 0x1700129B RID: 4763
		// (get) Token: 0x06002587 RID: 9607
		// (set) Token: 0x06002588 RID: 9608
		[DispId(1063)]
		object AddIndent { [DispId(1063)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1063)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700129C RID: 4764
		// (get) Token: 0x06002589 RID: 9609
		[DispId(236)]
		string Address { [DispId(236)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700129D RID: 4765
		// (get) Token: 0x0600258A RID: 9610
		[DispId(437)]
		string AddressLocal { [DispId(437)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x0600258B RID: 9611
		[DispId(876)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object AdvancedFilter([In] XlFilterAction Action, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CriteriaRange, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CopyToRange, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Unique);

		// Token: 0x0600258C RID: 9612
		[DispId(441)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ApplyNames([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Names, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IgnoreRelativeAbsolute, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object UseRowColumnNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object OmitColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object OmitRow, [In] XlApplyNamesOrder Order = XlApplyNamesOrder.xlRowThenColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AppendLast);

		// Token: 0x0600258D RID: 9613
		[DispId(448)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ApplyOutlineStyles();

		// Token: 0x1700129E RID: 4766
		// (get) Token: 0x0600258E RID: 9614
		[DispId(568)]
		Areas Areas { [DispId(568)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600258F RID: 9615
		[DispId(1185)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string AutoComplete([MarshalAs(UnmanagedType.BStr)] [In] string String);

		// Token: 0x06002590 RID: 9616
		[DispId(449)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object AutoFill([MarshalAs(UnmanagedType.Interface)] [In] Range Destination, [In] XlAutoFillType Type = XlAutoFillType.xlFillDefault);

		// Token: 0x06002591 RID: 9617
		[DispId(793)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object AutoFilter([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Field, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Criteria1, [In] XlAutoFilterOperator Operator = XlAutoFilterOperator.xlAnd, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Criteria2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object VisibleDropDown);

		// Token: 0x06002592 RID: 9618
		[DispId(237)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object AutoFit();

		// Token: 0x06002593 RID: 9619
		[DispId(114)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object AutoFormat([In] XlRangeAutoFormat Format = XlRangeAutoFormat.xlRangeAutoFormatClassic1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Number, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Font, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Alignment, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Border, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Pattern, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Width);

		// Token: 0x06002594 RID: 9620
		[DispId(1036)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object AutoOutline();

		// Token: 0x06002595 RID: 9621
		[DispId(1067)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object BorderAround([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LineStyle, [In] XlBorderWeight Weight = XlBorderWeight.xlThin, [In] XlColorIndex ColorIndex = XlColorIndex.xlColorIndexAutomatic, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Color);

		// Token: 0x1700129F RID: 4767
		// (get) Token: 0x06002596 RID: 9622
		[DispId(435)]
		Borders Borders { [DispId(435)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002597 RID: 9623
		[DispId(279)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Calculate();

		// Token: 0x170012A0 RID: 4768
		// (get) Token: 0x06002598 RID: 9624
		[DispId(238)]
		Range Cells { [DispId(238)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170012A1 RID: 4769
		// (get) Token: 0x06002599 RID: 9625
		[DispId(603)]
		Characters Characters { [DispId(603)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600259A RID: 9626
		[DispId(505)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object CheckSpelling([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CustomDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IgnoreUppercase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AlwaysSuggest, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SpellLang);

		// Token: 0x0600259B RID: 9627
		[DispId(111)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Clear();

		// Token: 0x0600259C RID: 9628
		[DispId(113)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearContents();

		// Token: 0x0600259D RID: 9629
		[DispId(112)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearFormats();

		// Token: 0x0600259E RID: 9630
		[DispId(239)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearNotes();

		// Token: 0x0600259F RID: 9631
		[DispId(1037)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearOutline();

		// Token: 0x170012A2 RID: 4770
		// (get) Token: 0x060025A0 RID: 9632
		[DispId(240)]
		int Column { [DispId(240)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x060025A1 RID: 9633
		[DispId(510)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range ColumnDifferences([MarshalAs(UnmanagedType.Struct)] [In] object Comparison);

		// Token: 0x170012A3 RID: 4771
		// (get) Token: 0x060025A2 RID: 9634
		[DispId(241)]
		Range Columns { [TypeLibFunc(1024)] [DispId(241)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170012A4 RID: 4772
		// (get) Token: 0x060025A3 RID: 9635
		// (set) Token: 0x060025A4 RID: 9636
		[DispId(242)]
		object ColumnWidth { [DispId(242)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(242)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x060025A5 RID: 9637
		[DispId(482)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Consolidate([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Sources, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Function, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TopRow, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LeftColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CreateLinks);

		// Token: 0x060025A6 RID: 9638
		[DispId(551)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Copy([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Destination);

		// Token: 0x060025A7 RID: 9639
		[DispId(1152)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		int CopyFromRecordset([MarshalAs(UnmanagedType.IUnknown)] [In] object Data, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object MaxRows, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object MaxColumns);

		// Token: 0x060025A8 RID: 9640
		[DispId(213)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object CopyPicture([In] XlPictureAppearance Appearance = XlPictureAppearance.xlScreen, [In] XlCopyPictureFormat Format = XlCopyPictureFormat.xlPicture);

		// Token: 0x170012A5 RID: 4773
		// (get) Token: 0x060025A9 RID: 9641
		[DispId(118)]
		int Count { [DispId(118)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x060025AA RID: 9642
		[DispId(457)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object CreateNames([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Top, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Left, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Bottom, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Right);

		// Token: 0x060025AB RID: 9643
		[DispId(458)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object CreatePublisher([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Edition, [In] XlPictureAppearance Appearance = XlPictureAppearance.xlScreen, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ContainsPICT, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ContainsBIFF, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ContainsRTF, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ContainsVALU);

		// Token: 0x170012A6 RID: 4774
		// (get) Token: 0x060025AC RID: 9644
		[DispId(501)]
		Range CurrentArray { [DispId(501)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170012A7 RID: 4775
		// (get) Token: 0x060025AD RID: 9645
		[DispId(243)]
		Range CurrentRegion { [DispId(243)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060025AE RID: 9646
		[DispId(565)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Cut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Destination);

		// Token: 0x060025AF RID: 9647
		[DispId(464)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object DataSeries([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Rowcol, [In] XlDataSeriesType Type = XlDataSeriesType.xlDataSeriesLinear, [In] XlDataSeriesDate Date = XlDataSeriesDate.xlDay, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Step, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Stop, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Trend);

		// Token: 0x170012A8 RID: 4776
		[DispId(0)]
		[IndexerName("_Default")]
		object this[[MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RowIndex, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnIndex]
		{
			[DispId(0)]
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Struct)]
			get;
			[DispId(0)]
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
			[param: MarshalAs(UnmanagedType.Struct)]
			[param: In]
			[param: Optional]
			set;
		}

		// Token: 0x060025B2 RID: 9650
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Shift);

		// Token: 0x170012A9 RID: 4777
		// (get) Token: 0x060025B3 RID: 9651
		[DispId(543)]
		Range Dependents { [DispId(543)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060025B4 RID: 9652
		[DispId(245)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object DialogBox();

		// Token: 0x170012AA RID: 4778
		// (get) Token: 0x060025B5 RID: 9653
		[DispId(545)]
		Range DirectDependents { [DispId(545)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170012AB RID: 4779
		// (get) Token: 0x060025B6 RID: 9654
		[DispId(546)]
		Range DirectPrecedents { [DispId(546)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060025B7 RID: 9655
		[DispId(1131)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object EditionOptions([In] XlEditionType Type, [In] XlEditionOptionsOption Option, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Reference, [In] XlPictureAppearance Appearance = XlPictureAppearance.xlScreen, [In] XlPictureAppearance ChartSize = XlPictureAppearance.xlScreen, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Format);

		// Token: 0x170012AC RID: 4780
		// (get) Token: 0x060025B8 RID: 9656
		[DispId(500)]
		Range End { [DispId(500)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170012AD RID: 4781
		// (get) Token: 0x060025B9 RID: 9657
		[DispId(246)]
		Range EntireColumn { [DispId(246)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170012AE RID: 4782
		// (get) Token: 0x060025BA RID: 9658
		[DispId(247)]
		Range EntireRow { [TypeLibFunc(1024)] [DispId(247)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060025BB RID: 9659
		[DispId(248)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object FillDown();

		// Token: 0x060025BC RID: 9660
		[DispId(249)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object FillLeft();

		// Token: 0x060025BD RID: 9661
		[DispId(250)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object FillRight();

		// Token: 0x060025BE RID: 9662
		[DispId(251)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object FillUp();

		// Token: 0x060025BF RID: 9663
		[DispId(398)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range Find([MarshalAs(UnmanagedType.Struct)] [In] object What, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object After, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LookIn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LookAt, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SearchOrder, [In] XlSearchDirection SearchDirection = XlSearchDirection.xlNext, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object MatchCase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object MatchByte, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SearchFormat);

		// Token: 0x060025C0 RID: 9664
		[DispId(399)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range FindNext([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object After);

		// Token: 0x060025C1 RID: 9665
		[DispId(400)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range FindPrevious([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object After);

		// Token: 0x170012AF RID: 4783
		// (get) Token: 0x060025C2 RID: 9666
		[DispId(146)]
		Font Font { [DispId(146)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170012B0 RID: 4784
		// (get) Token: 0x060025C3 RID: 9667
		// (set) Token: 0x060025C4 RID: 9668
		[DispId(261)]
		object Formula { [DispId(261)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(261)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170012B1 RID: 4785
		// (get) Token: 0x060025C5 RID: 9669
		// (set) Token: 0x060025C6 RID: 9670
		[DispId(586)]
		object FormulaArray { [DispId(586)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(586)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170012B2 RID: 4786
		// (get) Token: 0x060025C7 RID: 9671
		// (set) Token: 0x060025C8 RID: 9672
		[DispId(1380)]
		XlFormulaLabel FormulaLabel { [TypeLibFunc(64)] [DispId(1380)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1380)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012B3 RID: 4787
		// (get) Token: 0x060025C9 RID: 9673
		// (set) Token: 0x060025CA RID: 9674
		[DispId(262)]
		object FormulaHidden { [DispId(262)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(262)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170012B4 RID: 4788
		// (get) Token: 0x060025CB RID: 9675
		// (set) Token: 0x060025CC RID: 9676
		[DispId(263)]
		object FormulaLocal { [DispId(263)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(263)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170012B5 RID: 4789
		// (get) Token: 0x060025CD RID: 9677
		// (set) Token: 0x060025CE RID: 9678
		[DispId(264)]
		object FormulaR1C1 { [DispId(264)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(264)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170012B6 RID: 4790
		// (get) Token: 0x060025CF RID: 9679
		// (set) Token: 0x060025D0 RID: 9680
		[DispId(265)]
		object FormulaR1C1Local { [DispId(265)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(265)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x060025D1 RID: 9681
		[DispId(571)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object FunctionWizard();

		// Token: 0x060025D2 RID: 9682
		[DispId(472)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		bool GoalSeek([MarshalAs(UnmanagedType.Struct)] [In] object Goal, [MarshalAs(UnmanagedType.Interface)] [In] Range ChangingCell);

		// Token: 0x060025D3 RID: 9683
		[DispId(46)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Group([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Start, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object End, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object By, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Periods);

		// Token: 0x170012B7 RID: 4791
		// (get) Token: 0x060025D4 RID: 9684
		[DispId(266)]
		object HasArray { [DispId(266)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170012B8 RID: 4792
		// (get) Token: 0x060025D5 RID: 9685
		[DispId(267)]
		object HasFormula { [DispId(267)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170012B9 RID: 4793
		// (get) Token: 0x060025D6 RID: 9686
		[DispId(123)]
		object Height { [DispId(123)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170012BA RID: 4794
		// (get) Token: 0x060025D7 RID: 9687
		// (set) Token: 0x060025D8 RID: 9688
		[DispId(268)]
		object Hidden { [DispId(268)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(268)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170012BB RID: 4795
		// (get) Token: 0x060025D9 RID: 9689
		// (set) Token: 0x060025DA RID: 9690
		[DispId(136)]
		object HorizontalAlignment { [DispId(136)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(136)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170012BC RID: 4796
		// (get) Token: 0x060025DB RID: 9691
		// (set) Token: 0x060025DC RID: 9692
		[DispId(201)]
		object IndentLevel { [DispId(201)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(201)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x060025DD RID: 9693
		[DispId(1381)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void InsertIndent([In] int InsertAmount);

		// Token: 0x060025DE RID: 9694
		[DispId(252)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Insert([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Shift, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CopyOrigin);

		// Token: 0x170012BD RID: 4797
		// (get) Token: 0x060025DF RID: 9695
		[DispId(129)]
		Interior Interior { [DispId(129)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170012BE RID: 4798
		// (get) Token: 0x060025E0 RID: 9696
		// (set) Token: 0x060025E1 RID: 9697
		[DispId(170)]
		object Item { [DispId(170)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(170)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] [param: Optional] set; }

		// Token: 0x060025E2 RID: 9698
		[DispId(495)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Justify();

		// Token: 0x170012BF RID: 4799
		// (get) Token: 0x060025E3 RID: 9699
		[DispId(127)]
		object Left { [DispId(127)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170012C0 RID: 4800
		// (get) Token: 0x060025E4 RID: 9700
		[DispId(1187)]
		int ListHeaderRows { [DispId(1187)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x060025E5 RID: 9701
		[DispId(253)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ListNames();

		// Token: 0x170012C1 RID: 4801
		// (get) Token: 0x060025E6 RID: 9702
		[DispId(691)]
		XlLocationInTable LocationInTable { [DispId(691)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170012C2 RID: 4802
		// (get) Token: 0x060025E7 RID: 9703
		// (set) Token: 0x060025E8 RID: 9704
		[DispId(269)]
		object Locked { [DispId(269)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(269)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x060025E9 RID: 9705
		[DispId(564)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Merge([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Across);

		// Token: 0x060025EA RID: 9706
		[DispId(1384)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void UnMerge();

		// Token: 0x170012C3 RID: 4803
		// (get) Token: 0x060025EB RID: 9707
		[DispId(1385)]
		Range MergeArea { [DispId(1385)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170012C4 RID: 4804
		// (get) Token: 0x060025EC RID: 9708
		// (set) Token: 0x060025ED RID: 9709
		[DispId(208)]
		object MergeCells { [DispId(208)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(208)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170012C5 RID: 4805
		// (get) Token: 0x060025EE RID: 9710
		// (set) Token: 0x060025EF RID: 9711
		[DispId(110)]
		object Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x060025F0 RID: 9712
		[DispId(1032)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object NavigateArrow([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TowardPrecedent, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ArrowNumber, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LinkNumber);

		// Token: 0x060025F1 RID: 9713
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170012C6 RID: 4806
		// (get) Token: 0x060025F2 RID: 9714
		[DispId(502)]
		Range Next { [DispId(502)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060025F3 RID: 9715
		[DispId(1127)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string NoteText([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Text, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Start, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x170012C7 RID: 4807
		// (get) Token: 0x060025F4 RID: 9716
		// (set) Token: 0x060025F5 RID: 9717
		[DispId(193)]
		object NumberFormat { [DispId(193)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(193)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170012C8 RID: 4808
		// (get) Token: 0x060025F6 RID: 9718
		// (set) Token: 0x060025F7 RID: 9719
		[DispId(1097)]
		object NumberFormatLocal { [DispId(1097)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1097)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170012C9 RID: 4809
		// (get) Token: 0x060025F8 RID: 9720
		[DispId(254)]
		Range Offset { [DispId(254)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170012CA RID: 4810
		// (get) Token: 0x060025F9 RID: 9721
		// (set) Token: 0x060025FA RID: 9722
		[DispId(134)]
		object Orientation { [DispId(134)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(134)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170012CB RID: 4811
		// (get) Token: 0x060025FB RID: 9723
		// (set) Token: 0x060025FC RID: 9724
		[DispId(271)]
		object OutlineLevel { [DispId(271)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(271)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170012CC RID: 4812
		// (get) Token: 0x060025FD RID: 9725
		// (set) Token: 0x060025FE RID: 9726
		[DispId(255)]
		int PageBreak { [DispId(255)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(255)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060025FF RID: 9727
		[DispId(477)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Parse([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ParseLine, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Destination);

		// Token: 0x06002600 RID: 9728
		[TypeLibFunc(1088)]
		[DispId(1027)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object _PasteSpecial([In] XlPasteType Paste = XlPasteType.xlPasteAll, [In] XlPasteSpecialOperation Operation = XlPasteSpecialOperation.xlPasteSpecialOperationNone, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SkipBlanks, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Transpose);

		// Token: 0x170012CD RID: 4813
		// (get) Token: 0x06002601 RID: 9729
		[DispId(731)]
		PivotField PivotField { [DispId(731)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170012CE RID: 4814
		// (get) Token: 0x06002602 RID: 9730
		[DispId(740)]
		PivotItem PivotItem { [DispId(740)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170012CF RID: 4815
		// (get) Token: 0x06002603 RID: 9731
		[DispId(716)]
		PivotTable PivotTable { [DispId(716)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170012D0 RID: 4816
		// (get) Token: 0x06002604 RID: 9732
		[DispId(544)]
		Range Precedents { [DispId(544)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170012D1 RID: 4817
		// (get) Token: 0x06002605 RID: 9733
		[DispId(504)]
		object PrefixCharacter { [DispId(504)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170012D2 RID: 4818
		// (get) Token: 0x06002606 RID: 9734
		[DispId(503)]
		Range Previous { [DispId(503)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002607 RID: 9735
		[DispId(905)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object _PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Preview, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActivePrinter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Collate);

		// Token: 0x06002608 RID: 9736
		[DispId(281)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object PrintPreview([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object EnableChanges);

		// Token: 0x170012D3 RID: 4819
		// (get) Token: 0x06002609 RID: 9737
		[DispId(1386)]
		QueryTable QueryTable { [DispId(1386)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170012D4 RID: 4820
		// (get) Token: 0x0600260A RID: 9738
		[DispId(197)]
		Range Range { [DispId(197)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600260B RID: 9739
		[DispId(883)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object RemoveSubtotal();

		// Token: 0x0600260C RID: 9740
		[DispId(226)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		bool Replace([MarshalAs(UnmanagedType.Struct)] [In] object What, [MarshalAs(UnmanagedType.Struct)] [In] object Replacement, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LookAt, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SearchOrder, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object MatchCase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object MatchByte, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SearchFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReplaceFormat);

		// Token: 0x170012D5 RID: 4821
		// (get) Token: 0x0600260D RID: 9741
		[DispId(256)]
		Range Resize { [DispId(256)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170012D6 RID: 4822
		// (get) Token: 0x0600260E RID: 9742
		[DispId(257)]
		int Row { [DispId(257)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600260F RID: 9743
		[DispId(511)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range RowDifferences([MarshalAs(UnmanagedType.Struct)] [In] object Comparison);

		// Token: 0x170012D7 RID: 4823
		// (get) Token: 0x06002610 RID: 9744
		// (set) Token: 0x06002611 RID: 9745
		[DispId(272)]
		object RowHeight { [DispId(272)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(272)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170012D8 RID: 4824
		// (get) Token: 0x06002612 RID: 9746
		[DispId(258)]
		Range Rows { [TypeLibFunc(1024)] [DispId(258)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002613 RID: 9747
		[DispId(259)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Run([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg10, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg11, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg12, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg13, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg14, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg15, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg16, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg17, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg18, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg19, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg20, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg21, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg22, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg23, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg24, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg25, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg26, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg27, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg28, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg29, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg30);

		// Token: 0x06002614 RID: 9748
		[DispId(235)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x06002615 RID: 9749
		[DispId(496)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Show();

		// Token: 0x06002616 RID: 9750
		[DispId(877)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ShowDependents([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Remove);

		// Token: 0x170012D9 RID: 4825
		// (get) Token: 0x06002617 RID: 9751
		// (set) Token: 0x06002618 RID: 9752
		[DispId(585)]
		object ShowDetail { [DispId(585)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(585)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x06002619 RID: 9753
		[DispId(878)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ShowErrors();

		// Token: 0x0600261A RID: 9754
		[DispId(879)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ShowPrecedents([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Remove);

		// Token: 0x170012DA RID: 4826
		// (get) Token: 0x0600261B RID: 9755
		// (set) Token: 0x0600261C RID: 9756
		[DispId(209)]
		object ShrinkToFit { [DispId(209)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(209)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x0600261D RID: 9757
		[DispId(880)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Sort([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Key1, [In] XlSortOrder Order1 = XlSortOrder.xlAscending, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Key2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Type, [In] XlSortOrder Order2 = XlSortOrder.xlAscending, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Key3, [In] XlSortOrder Order3 = XlSortOrder.xlAscending, [In] XlYesNoGuess Header = XlYesNoGuess.xlNo, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object OrderCustom, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object MatchCase, [In] XlSortOrientation Orientation = XlSortOrientation.xlSortRows, [In] XlSortMethod SortMethod = XlSortMethod.xlPinYin, [In] XlSortDataOption DataOption1 = XlSortDataOption.xlSortNormal, [In] XlSortDataOption DataOption2 = XlSortDataOption.xlSortNormal, [In] XlSortDataOption DataOption3 = XlSortDataOption.xlSortNormal);

		// Token: 0x0600261E RID: 9758
		[DispId(881)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object SortSpecial([In] XlSortMethod SortMethod = XlSortMethod.xlPinYin, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Key1, [In] XlSortOrder Order1 = XlSortOrder.xlAscending, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Key2, [In] XlSortOrder Order2 = XlSortOrder.xlAscending, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Key3, [In] XlSortOrder Order3 = XlSortOrder.xlAscending, [In] XlYesNoGuess Header = XlYesNoGuess.xlNo, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object OrderCustom, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object MatchCase, [In] XlSortOrientation Orientation = XlSortOrientation.xlSortRows, [In] XlSortDataOption DataOption1 = XlSortDataOption.xlSortNormal, [In] XlSortDataOption DataOption2 = XlSortDataOption.xlSortNormal, [In] XlSortDataOption DataOption3 = XlSortDataOption.xlSortNormal);

		// Token: 0x170012DB RID: 4827
		// (get) Token: 0x0600261F RID: 9759
		[DispId(916)]
		SoundNote SoundNote { [DispId(916)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002620 RID: 9760
		[DispId(410)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range SpecialCells([In] XlCellType Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Value);

		// Token: 0x170012DC RID: 4828
		// (get) Token: 0x06002621 RID: 9761
		// (set) Token: 0x06002622 RID: 9762
		[DispId(260)]
		object Style { [DispId(260)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(260)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x06002623 RID: 9763
		[DispId(481)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object SubscribeTo([MarshalAs(UnmanagedType.BStr)] [In] string Edition, [In] XlSubscribeToFormat Format = XlSubscribeToFormat.xlSubscribeToText);

		// Token: 0x06002624 RID: 9764
		[DispId(882)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Subtotal([In] int GroupBy, [In] XlConsolidationFunction Function, [MarshalAs(UnmanagedType.Struct)] [In] object TotalList, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Replace, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PageBreaks, [In] XlSummaryRow SummaryBelowData = XlSummaryRow.xlSummaryBelow);

		// Token: 0x170012DD RID: 4829
		// (get) Token: 0x06002625 RID: 9765
		[DispId(273)]
		object Summary { [DispId(273)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x06002626 RID: 9766
		[DispId(497)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Table([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RowInput, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnInput);

		// Token: 0x170012DE RID: 4830
		// (get) Token: 0x06002627 RID: 9767
		[DispId(138)]
		object Text { [DispId(138)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x06002628 RID: 9768
		[DispId(1040)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object TextToColumns([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Destination, [In] XlTextParsingType DataType = XlTextParsingType.xlDelimited, [In] XlTextQualifier TextQualifier = XlTextQualifier.xlTextQualifierDoubleQuote, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ConsecutiveDelimiter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Tab, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Semicolon, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Comma, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Space, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Other, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object OtherChar, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FieldInfo, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DecimalSeparator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ThousandsSeparator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TrailingMinusNumbers);

		// Token: 0x170012DF RID: 4831
		// (get) Token: 0x06002629 RID: 9769
		[DispId(126)]
		object Top { [DispId(126)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x0600262A RID: 9770
		[DispId(244)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Ungroup();

		// Token: 0x170012E0 RID: 4832
		// (get) Token: 0x0600262B RID: 9771
		// (set) Token: 0x0600262C RID: 9772
		[DispId(274)]
		object UseStandardHeight { [DispId(274)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(274)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170012E1 RID: 4833
		// (get) Token: 0x0600262D RID: 9773
		// (set) Token: 0x0600262E RID: 9774
		[DispId(275)]
		object UseStandardWidth { [DispId(275)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(275)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170012E2 RID: 4834
		// (get) Token: 0x0600262F RID: 9775
		[DispId(1387)]
		Validation Validation { [DispId(1387)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170012E3 RID: 4835
		// (get) Token: 0x06002630 RID: 9776
		// (set) Token: 0x06002631 RID: 9777
		[DispId(6)]
		object Value { [DispId(6)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(6)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] [param: Optional] set; }

		// Token: 0x170012E4 RID: 4836
		// (get) Token: 0x06002632 RID: 9778
		// (set) Token: 0x06002633 RID: 9779
		[DispId(1388)]
		object Value2 { [DispId(1388)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1388)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170012E5 RID: 4837
		// (get) Token: 0x06002634 RID: 9780
		// (set) Token: 0x06002635 RID: 9781
		[DispId(137)]
		object VerticalAlignment { [DispId(137)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(137)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170012E6 RID: 4838
		// (get) Token: 0x06002636 RID: 9782
		[DispId(122)]
		object Width { [DispId(122)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170012E7 RID: 4839
		// (get) Token: 0x06002637 RID: 9783
		[DispId(348)]
		Worksheet Worksheet { [DispId(348)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170012E8 RID: 4840
		// (get) Token: 0x06002638 RID: 9784
		// (set) Token: 0x06002639 RID: 9785
		[DispId(276)]
		object WrapText { [DispId(276)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(276)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x0600263A RID: 9786
		[DispId(1389)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Comment AddComment([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Text);

		// Token: 0x170012E9 RID: 4841
		// (get) Token: 0x0600263B RID: 9787
		[DispId(910)]
		Comment Comment { [DispId(910)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600263C RID: 9788
		[DispId(1390)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ClearComments();

		// Token: 0x170012EA RID: 4842
		// (get) Token: 0x0600263D RID: 9789
		[DispId(1391)]
		Phonetic Phonetic { [DispId(1391)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170012EB RID: 4843
		// (get) Token: 0x0600263E RID: 9790
		[DispId(1392)]
		FormatConditions FormatConditions { [DispId(1392)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170012EC RID: 4844
		// (get) Token: 0x0600263F RID: 9791
		// (set) Token: 0x06002640 RID: 9792
		[DispId(975)]
		int ReadingOrder { [DispId(975)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(975)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012ED RID: 4845
		// (get) Token: 0x06002641 RID: 9793
		[DispId(1393)]
		Hyperlinks Hyperlinks { [DispId(1393)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170012EE RID: 4846
		// (get) Token: 0x06002642 RID: 9794
		[DispId(1811)]
		Phonetics Phonetics { [DispId(1811)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002643 RID: 9795
		[DispId(1812)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SetPhonetic();

		// Token: 0x170012EF RID: 4847
		// (get) Token: 0x06002644 RID: 9796
		// (set) Token: 0x06002645 RID: 9797
		[DispId(1813)]
		string ID { [DispId(1813)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1813)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06002646 RID: 9798
		[DispId(1772)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Preview, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActivePrinter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrToFileName);

		// Token: 0x170012F0 RID: 4848
		// (get) Token: 0x06002647 RID: 9799
		[DispId(2013)]
		PivotCell PivotCell { [DispId(2013)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002648 RID: 9800
		[DispId(2014)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Dirty();

		// Token: 0x170012F1 RID: 4849
		// (get) Token: 0x06002649 RID: 9801
		[DispId(2015)]
		Errors Errors { [DispId(2015)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170012F2 RID: 4850
		// (get) Token: 0x0600264A RID: 9802
		[DispId(2016)]
		SmartTags SmartTags { [DispId(2016)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600264B RID: 9803
		[DispId(2017)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Speak([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SpeakDirection, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SpeakFormulas);

		// Token: 0x0600264C RID: 9804
		[DispId(1928)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object PasteSpecial([In] XlPasteType Paste = XlPasteType.xlPasteAll, [In] XlPasteSpecialOperation Operation = XlPasteSpecialOperation.xlPasteSpecialOperationNone, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SkipBlanks, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Transpose);

		// Token: 0x170012F3 RID: 4851
		// (get) Token: 0x0600264D RID: 9805
		[DispId(2020)]
		bool AllowEdit { [DispId(2020)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170012F4 RID: 4852
		// (get) Token: 0x0600264E RID: 9806
		[DispId(2257)]
		ListObject ListObject { [DispId(2257)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170012F5 RID: 4853
		// (get) Token: 0x0600264F RID: 9807
		[DispId(2258)]
		XPath XPath { [DispId(2258)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170012F6 RID: 4854
		// (get) Token: 0x06002650 RID: 9808
		[DispId(2491)]
		Actions ServerActions { [DispId(2491)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002651 RID: 9809
		[DispId(2492)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void RemoveDuplicates([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Columns, [In] XlYesNoGuess Header = XlYesNoGuess.xlNo);

		// Token: 0x06002652 RID: 9810
		[DispId(2361)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object PrintOutEx([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Preview, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActivePrinter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrToFileName);

		// Token: 0x170012F7 RID: 4855
		// (get) Token: 0x06002653 RID: 9811
		[DispId(2123)]
		string MDX { [DispId(2123)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06002654 RID: 9812
		[DispId(2493)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ExportAsFixedFormat([In] XlFixedFormatType Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Quality, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IncludeDocProperties, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IgnorePrintAreas, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object OpenAfterPublish, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FixedFormatExtClassPtr);

		// Token: 0x170012F8 RID: 4856
		// (get) Token: 0x06002655 RID: 9813
		[DispId(2499)]
		object CountLarge { [DispId(2499)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x06002656 RID: 9814
		[DispId(2364)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object CalculateRowMajorOrder();
	}
}
