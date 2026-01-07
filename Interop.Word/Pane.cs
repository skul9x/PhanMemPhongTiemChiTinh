using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x020000D4 RID: 212
	[TypeLibType(4288)]
	[Guid("00020960-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Pane
	{
		// Token: 0x1700019A RID: 410
		// (get) Token: 0x060002EE RID: 750
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x060002EF RID: 751
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x060002F0 RID: 752
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x060002F1 RID: 753
		[DispId(1)]
		Document Document { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x060002F2 RID: 754
		[DispId(3)]
		Selection Selection { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x060002F3 RID: 755
		// (set) Token: 0x060002F4 RID: 756
		[DispId(4)]
		bool DisplayRulers { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x060002F5 RID: 757
		// (set) Token: 0x060002F6 RID: 758
		[DispId(5)]
		bool DisplayVerticalRuler { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x060002F7 RID: 759
		[DispId(7)]
		Zooms Zooms { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x060002F8 RID: 760
		[DispId(9)]
		int Index { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x060002F9 RID: 761
		[DispId(10)]
		View View { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x060002FA RID: 762
		[DispId(11)]
		Pane Next { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x060002FB RID: 763
		[DispId(12)]
		Pane Previous { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x060002FC RID: 764
		// (set) Token: 0x060002FD RID: 765
		[DispId(13)]
		int HorizontalPercentScrolled { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x060002FE RID: 766
		// (set) Token: 0x060002FF RID: 767
		[DispId(14)]
		int VerticalPercentScrolled { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x06000300 RID: 768
		// (set) Token: 0x06000301 RID: 769
		[DispId(15)]
		int MinimumFontSize { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x06000302 RID: 770
		// (set) Token: 0x06000303 RID: 771
		[DispId(16)]
		bool BrowseToWindow { [TypeLibFunc(64)] [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x06000304 RID: 772
		[DispId(17)]
		int BrowseWidth { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000305 RID: 773
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Activate();

		// Token: 0x06000306 RID: 774
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Close();

		// Token: 0x06000307 RID: 775
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void LargeScroll([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Down, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Up, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ToRight, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ToLeft);

		// Token: 0x06000308 RID: 776
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SmallScroll([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Down, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Up, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ToRight, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ToLeft);

		// Token: 0x06000309 RID: 777
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AutoScroll([In] int Velocity);

		// Token: 0x0600030A RID: 778
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PageScroll([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Down, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Up);

		// Token: 0x0600030B RID: 779
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void NewFrameset();

		// Token: 0x0600030C RID: 780
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void TOCInFrameset();

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x0600030D RID: 781
		[DispId(18)]
		Frameset Frameset { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
