using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000123 RID: 291
	[TypeLibType(4288)]
	[DefaultMember("Item")]
	[Guid("00020912-0000-0000-C000-000000000046")]
	[ComImport]
	public interface TablesOfAuthorities : IEnumerable
	{
		// Token: 0x17000586 RID: 1414
		// (get) Token: 0x06000A53 RID: 2643
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000587 RID: 1415
		// (get) Token: 0x06000A54 RID: 2644
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000588 RID: 1416
		// (get) Token: 0x06000A55 RID: 2645
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000A56 RID: 2646
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000589 RID: 1417
		// (get) Token: 0x06000A57 RID: 2647
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700058A RID: 1418
		// (get) Token: 0x06000A58 RID: 2648
		// (set) Token: 0x06000A59 RID: 2649
		[DispId(2)]
		WdToaFormat Format { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000A5A RID: 2650
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		TableOfAuthorities Item([In] int Index);

		// Token: 0x06000A5B RID: 2651
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		TableOfAuthorities Add([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Category, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Bookmark, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Passim, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object KeepEntryFormatting, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Separator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IncludeSequenceName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object EntrySeparator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PageRangeSeparator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IncludeCategoryHeader, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PageNumberSeparator);

		// Token: 0x06000A5C RID: 2652
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void NextCitation([MarshalAs(UnmanagedType.BStr)] [In] string ShortCitation);

		// Token: 0x06000A5D RID: 2653
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Field MarkCitation([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.BStr)] [In] string ShortCitation, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LongCitation, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LongCitationAutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Category);

		// Token: 0x06000A5E RID: 2654
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MarkAllCitations([MarshalAs(UnmanagedType.BStr)] [In] string ShortCitation, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LongCitation, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LongCitationAutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Category);
	}
}
