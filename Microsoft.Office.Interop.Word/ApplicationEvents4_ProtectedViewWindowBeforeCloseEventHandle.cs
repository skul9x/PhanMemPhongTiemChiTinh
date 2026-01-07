using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001C8 RID: 456
	// (Invoke) Token: 0x06001824 RID: 6180
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void ApplicationEvents4_ProtectedViewWindowBeforeCloseEventHandler([MarshalAs(UnmanagedType.Interface)] [In] ProtectedViewWindow PvWindow, [In] int CloseReason, [In] [Out] ref bool Cancel);
}
