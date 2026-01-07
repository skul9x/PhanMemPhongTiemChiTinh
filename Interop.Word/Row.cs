using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x020000E7 RID: 231
	[Guid("00020950-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[DefaultMember("Range")]
	[ComImport]
	public interface Row
	{
		// Token: 0x17000328 RID: 808
		// (get) Token: 0x06000623 RID: 1571
		[DispId(0)]
		[IndexerName("Range")]
		Range Range { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000329 RID: 809
		// (get) Token: 0x06000624 RID: 1572
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700032A RID: 810
		// (get) Token: 0x06000625 RID: 1573
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700032B RID: 811
		// (get) Token: 0x06000626 RID: 1574
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700032C RID: 812
		// (get) Token: 0x06000627 RID: 1575
		// (set) Token: 0x06000628 RID: 1576
		[DispId(3)]
		int AllowBreakAcrossPages { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700032D RID: 813
		// (get) Token: 0x06000629 RID: 1577
		// (set) Token: 0x0600062A RID: 1578
		[DispId(4)]
		WdRowAlignment Alignment { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700032E RID: 814
		// (get) Token: 0x0600062B RID: 1579
		// (set) Token: 0x0600062C RID: 1580
		[DispId(5)]
		int HeadingFormat { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700032F RID: 815
		// (get) Token: 0x0600062D RID: 1581
		// (set) Token: 0x0600062E RID: 1582
		[DispId(6)]
		float SpaceBetweenColumns { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000330 RID: 816
		// (get) Token: 0x0600062F RID: 1583
		// (set) Token: 0x06000630 RID: 1584
		[DispId(7)]
		float Height { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000331 RID: 817
		// (get) Token: 0x06000631 RID: 1585
		// (set) Token: 0x06000632 RID: 1586
		[DispId(8)]
		WdRowHeightRule HeightRule { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000332 RID: 818
		// (get) Token: 0x06000633 RID: 1587
		// (set) Token: 0x06000634 RID: 1588
		[DispId(9)]
		float LeftIndent { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000333 RID: 819
		// (get) Token: 0x06000635 RID: 1589
		[DispId(10)]
		bool IsLast { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000334 RID: 820
		// (get) Token: 0x06000636 RID: 1590
		[DispId(11)]
		bool IsFirst { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000335 RID: 821
		// (get) Token: 0x06000637 RID: 1591
		[DispId(12)]
		int Index { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000336 RID: 822
		// (get) Token: 0x06000638 RID: 1592
		[DispId(100)]
		Cells Cells { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x06000639 RID: 1593
		// (set) Token: 0x0600063A RID: 1594
		[DispId(1100)]
		Borders Borders { [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000338 RID: 824
		// (get) Token: 0x0600063B RID: 1595
		[DispId(103)]
		Shading Shading { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000339 RID: 825
		// (get) Token: 0x0600063C RID: 1596
		[DispId(104)]
		Row Next { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x0600063D RID: 1597
		[DispId(105)]
		Row Previous { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600063E RID: 1598
		[DispId(65535)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select();

		// Token: 0x0600063F RID: 1599
		[DispId(200)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06000640 RID: 1600
		[DispId(202)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetLeftIndent([In] float LeftIndent, [In] WdRulerStyle RulerStyle);

		// Token: 0x06000641 RID: 1601
		[DispId(203)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetHeight([In] float RowHeight, [In] WdRowHeightRule HeightRule);

		// Token: 0x06000642 RID: 1602
		[DispId(16)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range ConvertToTextOld([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Separator);

		// Token: 0x06000643 RID: 1603
		[DispId(18)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range ConvertToText([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Separator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NestedTables);

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x06000644 RID: 1604
		[DispId(106)]
		int NestingLevel { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700033C RID: 828
		// (get) Token: 0x06000645 RID: 1605
		// (set) Token: 0x06000646 RID: 1606
		[DispId(107)]
		string ID { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
