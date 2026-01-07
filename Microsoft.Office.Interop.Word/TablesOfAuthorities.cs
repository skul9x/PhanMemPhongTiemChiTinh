using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000123 RID: 291
	[TypeLibType(4288)]
	[Guid("00020912-0000-0000-C000-000000000046")]
	[ComImport]
	public interface TablesOfAuthorities : IEnumerable
	{
		// Token: 0x17000686 RID: 1670
		// (get) Token: 0x06000C1B RID: 3099
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000687 RID: 1671
		// (get) Token: 0x06000C1C RID: 3100
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000688 RID: 1672
		// (get) Token: 0x06000C1D RID: 3101
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000C1E RID: 3102
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000689 RID: 1673
		// (get) Token: 0x06000C1F RID: 3103
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700068A RID: 1674
		// (get) Token: 0x06000C20 RID: 3104
		// (set) Token: 0x06000C21 RID: 3105
		[DispId(2)]
		WdToaFormat Format { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700068B RID: 1675
		[DispId(0)]
		TableOfAuthorities this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000C23 RID: 3107
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		TableOfAuthorities Add([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Category, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Bookmark, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Passim, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object KeepEntryFormatting, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Separator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IncludeSequenceName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object EntrySeparator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PageRangeSeparator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IncludeCategoryHeader, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PageNumberSeparator);

		// Token: 0x06000C24 RID: 3108
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void NextCitation([MarshalAs(UnmanagedType.BStr)] [In] string ShortCitation);

		// Token: 0x06000C25 RID: 3109
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Field MarkCitation([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.BStr)] [In] string ShortCitation, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LongCitation, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LongCitationAutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Category);

		// Token: 0x06000C26 RID: 3110
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MarkAllCitations([MarshalAs(UnmanagedType.BStr)] [In] string ShortCitation, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LongCitation, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LongCitationAutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Category);
	}
}
