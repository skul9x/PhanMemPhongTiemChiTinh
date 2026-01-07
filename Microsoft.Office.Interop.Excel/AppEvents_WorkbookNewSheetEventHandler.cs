using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200034A RID: 842
	// (Invoke) Token: 0x06004402 RID: 17410
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void AppEvents_WorkbookNewSheetEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb, [MarshalAs(UnmanagedType.IDispatch)] [In] object Sh);
}
