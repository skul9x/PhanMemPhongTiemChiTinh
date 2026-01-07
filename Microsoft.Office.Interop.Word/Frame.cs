using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200010B RID: 267
	[TypeLibType(4288)]
	[Guid("0002092A-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Frame
	{
		// Token: 0x1700058C RID: 1420
		// (get) Token: 0x06000A5E RID: 2654
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700058D RID: 1421
		// (get) Token: 0x06000A5F RID: 2655
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700058E RID: 1422
		// (get) Token: 0x06000A60 RID: 2656
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700058F RID: 1423
		// (get) Token: 0x06000A61 RID: 2657
		// (set) Token: 0x06000A62 RID: 2658
		[DispId(1)]
		WdFrameSizeRule HeightRule { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000590 RID: 1424
		// (get) Token: 0x06000A63 RID: 2659
		// (set) Token: 0x06000A64 RID: 2660
		[DispId(2)]
		WdFrameSizeRule WidthRule { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000591 RID: 1425
		// (get) Token: 0x06000A65 RID: 2661
		// (set) Token: 0x06000A66 RID: 2662
		[DispId(3)]
		float HorizontalDistanceFromText { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000592 RID: 1426
		// (get) Token: 0x06000A67 RID: 2663
		// (set) Token: 0x06000A68 RID: 2664
		[DispId(4)]
		float Height { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000593 RID: 1427
		// (get) Token: 0x06000A69 RID: 2665
		// (set) Token: 0x06000A6A RID: 2666
		[DispId(5)]
		float HorizontalPosition { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000594 RID: 1428
		// (get) Token: 0x06000A6B RID: 2667
		// (set) Token: 0x06000A6C RID: 2668
		[DispId(6)]
		bool LockAnchor { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000595 RID: 1429
		// (get) Token: 0x06000A6D RID: 2669
		// (set) Token: 0x06000A6E RID: 2670
		[DispId(7)]
		WdRelativeHorizontalPosition RelativeHorizontalPosition { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000596 RID: 1430
		// (get) Token: 0x06000A6F RID: 2671
		// (set) Token: 0x06000A70 RID: 2672
		[DispId(8)]
		WdRelativeVerticalPosition RelativeVerticalPosition { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000597 RID: 1431
		// (get) Token: 0x06000A71 RID: 2673
		// (set) Token: 0x06000A72 RID: 2674
		[DispId(9)]
		float VerticalDistanceFromText { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000598 RID: 1432
		// (get) Token: 0x06000A73 RID: 2675
		// (set) Token: 0x06000A74 RID: 2676
		[DispId(10)]
		float VerticalPosition { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000599 RID: 1433
		// (get) Token: 0x06000A75 RID: 2677
		// (set) Token: 0x06000A76 RID: 2678
		[DispId(11)]
		float Width { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700059A RID: 1434
		// (get) Token: 0x06000A77 RID: 2679
		// (set) Token: 0x06000A78 RID: 2680
		[DispId(12)]
		bool TextWrap { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700059B RID: 1435
		// (get) Token: 0x06000A79 RID: 2681
		[DispId(13)]
		Shading Shading { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700059C RID: 1436
		// (get) Token: 0x06000A7A RID: 2682
		// (set) Token: 0x06000A7B RID: 2683
		[DispId(1100)]
		Borders Borders { [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x1700059D RID: 1437
		// (get) Token: 0x06000A7C RID: 2684
		[DispId(15)]
		Range Range { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000A7D RID: 2685
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06000A7E RID: 2686
		[DispId(65535)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select();

		// Token: 0x06000A7F RID: 2687
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Copy();

		// Token: 0x06000A80 RID: 2688
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Cut();
	}
}
