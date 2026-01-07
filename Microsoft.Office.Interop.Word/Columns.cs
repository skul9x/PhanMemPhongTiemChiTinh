using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000EC RID: 236
	[Guid("0002094B-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Columns : IEnumerable
	{
		// Token: 0x0600084B RID: 2123
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x1700044F RID: 1103
		// (get) Token: 0x0600084C RID: 2124
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000450 RID: 1104
		// (get) Token: 0x0600084D RID: 2125
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000451 RID: 1105
		// (get) Token: 0x0600084E RID: 2126
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000452 RID: 1106
		// (get) Token: 0x0600084F RID: 2127
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000453 RID: 1107
		// (get) Token: 0x06000850 RID: 2128
		[DispId(100)]
		Column First { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000454 RID: 1108
		// (get) Token: 0x06000851 RID: 2129
		[DispId(101)]
		Column Last { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000455 RID: 1109
		// (get) Token: 0x06000852 RID: 2130
		// (set) Token: 0x06000853 RID: 2131
		[DispId(3)]
		float Width { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000456 RID: 1110
		// (get) Token: 0x06000854 RID: 2132
		// (set) Token: 0x06000855 RID: 2133
		[DispId(1100)]
		Borders Borders { [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000457 RID: 1111
		// (get) Token: 0x06000856 RID: 2134
		[DispId(103)]
		Shading Shading { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000458 RID: 1112
		[DispId(0)]
		Column this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000858 RID: 2136
		[DispId(5)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Column Add([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object BeforeColumn);

		// Token: 0x06000859 RID: 2137
		[DispId(199)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select();

		// Token: 0x0600085A RID: 2138
		[DispId(200)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x0600085B RID: 2139
		[DispId(201)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetWidth([In] float ColumnWidth, [In] WdRulerStyle RulerStyle);

		// Token: 0x0600085C RID: 2140
		[DispId(202)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AutoFit();

		// Token: 0x0600085D RID: 2141
		[DispId(203)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DistributeWidth();

		// Token: 0x17000459 RID: 1113
		// (get) Token: 0x0600085E RID: 2142
		[DispId(104)]
		int NestingLevel { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700045A RID: 1114
		// (get) Token: 0x0600085F RID: 2143
		// (set) Token: 0x06000860 RID: 2144
		[DispId(105)]
		float PreferredWidth { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700045B RID: 1115
		// (get) Token: 0x06000861 RID: 2145
		// (set) Token: 0x06000862 RID: 2146
		[DispId(106)]
		WdPreferredWidthType PreferredWidthType { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
