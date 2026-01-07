using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200033E RID: 830
	// (Invoke) Token: 0x060043EA RID: 17386
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void AppEvents_SheetBeforeDoubleClickEventHandler([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh, [MarshalAs(UnmanagedType.Interface)] [In] Range Target, [In] [Out] ref bool Cancel);
}
