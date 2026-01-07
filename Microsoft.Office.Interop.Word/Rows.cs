using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000EB RID: 235
	[TypeLibType(4288)]
	[Guid("0002094C-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Rows : IEnumerable
	{
		// Token: 0x06000813 RID: 2067
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000433 RID: 1075
		// (get) Token: 0x06000814 RID: 2068
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000434 RID: 1076
		// (get) Token: 0x06000815 RID: 2069
		// (set) Token: 0x06000816 RID: 2070
		[DispId(3)]
		int AllowBreakAcrossPages { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000435 RID: 1077
		// (get) Token: 0x06000817 RID: 2071
		// (set) Token: 0x06000818 RID: 2072
		[DispId(4)]
		WdRowAlignment Alignment { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000436 RID: 1078
		// (get) Token: 0x06000819 RID: 2073
		// (set) Token: 0x0600081A RID: 2074
		[DispId(5)]
		int HeadingFormat { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000437 RID: 1079
		// (get) Token: 0x0600081B RID: 2075
		// (set) Token: 0x0600081C RID: 2076
		[DispId(6)]
		float SpaceBetweenColumns { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000438 RID: 1080
		// (get) Token: 0x0600081D RID: 2077
		// (set) Token: 0x0600081E RID: 2078
		[DispId(7)]
		float Height { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000439 RID: 1081
		// (get) Token: 0x0600081F RID: 2079
		// (set) Token: 0x06000820 RID: 2080
		[DispId(8)]
		WdRowHeightRule HeightRule { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700043A RID: 1082
		// (get) Token: 0x06000821 RID: 2081
		// (set) Token: 0x06000822 RID: 2082
		[DispId(9)]
		float LeftIndent { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700043B RID: 1083
		// (get) Token: 0x06000823 RID: 2083
		[DispId(10)]
		Row First { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700043C RID: 1084
		// (get) Token: 0x06000824 RID: 2084
		[DispId(11)]
		Row Last { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700043D RID: 1085
		// (get) Token: 0x06000825 RID: 2085
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700043E RID: 1086
		// (get) Token: 0x06000826 RID: 2086
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700043F RID: 1087
		// (get) Token: 0x06000827 RID: 2087
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000440 RID: 1088
		// (get) Token: 0x06000828 RID: 2088
		// (set) Token: 0x06000829 RID: 2089
		[DispId(1100)]
		Borders Borders { [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000441 RID: 1089
		// (get) Token: 0x0600082A RID: 2090
		[DispId(102)]
		Shading Shading { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000442 RID: 1090
		[DispId(0)]
		Row this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x0600082C RID: 2092
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Row Add([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object BeforeRow);

		// Token: 0x0600082D RID: 2093
		[DispId(199)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select();

		// Token: 0x0600082E RID: 2094
		[DispId(200)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x0600082F RID: 2095
		[DispId(202)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetLeftIndent([In] float LeftIndent, [In] WdRulerStyle RulerStyle);

		// Token: 0x06000830 RID: 2096
		[DispId(203)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetHeight([In] float RowHeight, [In] WdRowHeightRule HeightRule);

		// Token: 0x06000831 RID: 2097
		[DispId(16)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range ConvertToTextOld([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Separator);

		// Token: 0x06000832 RID: 2098
		[DispId(206)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DistributeHeight();

		// Token: 0x06000833 RID: 2099
		[DispId(210)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range ConvertToText([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Separator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NestedTables);

		// Token: 0x17000443 RID: 1091
		// (get) Token: 0x06000834 RID: 2100
		// (set) Token: 0x06000835 RID: 2101
		[DispId(12)]
		int WrapAroundText { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000444 RID: 1092
		// (get) Token: 0x06000836 RID: 2102
		// (set) Token: 0x06000837 RID: 2103
		[DispId(13)]
		float DistanceTop { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000445 RID: 1093
		// (get) Token: 0x06000838 RID: 2104
		// (set) Token: 0x06000839 RID: 2105
		[DispId(14)]
		float DistanceBottom { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000446 RID: 1094
		// (get) Token: 0x0600083A RID: 2106
		// (set) Token: 0x0600083B RID: 2107
		[DispId(20)]
		float DistanceLeft { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000447 RID: 1095
		// (get) Token: 0x0600083C RID: 2108
		// (set) Token: 0x0600083D RID: 2109
		[DispId(21)]
		float DistanceRight { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000448 RID: 1096
		// (get) Token: 0x0600083E RID: 2110
		// (set) Token: 0x0600083F RID: 2111
		[DispId(15)]
		float HorizontalPosition { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000449 RID: 1097
		// (get) Token: 0x06000840 RID: 2112
		// (set) Token: 0x06000841 RID: 2113
		[DispId(17)]
		float VerticalPosition { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700044A RID: 1098
		// (get) Token: 0x06000842 RID: 2114
		// (set) Token: 0x06000843 RID: 2115
		[DispId(18)]
		WdRelativeHorizontalPosition RelativeHorizontalPosition { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700044B RID: 1099
		// (get) Token: 0x06000844 RID: 2116
		// (set) Token: 0x06000845 RID: 2117
		[DispId(19)]
		WdRelativeVerticalPosition RelativeVerticalPosition { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700044C RID: 1100
		// (get) Token: 0x06000846 RID: 2118
		// (set) Token: 0x06000847 RID: 2119
		[DispId(22)]
		int AllowOverlap { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700044D RID: 1101
		// (get) Token: 0x06000848 RID: 2120
		[DispId(103)]
		int NestingLevel { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700044E RID: 1102
		// (get) Token: 0x06000849 RID: 2121
		// (set) Token: 0x0600084A RID: 2122
		[DispId(104)]
		WdTableDirection TableDirection { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
