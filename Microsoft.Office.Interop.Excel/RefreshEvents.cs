using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200028D RID: 653
	[InterfaceType(2)]
	[Guid("0002441B-0000-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface RefreshEvents
	{
		// Token: 0x06003680 RID: 13952
		[DispId(1596)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void BeforeRefresh([In] [Out] ref bool Cancel);

		// Token: 0x06003681 RID: 13953
		[DispId(1597)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void AfterRefresh([In] bool Success);
	}
}
