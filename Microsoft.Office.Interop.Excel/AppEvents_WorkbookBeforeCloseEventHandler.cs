using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000347 RID: 839
	// (Invoke) Token: 0x060043FC RID: 17404
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void AppEvents_WorkbookBeforeCloseEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb, [In] [Out] ref bool Cancel);
}
