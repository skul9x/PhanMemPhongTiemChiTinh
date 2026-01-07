using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001C7 RID: 455
	// (Invoke) Token: 0x06001822 RID: 6178
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void ApplicationEvents4_ProtectedViewWindowBeforeEditEventHandler([MarshalAs(UnmanagedType.Interface)] [In] ProtectedViewWindow PvWindow, [In] [Out] ref bool Cancel);
}
