using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000352 RID: 850
	// (Invoke) Token: 0x06004412 RID: 17426
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void AppEvents_WorkbookPivotTableCloseConnectionEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb, [MarshalAs(UnmanagedType.Interface)] [In] PivotTable Target);
}
