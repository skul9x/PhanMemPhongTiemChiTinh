using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000121 RID: 289
	[DefaultMember("Item")]
	[Guid("00020914-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface TablesOfContents : IEnumerable
	{
		// Token: 0x17000572 RID: 1394
		// (get) Token: 0x06000A2C RID: 2604
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000573 RID: 1395
		// (get) Token: 0x06000A2D RID: 2605
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000574 RID: 1396
		// (get) Token: 0x06000A2E RID: 2606
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000A2F RID: 2607
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000575 RID: 1397
		// (get) Token: 0x06000A30 RID: 2608
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000576 RID: 1398
		// (get) Token: 0x06000A31 RID: 2609
		// (set) Token: 0x06000A32 RID: 2610
		[DispId(2)]
		WdTocFormat Format { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000A33 RID: 2611
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		TableOfContents Item([In] int Index);

		// Token: 0x06000A34 RID: 2612
		[TypeLibFunc(64)]
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		TableOfContents AddOld([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object UseHeadingStyles, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object UpperHeadingLevel, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LowerHeadingLevel, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object UseFields, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object TableID, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RightAlignPageNumbers, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IncludePageNumbers, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddedStyles);

		// Token: 0x06000A35 RID: 2613
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Field MarkEntry([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Entry, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object EntryAutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object TableID, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Level);

		// Token: 0x06000A36 RID: 2614
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		TableOfContents Add([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object UseHeadingStyles, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object UpperHeadingLevel, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LowerHeadingLevel, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object UseFields, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object TableID, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RightAlignPageNumbers, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IncludePageNumbers, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddedStyles, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object UseHyperlinks, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object HidePageNumbersInWeb);
	}
}
