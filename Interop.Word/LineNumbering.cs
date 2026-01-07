using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000128 RID: 296
	[TypeLibType(4288)]
	[Guid("00020972-0000-0000-C000-000000000046")]
	[ComImport]
	public interface LineNumbering
	{
		// Token: 0x170005C5 RID: 1477
		// (get) Token: 0x06000ACD RID: 2765
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005C6 RID: 1478
		// (get) Token: 0x06000ACE RID: 2766
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005C7 RID: 1479
		// (get) Token: 0x06000ACF RID: 2767
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170005C8 RID: 1480
		// (get) Token: 0x06000AD0 RID: 2768
		// (set) Token: 0x06000AD1 RID: 2769
		[DispId(100)]
		WdNumberingRule RestartMode { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005C9 RID: 1481
		// (get) Token: 0x06000AD2 RID: 2770
		// (set) Token: 0x06000AD3 RID: 2771
		[DispId(101)]
		int StartingNumber { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005CA RID: 1482
		// (get) Token: 0x06000AD4 RID: 2772
		// (set) Token: 0x06000AD5 RID: 2773
		[DispId(102)]
		float DistanceFromText { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005CB RID: 1483
		// (get) Token: 0x06000AD6 RID: 2774
		// (set) Token: 0x06000AD7 RID: 2775
		[DispId(103)]
		int CountBy { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005CC RID: 1484
		// (get) Token: 0x06000AD8 RID: 2776
		// (set) Token: 0x06000AD9 RID: 2777
		[DispId(104)]
		int Active { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
