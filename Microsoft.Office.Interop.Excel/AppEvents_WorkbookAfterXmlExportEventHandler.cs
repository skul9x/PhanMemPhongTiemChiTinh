using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000358 RID: 856
	// (Invoke) Token: 0x0600441E RID: 17438
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void AppEvents_WorkbookAfterXmlExportEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb, [MarshalAs(UnmanagedType.Interface)] [In] XmlMap Map, [MarshalAs(UnmanagedType.BStr)] [In] string Url, [In] XlXmlExportResult Result);
}
