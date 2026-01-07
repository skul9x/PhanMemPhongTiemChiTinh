using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x020000E3 RID: 227
	[Guid("00020954-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface TabStop
	{
		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x0600053F RID: 1343
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x06000540 RID: 1344
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x06000541 RID: 1345
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x06000542 RID: 1346
		// (set) Token: 0x06000543 RID: 1347
		[DispId(100)]
		WdTabAlignment Alignment { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x06000544 RID: 1348
		// (set) Token: 0x06000545 RID: 1349
		[DispId(101)]
		WdTabLeader Leader { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x06000546 RID: 1350
		// (set) Token: 0x06000547 RID: 1351
		[DispId(102)]
		float Position { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x06000548 RID: 1352
		[DispId(103)]
		bool CustomTab { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x06000549 RID: 1353
		[DispId(104)]
		TabStop Next { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x0600054A RID: 1354
		[DispId(105)]
		TabStop Previous { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600054B RID: 1355
		[DispId(200)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Clear();
	}
}
