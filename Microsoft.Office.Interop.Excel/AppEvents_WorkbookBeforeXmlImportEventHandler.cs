using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000355 RID: 853
	// (Invoke) Token: 0x06004418 RID: 17432
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void AppEvents_WorkbookBeforeXmlImportEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb, [MarshalAs(UnmanagedType.Interface)] [In] XmlMap Map, [MarshalAs(UnmanagedType.BStr)] [In] string Url, [In] bool IsRefresh, [In] [Out] ref bool Cancel);
}
