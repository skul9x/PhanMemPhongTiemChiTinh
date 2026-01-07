using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000356 RID: 854
	// (Invoke) Token: 0x0600441A RID: 17434
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void AppEvents_WorkbookAfterXmlImportEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb, [MarshalAs(UnmanagedType.Interface)] [In] XmlMap Map, [In] bool IsRefresh, [In] XlXmlImportResult Result);
}
