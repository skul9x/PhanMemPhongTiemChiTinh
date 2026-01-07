using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200038F RID: 911
	// (Invoke) Token: 0x060047AD RID: 18349
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void WorkbookEvents_SheetFollowHyperlinkEventHandler([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh, [MarshalAs(UnmanagedType.Interface)] [In] Hyperlink Target);
}
