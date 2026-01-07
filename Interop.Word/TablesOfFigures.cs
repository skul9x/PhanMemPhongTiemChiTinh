using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000113 RID: 275
	[DefaultMember("Item")]
	[Guid("00020922-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface TablesOfFigures : IEnumerable
	{
		// Token: 0x170004F3 RID: 1267
		// (get) Token: 0x06000949 RID: 2377
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004F4 RID: 1268
		// (get) Token: 0x0600094A RID: 2378
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004F5 RID: 1269
		// (get) Token: 0x0600094B RID: 2379
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600094C RID: 2380
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170004F6 RID: 1270
		// (get) Token: 0x0600094D RID: 2381
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004F7 RID: 1271
		// (get) Token: 0x0600094E RID: 2382
		// (set) Token: 0x0600094F RID: 2383
		[DispId(2)]
		WdTofFormat Format { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000950 RID: 2384
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		TableOfFigures Item([In] int Index);

		// Token: 0x06000951 RID: 2385
		[DispId(100)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		TableOfFigures AddOld([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Caption, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IncludeLabel, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object UseHeadingStyles, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object UpperHeadingLevel, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LowerHeadingLevel, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object UseFields, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object TableID, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RightAlignPageNumbers, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IncludePageNumbers, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddedStyles);

		// Token: 0x06000952 RID: 2386
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Field MarkEntry([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Entry, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object EntryAutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object TableID, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Level);

		// Token: 0x06000953 RID: 2387
		[DispId(444)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		TableOfFigures Add([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Caption, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IncludeLabel, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object UseHeadingStyles, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object UpperHeadingLevel, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LowerHeadingLevel, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object UseFields, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object TableID, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RightAlignPageNumbers, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IncludePageNumbers, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddedStyles, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object UseHyperlinks, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object HidePageNumbersInWeb);
	}
}
