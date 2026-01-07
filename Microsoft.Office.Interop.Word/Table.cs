using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000E6 RID: 230
	[TypeLibType(4288)]
	[DefaultMember("Range")]
	[Guid("00020951-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Table
	{
		// Token: 0x170003CE RID: 974
		// (get) Token: 0x06000759 RID: 1881
		[DispId(0)]
		[IndexerName("Range")]
		Range Range { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003CF RID: 975
		// (get) Token: 0x0600075A RID: 1882
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003D0 RID: 976
		// (get) Token: 0x0600075B RID: 1883
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003D1 RID: 977
		// (get) Token: 0x0600075C RID: 1884
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170003D2 RID: 978
		// (get) Token: 0x0600075D RID: 1885
		[DispId(100)]
		Columns Columns { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003D3 RID: 979
		// (get) Token: 0x0600075E RID: 1886
		[DispId(101)]
		Rows Rows { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003D4 RID: 980
		// (get) Token: 0x0600075F RID: 1887
		// (set) Token: 0x06000760 RID: 1888
		[DispId(1100)]
		Borders Borders { [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170003D5 RID: 981
		// (get) Token: 0x06000761 RID: 1889
		[DispId(104)]
		Shading Shading { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003D6 RID: 982
		// (get) Token: 0x06000762 RID: 1890
		[DispId(105)]
		bool Uniform { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003D7 RID: 983
		// (get) Token: 0x06000763 RID: 1891
		[DispId(106)]
		int AutoFormatType { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000764 RID: 1892
		[DispId(200)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select();

		// Token: 0x06000765 RID: 1893
		[DispId(9)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06000766 RID: 1894
		[DispId(10)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SortOld([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ExcludeHeader, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FieldNumber, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortFieldType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortOrder, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FieldNumber2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortFieldType2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortOrder2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FieldNumber3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortFieldType3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortOrder3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CaseSensitive, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LanguageID);

		// Token: 0x06000767 RID: 1895
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SortAscending();

		// Token: 0x06000768 RID: 1896
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SortDescending();

		// Token: 0x06000769 RID: 1897
		[DispId(14)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AutoFormat([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyBorders, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyShading, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyFont, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyColor, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyHeadingRows, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyLastRow, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyFirstColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyLastColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AutoFit);

		// Token: 0x0600076A RID: 1898
		[DispId(15)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UpdateAutoFormat();

		// Token: 0x0600076B RID: 1899
		[TypeLibFunc(64)]
		[DispId(16)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range ConvertToTextOld([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Separator);

		// Token: 0x0600076C RID: 1900
		[DispId(17)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Cell Cell([In] int Row, [In] int Column);

		// Token: 0x0600076D RID: 1901
		[DispId(18)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Table Split([MarshalAs(UnmanagedType.Struct)] [In] ref object BeforeRow);

		// Token: 0x0600076E RID: 1902
		[DispId(19)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range ConvertToText([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Separator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NestedTables);

		// Token: 0x0600076F RID: 1903
		[DispId(20)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AutoFitBehavior([In] WdAutoFitBehavior Behavior);

		// Token: 0x06000770 RID: 1904
		[DispId(23)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Sort([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ExcludeHeader, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FieldNumber, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortFieldType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortOrder, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FieldNumber2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortFieldType2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortOrder2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FieldNumber3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortFieldType3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortOrder3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CaseSensitive, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object BidiSort, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreThe, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreKashida, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreDiacritics, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreHe, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LanguageID);

		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x06000771 RID: 1905
		[DispId(107)]
		Tables Tables { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003D9 RID: 985
		// (get) Token: 0x06000772 RID: 1906
		[DispId(108)]
		int NestingLevel { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003DA RID: 986
		// (get) Token: 0x06000773 RID: 1907
		// (set) Token: 0x06000774 RID: 1908
		[DispId(109)]
		bool AllowPageBreaks { [TypeLibFunc(64)] [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(109)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003DB RID: 987
		// (get) Token: 0x06000775 RID: 1909
		// (set) Token: 0x06000776 RID: 1910
		[DispId(110)]
		bool AllowAutoFit { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003DC RID: 988
		// (get) Token: 0x06000777 RID: 1911
		// (set) Token: 0x06000778 RID: 1912
		[DispId(111)]
		float PreferredWidth { [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003DD RID: 989
		// (get) Token: 0x06000779 RID: 1913
		// (set) Token: 0x0600077A RID: 1914
		[DispId(112)]
		WdPreferredWidthType PreferredWidthType { [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003DE RID: 990
		// (get) Token: 0x0600077B RID: 1915
		// (set) Token: 0x0600077C RID: 1916
		[DispId(113)]
		float TopPadding { [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003DF RID: 991
		// (get) Token: 0x0600077D RID: 1917
		// (set) Token: 0x0600077E RID: 1918
		[DispId(114)]
		float BottomPadding { [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003E0 RID: 992
		// (get) Token: 0x0600077F RID: 1919
		// (set) Token: 0x06000780 RID: 1920
		[DispId(115)]
		float LeftPadding { [DispId(115)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(115)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003E1 RID: 993
		// (get) Token: 0x06000781 RID: 1921
		// (set) Token: 0x06000782 RID: 1922
		[DispId(116)]
		float RightPadding { [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003E2 RID: 994
		// (get) Token: 0x06000783 RID: 1923
		// (set) Token: 0x06000784 RID: 1924
		[DispId(117)]
		float Spacing { [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x06000785 RID: 1925
		// (set) Token: 0x06000786 RID: 1926
		[DispId(118)]
		WdTableDirection TableDirection { [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x06000787 RID: 1927
		// (set) Token: 0x06000788 RID: 1928
		[DispId(119)]
		string ID { [DispId(119)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(119)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x06000789 RID: 1929
		// (set) Token: 0x0600078A RID: 1930
		[DispId(201)]
		object Style { [DispId(201)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(201)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x0600078B RID: 1931
		// (set) Token: 0x0600078C RID: 1932
		[DispId(202)]
		bool ApplyStyleHeadingRows { [DispId(202)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(202)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x0600078D RID: 1933
		// (set) Token: 0x0600078E RID: 1934
		[DispId(203)]
		bool ApplyStyleLastRow { [DispId(203)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(203)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x0600078F RID: 1935
		// (set) Token: 0x06000790 RID: 1936
		[DispId(204)]
		bool ApplyStyleFirstColumn { [DispId(204)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(204)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x06000791 RID: 1937
		// (set) Token: 0x06000792 RID: 1938
		[DispId(205)]
		bool ApplyStyleLastColumn { [DispId(205)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(205)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x06000793 RID: 1939
		// (set) Token: 0x06000794 RID: 1940
		[DispId(206)]
		bool ApplyStyleRowBands { [DispId(206)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(206)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x06000795 RID: 1941
		// (set) Token: 0x06000796 RID: 1942
		[DispId(207)]
		bool ApplyStyleColumnBands { [DispId(207)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(207)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000797 RID: 1943
		[DispId(208)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ApplyStyleDirectFormatting([MarshalAs(UnmanagedType.BStr)] [In] string StyleName);

		// Token: 0x170003EC RID: 1004
		// (get) Token: 0x06000798 RID: 1944
		// (set) Token: 0x06000799 RID: 1945
		[DispId(209)]
		string Title { [DispId(209)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(209)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x0600079A RID: 1946
		// (set) Token: 0x0600079B RID: 1947
		[DispId(210)]
		string Descr { [DispId(210)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(210)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
