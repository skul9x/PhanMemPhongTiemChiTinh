using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000390 RID: 912
	// (Invoke) Token: 0x060047AF RID: 18351
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void WorkbookEvents_SheetPivotTableUpdateEventHandler([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh, [MarshalAs(UnmanagedType.Interface)] [In] PivotTable Target);
}
