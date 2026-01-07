using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000ED RID: 237
	[Guid("0002094A-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Cells : IEnumerable
	{
		// Token: 0x06000863 RID: 2147
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x1700045C RID: 1116
		// (get) Token: 0x06000864 RID: 2148
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700045D RID: 1117
		// (get) Token: 0x06000865 RID: 2149
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700045E RID: 1118
		// (get) Token: 0x06000866 RID: 2150
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700045F RID: 1119
		// (get) Token: 0x06000867 RID: 2151
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000460 RID: 1120
		// (get) Token: 0x06000868 RID: 2152
		// (set) Token: 0x06000869 RID: 2153
		[DispId(6)]
		float Width { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000461 RID: 1121
		// (get) Token: 0x0600086A RID: 2154
		// (set) Token: 0x0600086B RID: 2155
		[DispId(7)]
		float Height { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000462 RID: 1122
		// (get) Token: 0x0600086C RID: 2156
		// (set) Token: 0x0600086D RID: 2157
		[DispId(8)]
		WdRowHeightRule HeightRule { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000463 RID: 1123
		// (get) Token: 0x0600086E RID: 2158
		// (set) Token: 0x0600086F RID: 2159
		[DispId(1104)]
		WdCellVerticalAlignment VerticalAlignment { [DispId(1104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000464 RID: 1124
		// (get) Token: 0x06000870 RID: 2160
		// (set) Token: 0x06000871 RID: 2161
		[DispId(1100)]
		Borders Borders { [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000465 RID: 1125
		// (get) Token: 0x06000872 RID: 2162
		[DispId(101)]
		Shading Shading { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000466 RID: 1126
		[DispId(0)]
		Cell this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000874 RID: 2164
		[DispId(4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Cell Add([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object BeforeCell);

		// Token: 0x06000875 RID: 2165
		[DispId(200)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ShiftCells);

		// Token: 0x06000876 RID: 2166
		[DispId(202)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetWidth([In] float ColumnWidth, [In] WdRulerStyle RulerStyle);

		// Token: 0x06000877 RID: 2167
		[DispId(203)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetHeight([MarshalAs(UnmanagedType.Struct)] [In] ref object RowHeight, [In] WdRowHeightRule HeightRule);

		// Token: 0x06000878 RID: 2168
		[DispId(204)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Merge();

		// Token: 0x06000879 RID: 2169
		[DispId(205)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Split([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumRows, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumColumns, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MergeBeforeSplit);

		// Token: 0x0600087A RID: 2170
		[DispId(206)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DistributeHeight();

		// Token: 0x0600087B RID: 2171
		[DispId(207)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DistributeWidth();

		// Token: 0x0600087C RID: 2172
		[DispId(208)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AutoFit();

		// Token: 0x17000467 RID: 1127
		// (get) Token: 0x0600087D RID: 2173
		[DispId(102)]
		int NestingLevel { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000468 RID: 1128
		// (get) Token: 0x0600087E RID: 2174
		// (set) Token: 0x0600087F RID: 2175
		[DispId(103)]
		float PreferredWidth { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000469 RID: 1129
		// (get) Token: 0x06000880 RID: 2176
		// (set) Token: 0x06000881 RID: 2177
		[DispId(104)]
		WdPreferredWidthType PreferredWidthType { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
