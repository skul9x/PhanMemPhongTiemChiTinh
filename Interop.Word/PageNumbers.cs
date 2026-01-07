using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x0200013C RID: 316
	[TypeLibType(4288)]
	[DefaultMember("Item")]
	[Guid("00020986-0000-0000-C000-000000000046")]
	[ComImport]
	public interface PageNumbers : IEnumerable
	{
		// Token: 0x1700067E RID: 1662
		// (get) Token: 0x06000C4D RID: 3149
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700067F RID: 1663
		// (get) Token: 0x06000C4E RID: 3150
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000680 RID: 1664
		// (get) Token: 0x06000C4F RID: 3151
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000C50 RID: 3152
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000681 RID: 1665
		// (get) Token: 0x06000C51 RID: 3153
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000682 RID: 1666
		// (get) Token: 0x06000C52 RID: 3154
		// (set) Token: 0x06000C53 RID: 3155
		[DispId(2)]
		WdPageNumberStyle NumberStyle { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000683 RID: 1667
		// (get) Token: 0x06000C54 RID: 3156
		// (set) Token: 0x06000C55 RID: 3157
		[DispId(3)]
		bool IncludeChapterNumber { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000684 RID: 1668
		// (get) Token: 0x06000C56 RID: 3158
		// (set) Token: 0x06000C57 RID: 3159
		[DispId(4)]
		int HeadingLevelForChapter { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000685 RID: 1669
		// (get) Token: 0x06000C58 RID: 3160
		// (set) Token: 0x06000C59 RID: 3161
		[DispId(5)]
		WdSeparatorType ChapterPageSeparator { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000686 RID: 1670
		// (get) Token: 0x06000C5A RID: 3162
		// (set) Token: 0x06000C5B RID: 3163
		[DispId(6)]
		bool RestartNumberingAtSection { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000687 RID: 1671
		// (get) Token: 0x06000C5C RID: 3164
		// (set) Token: 0x06000C5D RID: 3165
		[DispId(7)]
		int StartingNumber { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000688 RID: 1672
		// (get) Token: 0x06000C5E RID: 3166
		// (set) Token: 0x06000C5F RID: 3167
		[DispId(8)]
		bool ShowFirstPageNumber { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000C60 RID: 3168
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		PageNumber Item([In] int Index);

		// Token: 0x06000C61 RID: 3169
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		PageNumber Add([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PageNumberAlignment, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FirstPage);

		// Token: 0x17000689 RID: 1673
		// (get) Token: 0x06000C62 RID: 3170
		// (set) Token: 0x06000C63 RID: 3171
		[DispId(10)]
		bool DoubleQuote { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
