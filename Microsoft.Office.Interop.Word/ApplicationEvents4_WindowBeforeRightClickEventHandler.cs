using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001B4 RID: 436
	// (Invoke) Token: 0x060017FC RID: 6140
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void ApplicationEvents4_WindowBeforeRightClickEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Selection Sel, [In] [Out] ref bool Cancel);
}
