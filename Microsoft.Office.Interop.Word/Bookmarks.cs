using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000CD RID: 205
	[Guid("00020967-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Bookmarks : IEnumerable
	{
		// Token: 0x06000369 RID: 873
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x0600036A RID: 874
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x0600036B RID: 875
		// (set) Token: 0x0600036C RID: 876
		[DispId(3)]
		WdBookmarkSortBy DefaultSorting { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x0600036D RID: 877
		// (set) Token: 0x0600036E RID: 878
		[DispId(4)]
		bool ShowHidden { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x0600036F RID: 879
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x06000370 RID: 880
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x06000371 RID: 881
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170001D6 RID: 470
		[DispId(0)]
		Bookmark this[[MarshalAs(UnmanagedType.Struct)] [In] ref object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000373 RID: 883
		[DispId(5)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Bookmark Add([MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range);

		// Token: 0x06000374 RID: 884
		[DispId(6)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool Exists([MarshalAs(UnmanagedType.BStr)] [In] string Name);
	}
}
