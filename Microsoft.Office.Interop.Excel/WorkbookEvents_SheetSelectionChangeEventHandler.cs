using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000388 RID: 904
	// (Invoke) Token: 0x0600479F RID: 18335
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void WorkbookEvents_SheetSelectionChangeEventHandler([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh, [MarshalAs(UnmanagedType.Interface)] [In] Range Target);
}
