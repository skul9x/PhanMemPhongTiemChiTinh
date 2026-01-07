using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200010C RID: 268
	[TypeLibType(4112)]
	[DefaultMember("_Default")]
	[Guid("00020852-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IStyle
	{
		// Token: 0x170002FE RID: 766
		// (get) Token: 0x06000745 RID: 1861
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x06000746 RID: 1862
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x06000747 RID: 1863
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x06000748 RID: 1864
		// (set) Token: 0x06000749 RID: 1865
		[DispId(1063)]
		bool AddIndent { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x0600074A RID: 1866
		[DispId(553)]
		bool BuiltIn { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x0600074B RID: 1867
		[DispId(435)]
		Borders Borders { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600074C RID: 1868
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x0600074D RID: 1869
		[DispId(146)]
		Font Font { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x0600074E RID: 1870
		// (set) Token: 0x0600074F RID: 1871
		[DispId(262)]
		bool FormulaHidden { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x06000750 RID: 1872
		// (set) Token: 0x06000751 RID: 1873
		[DispId(136)]
		XlHAlign HorizontalAlignment { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x06000752 RID: 1874
		// (set) Token: 0x06000753 RID: 1875
		[DispId(413)]
		bool IncludeAlignment { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x06000754 RID: 1876
		// (set) Token: 0x06000755 RID: 1877
		[DispId(414)]
		bool IncludeBorder { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x06000756 RID: 1878
		// (set) Token: 0x06000757 RID: 1879
		[DispId(415)]
		bool IncludeFont { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x06000758 RID: 1880
		// (set) Token: 0x06000759 RID: 1881
		[DispId(416)]
		bool IncludeNumber { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x0600075A RID: 1882
		// (set) Token: 0x0600075B RID: 1883
		[DispId(417)]
		bool IncludePatterns { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x0600075C RID: 1884
		// (set) Token: 0x0600075D RID: 1885
		[DispId(418)]
		bool IncludeProtection { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x0600075E RID: 1886
		// (set) Token: 0x0600075F RID: 1887
		[DispId(201)]
		int IndentLevel { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x06000760 RID: 1888
		[DispId(129)]
		Interior Interior { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x06000761 RID: 1889
		// (set) Token: 0x06000762 RID: 1890
		[DispId(269)]
		bool Locked { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x06000763 RID: 1891
		// (set) Token: 0x06000764 RID: 1892
		[DispId(208)]
		object MergeCells { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x06000765 RID: 1893
		[DispId(110)]
		string Name { [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x06000766 RID: 1894
		[DispId(937)]
		string NameLocal { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x06000767 RID: 1895
		// (set) Token: 0x06000768 RID: 1896
		[DispId(193)]
		string NumberFormat { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x06000769 RID: 1897
		// (set) Token: 0x0600076A RID: 1898
		[DispId(1097)]
		string NumberFormatLocal { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x0600076B RID: 1899
		// (set) Token: 0x0600076C RID: 1900
		[DispId(134)]
		XlOrientation Orientation { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x0600076D RID: 1901
		// (set) Token: 0x0600076E RID: 1902
		[DispId(209)]
		bool ShrinkToFit { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x0600076F RID: 1903
		[DispId(6)]
		string Value { [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x06000770 RID: 1904
		// (set) Token: 0x06000771 RID: 1905
		[DispId(137)]
		XlVAlign VerticalAlignment { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x06000772 RID: 1906
		// (set) Token: 0x06000773 RID: 1907
		[DispId(276)]
		bool WrapText { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x06000774 RID: 1908
		[DispId(0)]
		[IndexerName("_Default")]
		string _Default { [LCIDConversion(0)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x06000775 RID: 1909
		// (set) Token: 0x06000776 RID: 1910
		[DispId(975)]
		int ReadingOrder { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
