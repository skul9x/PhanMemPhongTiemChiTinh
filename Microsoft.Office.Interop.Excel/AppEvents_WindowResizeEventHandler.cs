using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200034D RID: 845
	// (Invoke) Token: 0x06004408 RID: 17416
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void AppEvents_WindowResizeEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb, [MarshalAs(UnmanagedType.Interface)] [In] Window Wn);
}
