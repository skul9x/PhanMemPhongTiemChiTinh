using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001B2 RID: 434
	// (Invoke) Token: 0x060017F8 RID: 6136
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void ApplicationEvents4_WindowDeactivateEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [MarshalAs(UnmanagedType.Interface)] [In] Window Wn);
}
