using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200034C RID: 844
	// (Invoke) Token: 0x06004406 RID: 17414
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void AppEvents_WorkbookAddinUninstallEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb);
}
