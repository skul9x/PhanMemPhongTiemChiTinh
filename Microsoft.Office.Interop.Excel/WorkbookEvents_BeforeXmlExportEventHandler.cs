using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000396 RID: 918
	// (Invoke) Token: 0x060047BB RID: 18363
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void WorkbookEvents_BeforeXmlExportEventHandler([MarshalAs(UnmanagedType.Interface)] [In] XmlMap Map, [MarshalAs(UnmanagedType.BStr)] [In] string Url, [In] [Out] ref bool Cancel);
}
