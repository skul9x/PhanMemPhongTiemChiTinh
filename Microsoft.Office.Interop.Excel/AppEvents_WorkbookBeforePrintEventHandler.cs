using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000349 RID: 841
	// (Invoke) Token: 0x06004400 RID: 17408
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void AppEvents_WorkbookBeforePrintEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb, [In] [Out] ref bool Cancel);
}
