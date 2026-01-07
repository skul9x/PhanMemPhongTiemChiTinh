using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000343 RID: 835
	// (Invoke) Token: 0x060043F4 RID: 17396
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void AppEvents_SheetChangeEventHandler([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh, [MarshalAs(UnmanagedType.Interface)] [In] Range Target);
}
