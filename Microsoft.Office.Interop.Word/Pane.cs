using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000D4 RID: 212
	[Guid("00020960-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Pane
	{
		// Token: 0x1700021E RID: 542
		// (get) Token: 0x060003F5 RID: 1013
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x060003F6 RID: 1014
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x060003F7 RID: 1015
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x060003F8 RID: 1016
		[DispId(1)]
		Document Document { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x060003F9 RID: 1017
		[DispId(3)]
		Selection Selection { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x060003FA RID: 1018
		// (set) Token: 0x060003FB RID: 1019
		[DispId(4)]
		bool DisplayRulers { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x060003FC RID: 1020
		// (set) Token: 0x060003FD RID: 1021
		[DispId(5)]
		bool DisplayVerticalRuler { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x060003FE RID: 1022
		[DispId(7)]
		Zooms Zooms { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x060003FF RID: 1023
		[DispId(9)]
		int Index { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x06000400 RID: 1024
		[DispId(10)]
		View View { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x06000401 RID: 1025
		[DispId(11)]
		Pane Next { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x06000402 RID: 1026
		[DispId(12)]
		Pane Previous { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x06000403 RID: 1027
		// (set) Token: 0x06000404 RID: 1028
		[DispId(13)]
		int HorizontalPercentScrolled { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x06000405 RID: 1029
		// (set) Token: 0x06000406 RID: 1030
		[DispId(14)]
		int VerticalPercentScrolled { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x06000407 RID: 1031
		// (set) Token: 0x06000408 RID: 1032
		[DispId(15)]
		int MinimumFontSize { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x06000409 RID: 1033
		// (set) Token: 0x0600040A RID: 1034
		[DispId(16)]
		bool BrowseToWindow { [TypeLibFunc(64)] [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x0600040B RID: 1035
		[DispId(17)]
		int BrowseWidth { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600040C RID: 1036
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Activate();

		// Token: 0x0600040D RID: 1037
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Close();

		// Token: 0x0600040E RID: 1038
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void LargeScroll([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Down, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Up, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ToRight, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ToLeft);

		// Token: 0x0600040F RID: 1039
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SmallScroll([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Down, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Up, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ToRight, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ToLeft);

		// Token: 0x06000410 RID: 1040
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AutoScroll([In] int Velocity);

		// Token: 0x06000411 RID: 1041
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PageScroll([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Down, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Up);

		// Token: 0x06000412 RID: 1042
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void NewFrameset();

		// Token: 0x06000413 RID: 1043
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void TOCInFrameset();

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x06000414 RID: 1044
		[DispId(18)]
		Frameset Frameset { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x06000415 RID: 1045
		[DispId(19)]
		Pages Pages { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
