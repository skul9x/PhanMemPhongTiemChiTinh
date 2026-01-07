using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000113 RID: 275
	[Guid("00020922-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface TablesOfFigures : IEnumerable
	{
		// Token: 0x170005D9 RID: 1497
		// (get) Token: 0x06000ADC RID: 2780
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005DA RID: 1498
		// (get) Token: 0x06000ADD RID: 2781
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005DB RID: 1499
		// (get) Token: 0x06000ADE RID: 2782
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000ADF RID: 2783
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170005DC RID: 1500
		// (get) Token: 0x06000AE0 RID: 2784
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005DD RID: 1501
		// (get) Token: 0x06000AE1 RID: 2785
		// (set) Token: 0x06000AE2 RID: 2786
		[DispId(2)]
		WdTofFormat Format { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005DE RID: 1502
		[DispId(0)]
		TableOfFigures this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000AE4 RID: 2788
		[DispId(100)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		TableOfFigures AddOld([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Caption, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IncludeLabel, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object UseHeadingStyles, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object UpperHeadingLevel, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LowerHeadingLevel, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object UseFields, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object TableID, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RightAlignPageNumbers, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IncludePageNumbers, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddedStyles);

		// Token: 0x06000AE5 RID: 2789
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Field MarkEntry([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Entry, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object EntryAutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object TableID, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Level);

		// Token: 0x06000AE6 RID: 2790
		[DispId(444)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		TableOfFigures Add([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Caption, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IncludeLabel, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object UseHeadingStyles, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object UpperHeadingLevel, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LowerHeadingLevel, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object UseFields, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object TableID, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RightAlignPageNumbers, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IncludePageNumbers, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddedStyles, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object UseHyperlinks, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object HidePageNumbersInWeb);
	}
}
