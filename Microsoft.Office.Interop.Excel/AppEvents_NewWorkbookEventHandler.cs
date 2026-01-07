using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200033C RID: 828
	// (Invoke) Token: 0x060043E6 RID: 17382
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void AppEvents_NewWorkbookEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb);
}
