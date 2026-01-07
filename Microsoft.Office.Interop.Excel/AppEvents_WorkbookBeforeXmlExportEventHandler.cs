using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000357 RID: 855
	// (Invoke) Token: 0x0600441C RID: 17436
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void AppEvents_WorkbookBeforeXmlExportEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb, [MarshalAs(UnmanagedType.Interface)] [In] XmlMap Map, [MarshalAs(UnmanagedType.BStr)] [In] string Url, [In] [Out] ref bool Cancel);
}
