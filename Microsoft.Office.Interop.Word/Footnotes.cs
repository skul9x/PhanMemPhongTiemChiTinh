using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000F5 RID: 245
	[TypeLibType(4288)]
	[Guid("00020942-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Footnotes : IEnumerable
	{
		// Token: 0x060008D3 RID: 2259
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170004A0 RID: 1184
		// (get) Token: 0x060008D4 RID: 2260
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004A1 RID: 1185
		// (get) Token: 0x060008D5 RID: 2261
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004A2 RID: 1186
		// (get) Token: 0x060008D6 RID: 2262
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004A3 RID: 1187
		// (get) Token: 0x060008D7 RID: 2263
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170004A4 RID: 1188
		// (get) Token: 0x060008D8 RID: 2264
		// (set) Token: 0x060008D9 RID: 2265
		[DispId(100)]
		WdFootnoteLocation Location { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004A5 RID: 1189
		// (get) Token: 0x060008DA RID: 2266
		// (set) Token: 0x060008DB RID: 2267
		[DispId(101)]
		WdNoteNumberStyle NumberStyle { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004A6 RID: 1190
		// (get) Token: 0x060008DC RID: 2268
		// (set) Token: 0x060008DD RID: 2269
		[DispId(102)]
		int StartingNumber { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004A7 RID: 1191
		// (get) Token: 0x060008DE RID: 2270
		// (set) Token: 0x060008DF RID: 2271
		[DispId(103)]
		WdNumberingRule NumberingRule { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004A8 RID: 1192
		// (get) Token: 0x060008E0 RID: 2272
		[DispId(104)]
		Range Separator { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004A9 RID: 1193
		// (get) Token: 0x060008E1 RID: 2273
		[DispId(105)]
		Range ContinuationSeparator { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004AA RID: 1194
		// (get) Token: 0x060008E2 RID: 2274
		[DispId(106)]
		Range ContinuationNotice { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004AB RID: 1195
		[DispId(0)]
		Footnote this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x060008E4 RID: 2276
		[DispId(4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Footnote Add([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Reference, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Text);

		// Token: 0x060008E5 RID: 2277
		[DispId(5)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Convert();

		// Token: 0x060008E6 RID: 2278
		[DispId(6)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SwapWithEndnotes();

		// Token: 0x060008E7 RID: 2279
		[DispId(7)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ResetSeparator();

		// Token: 0x060008E8 RID: 2280
		[DispId(8)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ResetContinuationSeparator();

		// Token: 0x060008E9 RID: 2281
		[DispId(9)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ResetContinuationNotice();
	}
}
