using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200034B RID: 843
	// (Invoke) Token: 0x06004404 RID: 17412
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void AppEvents_WorkbookAddinInstallEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb);
}
