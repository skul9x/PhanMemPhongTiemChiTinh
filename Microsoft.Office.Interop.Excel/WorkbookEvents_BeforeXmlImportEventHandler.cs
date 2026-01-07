using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000394 RID: 916
	// (Invoke) Token: 0x060047B7 RID: 18359
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void WorkbookEvents_BeforeXmlImportEventHandler([MarshalAs(UnmanagedType.Interface)] [In] XmlMap Map, [MarshalAs(UnmanagedType.BStr)] [In] string Url, [In] bool IsRefresh, [In] [Out] ref bool Cancel);
}
