using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000104 RID: 260
	[Guid("00024402-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IVPageBreak
	{
		// Token: 0x17000298 RID: 664
		// (get) Token: 0x06000676 RID: 1654
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x06000677 RID: 1655
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x06000678 RID: 1656
		[DispId(150)]
		Worksheet Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000679 RID: 1657
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x0600067A RID: 1658
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DragOff([In] XlDirection Direction, [In] int RegionIndex);

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x0600067B RID: 1659
		// (set) Token: 0x0600067C RID: 1660
		[DispId(108)]
		XlPageBreak Type { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x0600067D RID: 1661
		[DispId(1422)]
		XlPageBreakExtent Extent { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x0600067E RID: 1662
		// (set) Token: 0x0600067F RID: 1663
		[DispId(1397)]
		Range Location { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }
	}
}
