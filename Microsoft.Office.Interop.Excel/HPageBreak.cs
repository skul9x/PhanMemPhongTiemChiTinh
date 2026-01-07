using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000225 RID: 549
	[Guid("00024401-0000-0000-C000-000000000046")]
	[InterfaceType(2)]
	[TypeLibType(4096)]
	[ComImport]
	public interface HPageBreak
	{
		// Token: 0x170012FF RID: 4863
		// (get) Token: 0x0600266E RID: 9838
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001300 RID: 4864
		// (get) Token: 0x0600266F RID: 9839
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001301 RID: 4865
		// (get) Token: 0x06002670 RID: 9840
		[DispId(150)]
		Worksheet Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002671 RID: 9841
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06002672 RID: 9842
		[DispId(1420)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void DragOff([In] XlDirection Direction, [In] int RegionIndex);

		// Token: 0x17001302 RID: 4866
		// (get) Token: 0x06002673 RID: 9843
		// (set) Token: 0x06002674 RID: 9844
		[DispId(108)]
		XlPageBreak Type { [DispId(108)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(108)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001303 RID: 4867
		// (get) Token: 0x06002675 RID: 9845
		[DispId(1422)]
		XlPageBreakExtent Extent { [DispId(1422)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001304 RID: 4868
		// (get) Token: 0x06002676 RID: 9846
		// (set) Token: 0x06002677 RID: 9847
		[DispId(1397)]
		Range Location { [DispId(1397)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1397)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }
	}
}
