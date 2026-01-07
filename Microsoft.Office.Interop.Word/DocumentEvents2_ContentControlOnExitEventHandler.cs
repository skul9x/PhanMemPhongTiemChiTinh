using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001DC RID: 476
	// (Invoke) Token: 0x06001A34 RID: 6708
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void DocumentEvents2_ContentControlOnExitEventHandler([MarshalAs(UnmanagedType.Interface)] [In] ContentControl ContentControl, [In] [Out] ref bool Cancel);
}
