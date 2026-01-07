using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001B5 RID: 437
	// (Invoke) Token: 0x060017FE RID: 6142
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void ApplicationEvents4_WindowBeforeDoubleClickEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Selection Sel, [In] [Out] ref bool Cancel);
}
