using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200033F RID: 831
	// (Invoke) Token: 0x060043EC RID: 17388
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void AppEvents_SheetBeforeRightClickEventHandler([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh, [MarshalAs(UnmanagedType.Interface)] [In] Range Target, [In] [Out] ref bool Cancel);
}
