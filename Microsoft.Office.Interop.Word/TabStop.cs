using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000E3 RID: 227
	[Guid("00020954-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface TabStop
	{
		// Token: 0x17000366 RID: 870
		// (get) Token: 0x0600068A RID: 1674
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000367 RID: 871
		// (get) Token: 0x0600068B RID: 1675
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000368 RID: 872
		// (get) Token: 0x0600068C RID: 1676
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000369 RID: 873
		// (get) Token: 0x0600068D RID: 1677
		// (set) Token: 0x0600068E RID: 1678
		[DispId(100)]
		WdTabAlignment Alignment { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700036A RID: 874
		// (get) Token: 0x0600068F RID: 1679
		// (set) Token: 0x06000690 RID: 1680
		[DispId(101)]
		WdTabLeader Leader { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700036B RID: 875
		// (get) Token: 0x06000691 RID: 1681
		// (set) Token: 0x06000692 RID: 1682
		[DispId(102)]
		float Position { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700036C RID: 876
		// (get) Token: 0x06000693 RID: 1683
		[DispId(103)]
		bool CustomTab { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700036D RID: 877
		// (get) Token: 0x06000694 RID: 1684
		[DispId(104)]
		TabStop Next { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700036E RID: 878
		// (get) Token: 0x06000695 RID: 1685
		[DispId(105)]
		TabStop Previous { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000696 RID: 1686
		[DispId(200)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Clear();
	}
}
