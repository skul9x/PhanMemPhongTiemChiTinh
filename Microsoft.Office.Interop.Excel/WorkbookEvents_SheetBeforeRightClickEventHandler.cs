using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200038A RID: 906
	// (Invoke) Token: 0x060047A3 RID: 18339
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void WorkbookEvents_SheetBeforeRightClickEventHandler([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh, [MarshalAs(UnmanagedType.Interface)] [In] Range Target, [In] [Out] ref bool Cancel);
}
