using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020000BB RID: 187
	[CompilerGenerated]
	[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
	[TypeIdentifier]
	[Guid("00020870-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Interior
	{
		// Token: 0x0600076D RID: 1901
		void _VtblGap1_3();

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x0600076E RID: 1902
		// (set) Token: 0x0600076F RID: 1903
		object Color { [DispId(99)] [PreserveSig] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(99)] [PreserveSig] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }
	}
}
