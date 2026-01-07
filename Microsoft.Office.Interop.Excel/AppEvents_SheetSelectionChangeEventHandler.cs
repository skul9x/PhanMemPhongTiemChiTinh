using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200033D RID: 829
	// (Invoke) Token: 0x060043E8 RID: 17384
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void AppEvents_SheetSelectionChangeEventHandler([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh, [MarshalAs(UnmanagedType.Interface)] [In] Range Target);
}
