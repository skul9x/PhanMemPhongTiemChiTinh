using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000E9 RID: 233
	[DefaultMember("Range")]
	[Guid("0002094E-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Cell
	{
		// Token: 0x17000412 RID: 1042
		// (get) Token: 0x060007D9 RID: 2009
		[DispId(0)]
		[IndexerName("Range")]
		Range Range { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000413 RID: 1043
		// (get) Token: 0x060007DA RID: 2010
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000414 RID: 1044
		// (get) Token: 0x060007DB RID: 2011
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000415 RID: 1045
		// (get) Token: 0x060007DC RID: 2012
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000416 RID: 1046
		// (get) Token: 0x060007DD RID: 2013
		[DispId(4)]
		int RowIndex { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000417 RID: 1047
		// (get) Token: 0x060007DE RID: 2014
		[DispId(5)]
		int ColumnIndex { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000418 RID: 1048
		// (get) Token: 0x060007DF RID: 2015
		// (set) Token: 0x060007E0 RID: 2016
		[DispId(6)]
		float Width { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000419 RID: 1049
		// (get) Token: 0x060007E1 RID: 2017
		// (set) Token: 0x060007E2 RID: 2018
		[DispId(7)]
		float Height { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700041A RID: 1050
		// (get) Token: 0x060007E3 RID: 2019
		// (set) Token: 0x060007E4 RID: 2020
		[DispId(8)]
		WdRowHeightRule HeightRule { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700041B RID: 1051
		// (get) Token: 0x060007E5 RID: 2021
		// (set) Token: 0x060007E6 RID: 2022
		[DispId(1104)]
		WdCellVerticalAlignment VerticalAlignment { [DispId(1104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700041C RID: 1052
		// (get) Token: 0x060007E7 RID: 2023
		[DispId(101)]
		Column Column { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700041D RID: 1053
		// (get) Token: 0x060007E8 RID: 2024
		[DispId(102)]
		Row Row { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700041E RID: 1054
		// (get) Token: 0x060007E9 RID: 2025
		[DispId(103)]
		Cell Next { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700041F RID: 1055
		// (get) Token: 0x060007EA RID: 2026
		[DispId(104)]
		Cell Previous { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000420 RID: 1056
		// (get) Token: 0x060007EB RID: 2027
		[DispId(105)]
		Shading Shading { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000421 RID: 1057
		// (get) Token: 0x060007EC RID: 2028
		// (set) Token: 0x060007ED RID: 2029
		[DispId(1100)]
		Borders Borders { [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x060007EE RID: 2030
		[DispId(65535)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select();

		// Token: 0x060007EF RID: 2031
		[DispId(200)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ShiftCells);

		// Token: 0x060007F0 RID: 2032
		[DispId(201)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Formula([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Formula, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumFormat);

		// Token: 0x060007F1 RID: 2033
		[DispId(202)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetWidth([In] float ColumnWidth, [In] WdRulerStyle RulerStyle);

		// Token: 0x060007F2 RID: 2034
		[DispId(203)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetHeight([MarshalAs(UnmanagedType.Struct)] [In] ref object RowHeight, [In] WdRowHeightRule HeightRule);

		// Token: 0x060007F3 RID: 2035
		[DispId(204)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Merge([MarshalAs(UnmanagedType.Interface)] [In] Cell MergeTo);

		// Token: 0x060007F4 RID: 2036
		[DispId(205)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Split([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumRows, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumColumns);

		// Token: 0x060007F5 RID: 2037
		[DispId(206)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AutoSum();

		// Token: 0x17000422 RID: 1058
		// (get) Token: 0x060007F6 RID: 2038
		[DispId(106)]
		Tables Tables { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000423 RID: 1059
		// (get) Token: 0x060007F7 RID: 2039
		[DispId(107)]
		int NestingLevel { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000424 RID: 1060
		// (get) Token: 0x060007F8 RID: 2040
		// (set) Token: 0x060007F9 RID: 2041
		[DispId(108)]
		bool WordWrap { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000425 RID: 1061
		// (get) Token: 0x060007FA RID: 2042
		// (set) Token: 0x060007FB RID: 2043
		[DispId(109)]
		float PreferredWidth { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000426 RID: 1062
		// (get) Token: 0x060007FC RID: 2044
		// (set) Token: 0x060007FD RID: 2045
		[DispId(110)]
		bool FitText { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000427 RID: 1063
		// (get) Token: 0x060007FE RID: 2046
		// (set) Token: 0x060007FF RID: 2047
		[DispId(111)]
		float TopPadding { [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000428 RID: 1064
		// (get) Token: 0x06000800 RID: 2048
		// (set) Token: 0x06000801 RID: 2049
		[DispId(112)]
		float BottomPadding { [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000429 RID: 1065
		// (get) Token: 0x06000802 RID: 2050
		// (set) Token: 0x06000803 RID: 2051
		[DispId(113)]
		float LeftPadding { [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700042A RID: 1066
		// (get) Token: 0x06000804 RID: 2052
		// (set) Token: 0x06000805 RID: 2053
		[DispId(114)]
		float RightPadding { [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700042B RID: 1067
		// (get) Token: 0x06000806 RID: 2054
		// (set) Token: 0x06000807 RID: 2055
		[DispId(115)]
		string ID { [DispId(115)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(115)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700042C RID: 1068
		// (get) Token: 0x06000808 RID: 2056
		// (set) Token: 0x06000809 RID: 2057
		[DispId(116)]
		WdPreferredWidthType PreferredWidthType { [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
