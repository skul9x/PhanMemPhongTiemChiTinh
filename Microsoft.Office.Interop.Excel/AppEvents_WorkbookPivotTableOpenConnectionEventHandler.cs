using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000353 RID: 851
	// (Invoke) Token: 0x06004414 RID: 17428
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void AppEvents_WorkbookPivotTableOpenConnectionEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb, [MarshalAs(UnmanagedType.Interface)] [In] PivotTable Target);
}
