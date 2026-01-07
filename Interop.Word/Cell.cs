using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x020000E9 RID: 233
	[DefaultMember("Range")]
	[Guid("0002094E-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Cell
	{
		// Token: 0x1700034C RID: 844
		// (get) Token: 0x06000660 RID: 1632
		[DispId(0)]
		[IndexerName("Range")]
		Range Range { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x06000661 RID: 1633
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x06000662 RID: 1634
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700034F RID: 847
		// (get) Token: 0x06000663 RID: 1635
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000350 RID: 848
		// (get) Token: 0x06000664 RID: 1636
		[DispId(4)]
		int RowIndex { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000351 RID: 849
		// (get) Token: 0x06000665 RID: 1637
		[DispId(5)]
		int ColumnIndex { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000352 RID: 850
		// (get) Token: 0x06000666 RID: 1638
		// (set) Token: 0x06000667 RID: 1639
		[DispId(6)]
		float Width { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000353 RID: 851
		// (get) Token: 0x06000668 RID: 1640
		// (set) Token: 0x06000669 RID: 1641
		[DispId(7)]
		float Height { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000354 RID: 852
		// (get) Token: 0x0600066A RID: 1642
		// (set) Token: 0x0600066B RID: 1643
		[DispId(8)]
		WdRowHeightRule HeightRule { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000355 RID: 853
		// (get) Token: 0x0600066C RID: 1644
		// (set) Token: 0x0600066D RID: 1645
		[DispId(1104)]
		WdCellVerticalAlignment VerticalAlignment { [DispId(1104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000356 RID: 854
		// (get) Token: 0x0600066E RID: 1646
		[DispId(101)]
		Column Column { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000357 RID: 855
		// (get) Token: 0x0600066F RID: 1647
		[DispId(102)]
		Row Row { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000358 RID: 856
		// (get) Token: 0x06000670 RID: 1648
		[DispId(103)]
		Cell Next { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000359 RID: 857
		// (get) Token: 0x06000671 RID: 1649
		[DispId(104)]
		Cell Previous { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700035A RID: 858
		// (get) Token: 0x06000672 RID: 1650
		[DispId(105)]
		Shading Shading { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700035B RID: 859
		// (get) Token: 0x06000673 RID: 1651
		// (set) Token: 0x06000674 RID: 1652
		[DispId(1100)]
		Borders Borders { [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x06000675 RID: 1653
		[DispId(65535)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select();

		// Token: 0x06000676 RID: 1654
		[DispId(200)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ShiftCells);

		// Token: 0x06000677 RID: 1655
		[DispId(201)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Formula([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Formula, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumFormat);

		// Token: 0x06000678 RID: 1656
		[DispId(202)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetWidth([In] float ColumnWidth, [In] WdRulerStyle RulerStyle);

		// Token: 0x06000679 RID: 1657
		[DispId(203)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetHeight([MarshalAs(UnmanagedType.Struct)] [In] ref object RowHeight, [In] WdRowHeightRule HeightRule);

		// Token: 0x0600067A RID: 1658
		[DispId(204)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Merge([MarshalAs(UnmanagedType.Interface)] [In] Cell MergeTo);

		// Token: 0x0600067B RID: 1659
		[DispId(205)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Split([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumRows, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumColumns);

		// Token: 0x0600067C RID: 1660
		[DispId(206)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AutoSum();

		// Token: 0x1700035C RID: 860
		// (get) Token: 0x0600067D RID: 1661
		[DispId(106)]
		Tables Tables { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700035D RID: 861
		// (get) Token: 0x0600067E RID: 1662
		[DispId(107)]
		int NestingLevel { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700035E RID: 862
		// (get) Token: 0x0600067F RID: 1663
		// (set) Token: 0x06000680 RID: 1664
		[DispId(108)]
		bool WordWrap { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700035F RID: 863
		// (get) Token: 0x06000681 RID: 1665
		// (set) Token: 0x06000682 RID: 1666
		[DispId(109)]
		float PreferredWidth { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000360 RID: 864
		// (get) Token: 0x06000683 RID: 1667
		// (set) Token: 0x06000684 RID: 1668
		[DispId(110)]
		bool FitText { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000361 RID: 865
		// (get) Token: 0x06000685 RID: 1669
		// (set) Token: 0x06000686 RID: 1670
		[DispId(111)]
		float TopPadding { [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000362 RID: 866
		// (get) Token: 0x06000687 RID: 1671
		// (set) Token: 0x06000688 RID: 1672
		[DispId(112)]
		float BottomPadding { [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000363 RID: 867
		// (get) Token: 0x06000689 RID: 1673
		// (set) Token: 0x0600068A RID: 1674
		[DispId(113)]
		float LeftPadding { [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000364 RID: 868
		// (get) Token: 0x0600068B RID: 1675
		// (set) Token: 0x0600068C RID: 1676
		[DispId(114)]
		float RightPadding { [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000365 RID: 869
		// (get) Token: 0x0600068D RID: 1677
		// (set) Token: 0x0600068E RID: 1678
		[DispId(115)]
		string ID { [DispId(115)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(115)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000366 RID: 870
		// (get) Token: 0x0600068F RID: 1679
		// (set) Token: 0x06000690 RID: 1680
		[DispId(116)]
		WdPreferredWidthType PreferredWidthType { [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
