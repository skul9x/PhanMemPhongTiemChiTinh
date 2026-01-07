using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x020000CD RID: 205
	[Guid("00020967-0000-0000-C000-000000000046")]
	[DefaultMember("Item")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Bookmarks : IEnumerable
	{
		// Token: 0x0600026E RID: 622
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x0600026F RID: 623
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x06000270 RID: 624
		// (set) Token: 0x06000271 RID: 625
		[DispId(3)]
		WdBookmarkSortBy DefaultSorting { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x06000272 RID: 626
		// (set) Token: 0x06000273 RID: 627
		[DispId(4)]
		bool ShowHidden { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x06000274 RID: 628
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x06000275 RID: 629
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x06000276 RID: 630
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000277 RID: 631
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Bookmark Item([MarshalAs(UnmanagedType.Struct)] [In] ref object Index);

		// Token: 0x06000278 RID: 632
		[DispId(5)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Bookmark Add([MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range);

		// Token: 0x06000279 RID: 633
		[DispId(6)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool Exists([MarshalAs(UnmanagedType.BStr)] [In] string Name);
	}
}
