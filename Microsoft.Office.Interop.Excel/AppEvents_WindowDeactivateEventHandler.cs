using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200034F RID: 847
	// (Invoke) Token: 0x0600440C RID: 17420
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void AppEvents_WindowDeactivateEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb, [MarshalAs(UnmanagedType.Interface)] [In] Window Wn);
}
