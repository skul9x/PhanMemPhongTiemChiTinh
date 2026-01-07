using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000322 RID: 802
	[InterfaceType(2)]
	[TypeLibType(4096)]
	[Guid("000244A2-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Page
	{
		// Token: 0x170020F9 RID: 8441
		// (get) Token: 0x06004095 RID: 16533
		[DispId(1018)]
		HeaderFooter LeftHeader { [DispId(1018)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170020FA RID: 8442
		// (get) Token: 0x06004096 RID: 16534
		[DispId(1011)]
		HeaderFooter CenterHeader { [DispId(1011)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170020FB RID: 8443
		// (get) Token: 0x06004097 RID: 16535
		[DispId(1026)]
		HeaderFooter RightHeader { [DispId(1026)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170020FC RID: 8444
		// (get) Token: 0x06004098 RID: 16536
		[DispId(1017)]
		HeaderFooter LeftFooter { [DispId(1017)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170020FD RID: 8445
		// (get) Token: 0x06004099 RID: 16537
		[DispId(1010)]
		HeaderFooter CenterFooter { [DispId(1010)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170020FE RID: 8446
		// (get) Token: 0x0600409A RID: 16538
		[DispId(1025)]
		HeaderFooter RightFooter { [DispId(1025)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
