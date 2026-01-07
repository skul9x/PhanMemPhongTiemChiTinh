using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000397 RID: 919
	// (Invoke) Token: 0x060047BD RID: 18365
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void WorkbookEvents_AfterXmlExportEventHandler([MarshalAs(UnmanagedType.Interface)] [In] XmlMap Map, [MarshalAs(UnmanagedType.BStr)] [In] string Url, [In] XlXmlExportResult Result);
}
