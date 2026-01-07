using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000132 RID: 306
	[TypeLibType(4288)]
	[Guid("0002097C-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Indexes : IEnumerable
	{
		// Token: 0x17000750 RID: 1872
		// (get) Token: 0x06000DC8 RID: 3528
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000751 RID: 1873
		// (get) Token: 0x06000DC9 RID: 3529
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000752 RID: 1874
		// (get) Token: 0x06000DCA RID: 3530
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000DCB RID: 3531
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000753 RID: 1875
		// (get) Token: 0x06000DCC RID: 3532
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000754 RID: 1876
		// (get) Token: 0x06000DCD RID: 3533
		// (set) Token: 0x06000DCE RID: 3534
		[DispId(2)]
		WdIndexFormat Format { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000755 RID: 1877
		[DispId(0)]
		Index this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000DD0 RID: 3536
		[TypeLibFunc(64)]
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Index AddOld([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object HeadingSeparator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RightAlignPageNumbers, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumberOfColumns, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AccentedLetters);

		// Token: 0x06000DD1 RID: 3537
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Field MarkEntry([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Entry, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object EntryAutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CrossReference, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CrossReferenceAutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object BookmarkName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Bold, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Italic, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Reading);

		// Token: 0x06000DD2 RID: 3538
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MarkAllEntries([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Entry, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object EntryAutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CrossReference, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CrossReferenceAutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object BookmarkName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Bold, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Italic);

		// Token: 0x06000DD3 RID: 3539
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AutoMarkEntries([MarshalAs(UnmanagedType.BStr)] [In] string ConcordanceFileName);

		// Token: 0x06000DD4 RID: 3540
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Index Add([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object HeadingSeparator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RightAlignPageNumbers, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumberOfColumns, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AccentedLetters, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortBy, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IndexLanguage);
	}
}
