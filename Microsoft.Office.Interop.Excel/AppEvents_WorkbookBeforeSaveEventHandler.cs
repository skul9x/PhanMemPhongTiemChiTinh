using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000348 RID: 840
	// (Invoke) Token: 0x060043FE RID: 17406
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void AppEvents_WorkbookBeforeSaveEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb, [In] bool SaveAsUI, [In] [Out] ref bool Cancel);
}
