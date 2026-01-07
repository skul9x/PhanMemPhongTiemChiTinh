using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000264 RID: 612
	[InterfaceType(2)]
	[Guid("00020895-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface Pane
	{
		// Token: 0x1700175C RID: 5980
		// (get) Token: 0x06002F35 RID: 12085
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700175D RID: 5981
		// (get) Token: 0x06002F36 RID: 12086
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700175E RID: 5982
		// (get) Token: 0x06002F37 RID: 12087
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06002F38 RID: 12088
		[DispId(304)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		bool Activate();

		// Token: 0x1700175F RID: 5983
		// (get) Token: 0x06002F39 RID: 12089
		[DispId(486)]
		int Index { [DispId(486)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x06002F3A RID: 12090
		[DispId(547)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object LargeScroll([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Down, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Up, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ToRight, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ToLeft);

		// Token: 0x17001760 RID: 5984
		// (get) Token: 0x06002F3B RID: 12091
		// (set) Token: 0x06002F3C RID: 12092
		[DispId(654)]
		int ScrollColumn { [DispId(654)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(654)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001761 RID: 5985
		// (get) Token: 0x06002F3D RID: 12093
		// (set) Token: 0x06002F3E RID: 12094
		[DispId(655)]
		int ScrollRow { [DispId(655)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(655)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002F3F RID: 12095
		[DispId(548)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object SmallScroll([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Down, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Up, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ToRight, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ToLeft);

		// Token: 0x17001762 RID: 5986
		// (get) Token: 0x06002F40 RID: 12096
		[DispId(1118)]
		Range VisibleRange { [DispId(1118)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002F41 RID: 12097
		[DispId(1781)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ScrollIntoView([In] int Left, [In] int Top, [In] int Width, [In] int Height, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Start);

		// Token: 0x06002F42 RID: 12098
		[DispId(1776)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		int PointsToScreenPixelsX([In] int Points);

		// Token: 0x06002F43 RID: 12099
		[DispId(1777)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		int PointsToScreenPixelsY([In] int Points);
	}
}
