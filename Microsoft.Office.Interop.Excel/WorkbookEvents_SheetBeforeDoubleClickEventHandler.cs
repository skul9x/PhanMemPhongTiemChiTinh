using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000389 RID: 905
	// (Invoke) Token: 0x060047A1 RID: 18337
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void WorkbookEvents_SheetBeforeDoubleClickEventHandler([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh, [MarshalAs(UnmanagedType.Interface)] [In] Range Target, [In] [Out] ref bool Cancel);
}
