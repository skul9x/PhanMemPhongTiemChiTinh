using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200034E RID: 846
	// (Invoke) Token: 0x0600440A RID: 17418
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void AppEvents_WindowActivateEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb, [MarshalAs(UnmanagedType.Interface)] [In] Window Wn);
}
