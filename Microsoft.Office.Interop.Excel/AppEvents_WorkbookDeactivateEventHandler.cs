using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000346 RID: 838
	// (Invoke) Token: 0x060043FA RID: 17402
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void AppEvents_WorkbookDeactivateEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb);
}
