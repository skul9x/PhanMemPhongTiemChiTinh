using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000132 RID: 306
	[TypeLibType(4288)]
	[DefaultMember("Item")]
	[Guid("0002097C-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Indexes : IEnumerable
	{
		// Token: 0x17000637 RID: 1591
		// (get) Token: 0x06000BD4 RID: 3028
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000638 RID: 1592
		// (get) Token: 0x06000BD5 RID: 3029
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000639 RID: 1593
		// (get) Token: 0x06000BD6 RID: 3030
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000BD7 RID: 3031
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x1700063A RID: 1594
		// (get) Token: 0x06000BD8 RID: 3032
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700063B RID: 1595
		// (get) Token: 0x06000BD9 RID: 3033
		// (set) Token: 0x06000BDA RID: 3034
		[DispId(2)]
		WdIndexFormat Format { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000BDB RID: 3035
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Index Item([In] int Index);

		// Token: 0x06000BDC RID: 3036
		[TypeLibFunc(64)]
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Index AddOld([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object HeadingSeparator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RightAlignPageNumbers, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumberOfColumns, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AccentedLetters);

		// Token: 0x06000BDD RID: 3037
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Field MarkEntry([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Entry, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object EntryAutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CrossReference, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CrossReferenceAutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object BookmarkName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Bold, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Italic, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Reading);

		// Token: 0x06000BDE RID: 3038
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MarkAllEntries([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Entry, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object EntryAutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CrossReference, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CrossReferenceAutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object BookmarkName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Bold, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Italic);

		// Token: 0x06000BDF RID: 3039
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AutoMarkEntries([MarshalAs(UnmanagedType.BStr)] [In] string ConcordanceFileName);

		// Token: 0x06000BE0 RID: 3040
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Index Add([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object HeadingSeparator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RightAlignPageNumbers, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumberOfColumns, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AccentedLetters, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortBy, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IndexLanguage);
	}
}
