using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020000AE RID: 174
	[TypeIdentifier]
	[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
	[Guid("0002084D-0000-0000-C000-000000000046")]
	[CompilerGenerated]
	[ComImport]
	public interface Font
	{
		// Token: 0x0600073F RID: 1855
		void _VtblGap1_5();

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x06000740 RID: 1856
		// (set) Token: 0x06000741 RID: 1857
		object Bold { [DispId(96)] [PreserveSig] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(96)] [PreserveSig] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x06000742 RID: 1858
		// (set) Token: 0x06000743 RID: 1859
		object Color { [DispId(99)] [PreserveSig] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(99)] [PreserveSig] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x06000744 RID: 1860
		void _VtblGap2_2();

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x06000745 RID: 1861
		// (set) Token: 0x06000746 RID: 1862
		object FontStyle { [DispId(177)] [PreserveSig] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(177)] [PreserveSig] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x06000747 RID: 1863
		void _VtblGap3_8();

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x06000748 RID: 1864
		// (set) Token: 0x06000749 RID: 1865
		object Size { [DispId(104)] [PreserveSig] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(104)] [PreserveSig] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }
	}
}
