using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200013C RID: 316
	[TypeLibType(4288)]
	[Guid("00020986-0000-0000-C000-000000000046")]
	[ComImport]
	public interface PageNumbers : IEnumerable
	{
		// Token: 0x170007A0 RID: 1952
		// (get) Token: 0x06000E45 RID: 3653
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007A1 RID: 1953
		// (get) Token: 0x06000E46 RID: 3654
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007A2 RID: 1954
		// (get) Token: 0x06000E47 RID: 3655
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000E48 RID: 3656
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170007A3 RID: 1955
		// (get) Token: 0x06000E49 RID: 3657
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007A4 RID: 1956
		// (get) Token: 0x06000E4A RID: 3658
		// (set) Token: 0x06000E4B RID: 3659
		[DispId(2)]
		WdPageNumberStyle NumberStyle { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007A5 RID: 1957
		// (get) Token: 0x06000E4C RID: 3660
		// (set) Token: 0x06000E4D RID: 3661
		[DispId(3)]
		bool IncludeChapterNumber { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007A6 RID: 1958
		// (get) Token: 0x06000E4E RID: 3662
		// (set) Token: 0x06000E4F RID: 3663
		[DispId(4)]
		int HeadingLevelForChapter { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007A7 RID: 1959
		// (get) Token: 0x06000E50 RID: 3664
		// (set) Token: 0x06000E51 RID: 3665
		[DispId(5)]
		WdSeparatorType ChapterPageSeparator { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007A8 RID: 1960
		// (get) Token: 0x06000E52 RID: 3666
		// (set) Token: 0x06000E53 RID: 3667
		[DispId(6)]
		bool RestartNumberingAtSection { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007A9 RID: 1961
		// (get) Token: 0x06000E54 RID: 3668
		// (set) Token: 0x06000E55 RID: 3669
		[DispId(7)]
		int StartingNumber { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007AA RID: 1962
		// (get) Token: 0x06000E56 RID: 3670
		// (set) Token: 0x06000E57 RID: 3671
		[DispId(8)]
		bool ShowFirstPageNumber { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007AB RID: 1963
		[DispId(0)]
		PageNumber this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000E59 RID: 3673
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		PageNumber Add([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PageNumberAlignment, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FirstPage);

		// Token: 0x170007AC RID: 1964
		// (get) Token: 0x06000E5A RID: 3674
		// (set) Token: 0x06000E5B RID: 3675
		[DispId(10)]
		bool DoubleQuote { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
