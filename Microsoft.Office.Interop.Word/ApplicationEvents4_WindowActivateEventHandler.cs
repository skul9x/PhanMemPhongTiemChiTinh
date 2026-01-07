using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001B1 RID: 433
	// (Invoke) Token: 0x060017F6 RID: 6134
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void ApplicationEvents4_WindowActivateEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [MarshalAs(UnmanagedType.Interface)] [In] Window Wn);
}
