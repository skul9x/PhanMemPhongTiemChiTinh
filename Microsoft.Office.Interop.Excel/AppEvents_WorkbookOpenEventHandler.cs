using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000344 RID: 836
	// (Invoke) Token: 0x060043F6 RID: 17398
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void AppEvents_WorkbookOpenEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb);
}
