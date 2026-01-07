using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200037F RID: 895
	// (Invoke) Token: 0x0600478D RID: 18317
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void WorkbookEvents_BeforeCloseEventHandler([In] [Out] ref bool Cancel);
}
