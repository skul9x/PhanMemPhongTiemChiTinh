using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200038E RID: 910
	// (Invoke) Token: 0x060047AB RID: 18347
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void WorkbookEvents_SheetChangeEventHandler([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh, [MarshalAs(UnmanagedType.Interface)] [In] Range Target);
}
