using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200019B RID: 411
	// (Invoke) Token: 0x06001786 RID: 6022
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void ApplicationEvents3_WindowBeforeRightClickEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Selection Sel, [In] ref bool Cancel);
}
