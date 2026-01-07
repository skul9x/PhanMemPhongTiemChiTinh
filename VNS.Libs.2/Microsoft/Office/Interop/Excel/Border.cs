using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020000B9 RID: 185
	[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
	[Guid("00020854-0000-0000-C000-000000000046")]
	[CompilerGenerated]
	[TypeIdentifier]
	[ComImport]
	public interface Border
	{
		// Token: 0x0600076A RID: 1898
		void _VtblGap1_7();

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x0600076B RID: 1899
		// (set) Token: 0x0600076C RID: 1900
		object LineStyle { [DispId(119)] [PreserveSig] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(119)] [PreserveSig] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }
	}
}
