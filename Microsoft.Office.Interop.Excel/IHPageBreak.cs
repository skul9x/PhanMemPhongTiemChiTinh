using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000105 RID: 261
	[Guid("00024401-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IHPageBreak
	{
		// Token: 0x1700029E RID: 670
		// (get) Token: 0x06000680 RID: 1664
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x06000681 RID: 1665
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x06000682 RID: 1666
		[DispId(150)]
		Worksheet Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000683 RID: 1667
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06000684 RID: 1668
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DragOff([In] XlDirection Direction, [In] int RegionIndex);

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x06000685 RID: 1669
		// (set) Token: 0x06000686 RID: 1670
		[DispId(108)]
		XlPageBreak Type { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x06000687 RID: 1671
		[DispId(1422)]
		XlPageBreakExtent Extent { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x06000688 RID: 1672
		// (set) Token: 0x06000689 RID: 1673
		[DispId(1397)]
		Range Location { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }
	}
}
