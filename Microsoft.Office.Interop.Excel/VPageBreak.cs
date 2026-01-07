using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000224 RID: 548
	[Guid("00024402-0000-0000-C000-000000000046")]
	[InterfaceType(2)]
	[TypeLibType(4096)]
	[ComImport]
	public interface VPageBreak
	{
		// Token: 0x170012F9 RID: 4857
		// (get) Token: 0x06002664 RID: 9828
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170012FA RID: 4858
		// (get) Token: 0x06002665 RID: 9829
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170012FB RID: 4859
		// (get) Token: 0x06002666 RID: 9830
		[DispId(150)]
		Worksheet Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002667 RID: 9831
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06002668 RID: 9832
		[DispId(1420)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void DragOff([In] XlDirection Direction, [In] int RegionIndex);

		// Token: 0x170012FC RID: 4860
		// (get) Token: 0x06002669 RID: 9833
		// (set) Token: 0x0600266A RID: 9834
		[DispId(108)]
		XlPageBreak Type { [DispId(108)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(108)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012FD RID: 4861
		// (get) Token: 0x0600266B RID: 9835
		[DispId(1422)]
		XlPageBreakExtent Extent { [DispId(1422)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170012FE RID: 4862
		// (get) Token: 0x0600266C RID: 9836
		// (set) Token: 0x0600266D RID: 9837
		[DispId(1397)]
		Range Location { [DispId(1397)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1397)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }
	}
}
