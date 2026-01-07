using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x020000E6 RID: 230
	[TypeLibType(4288)]
	[DefaultMember("Range")]
	[Guid("00020951-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Table
	{
		// Token: 0x17000311 RID: 785
		// (get) Token: 0x060005F3 RID: 1523
		[DispId(0)]
		[IndexerName("Range")]
		Range Range { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x060005F4 RID: 1524
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x060005F5 RID: 1525
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x060005F6 RID: 1526
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x060005F7 RID: 1527
		[DispId(100)]
		Columns Columns { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x060005F8 RID: 1528
		[DispId(101)]
		Rows Rows { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x060005F9 RID: 1529
		// (set) Token: 0x060005FA RID: 1530
		[DispId(1100)]
		Borders Borders { [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x060005FB RID: 1531
		[DispId(104)]
		Shading Shading { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x060005FC RID: 1532
		[DispId(105)]
		bool Uniform { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x060005FD RID: 1533
		[DispId(106)]
		int AutoFormatType { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060005FE RID: 1534
		[DispId(200)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select();

		// Token: 0x060005FF RID: 1535
		[DispId(9)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06000600 RID: 1536
		[DispId(10)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SortOld([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ExcludeHeader, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FieldNumber, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortFieldType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortOrder, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FieldNumber2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortFieldType2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortOrder2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FieldNumber3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortFieldType3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortOrder3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CaseSensitive, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LanguageID);

		// Token: 0x06000601 RID: 1537
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SortAscending();

		// Token: 0x06000602 RID: 1538
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SortDescending();

		// Token: 0x06000603 RID: 1539
		[DispId(14)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AutoFormat([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyBorders, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyShading, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyFont, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyColor, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyHeadingRows, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyLastRow, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyFirstColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyLastColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AutoFit);

		// Token: 0x06000604 RID: 1540
		[DispId(15)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UpdateAutoFormat();

		// Token: 0x06000605 RID: 1541
		[DispId(16)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range ConvertToTextOld([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Separator);

		// Token: 0x06000606 RID: 1542
		[DispId(17)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Cell Cell([In] int Row, [In] int Column);

		// Token: 0x06000607 RID: 1543
		[DispId(18)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Table Split([MarshalAs(UnmanagedType.Struct)] [In] ref object BeforeRow);

		// Token: 0x06000608 RID: 1544
		[DispId(19)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range ConvertToText([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Separator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NestedTables);

		// Token: 0x06000609 RID: 1545
		[DispId(20)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AutoFitBehavior([In] WdAutoFitBehavior Behavior);

		// Token: 0x0600060A RID: 1546
		[DispId(23)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Sort([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ExcludeHeader, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FieldNumber, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortFieldType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortOrder, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FieldNumber2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortFieldType2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortOrder2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FieldNumber3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortFieldType3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortOrder3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CaseSensitive, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object BidiSort, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreThe, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreKashida, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreDiacritics, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreHe, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LanguageID);

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x0600060B RID: 1547
		[DispId(107)]
		Tables Tables { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x0600060C RID: 1548
		[DispId(108)]
		int NestingLevel { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x0600060D RID: 1549
		// (set) Token: 0x0600060E RID: 1550
		[DispId(109)]
		bool AllowPageBreaks { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x0600060F RID: 1551
		// (set) Token: 0x06000610 RID: 1552
		[DispId(110)]
		bool AllowAutoFit { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x06000611 RID: 1553
		// (set) Token: 0x06000612 RID: 1554
		[DispId(111)]
		float PreferredWidth { [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x06000613 RID: 1555
		// (set) Token: 0x06000614 RID: 1556
		[DispId(112)]
		WdPreferredWidthType PreferredWidthType { [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x06000615 RID: 1557
		// (set) Token: 0x06000616 RID: 1558
		[DispId(113)]
		float TopPadding { [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x06000617 RID: 1559
		// (set) Token: 0x06000618 RID: 1560
		[DispId(114)]
		float BottomPadding { [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x06000619 RID: 1561
		// (set) Token: 0x0600061A RID: 1562
		[DispId(115)]
		float LeftPadding { [DispId(115)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(115)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x0600061B RID: 1563
		// (set) Token: 0x0600061C RID: 1564
		[DispId(116)]
		float RightPadding { [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x0600061D RID: 1565
		// (set) Token: 0x0600061E RID: 1566
		[DispId(117)]
		float Spacing { [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x0600061F RID: 1567
		// (set) Token: 0x06000620 RID: 1568
		[DispId(118)]
		WdTableDirection TableDirection { [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x06000621 RID: 1569
		// (set) Token: 0x06000622 RID: 1570
		[DispId(119)]
		string ID { [DispId(119)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(119)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
