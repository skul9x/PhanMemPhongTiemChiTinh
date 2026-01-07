using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000395 RID: 917
	// (Invoke) Token: 0x060047B9 RID: 18361
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void WorkbookEvents_AfterXmlImportEventHandler([MarshalAs(UnmanagedType.Interface)] [In] XmlMap Map, [In] bool IsRefresh, [In] XlXmlImportResult Result);
}
