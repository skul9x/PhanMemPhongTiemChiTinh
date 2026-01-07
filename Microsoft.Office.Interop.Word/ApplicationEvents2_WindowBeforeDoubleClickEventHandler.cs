using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200018E RID: 398
	// (Invoke) Token: 0x0600173E RID: 5950
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void ApplicationEvents2_WindowBeforeDoubleClickEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Selection Sel, [In] ref bool Cancel);
}
