using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000345 RID: 837
	// (Invoke) Token: 0x060043F8 RID: 17400
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void AppEvents_WorkbookActivateEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb);
}
