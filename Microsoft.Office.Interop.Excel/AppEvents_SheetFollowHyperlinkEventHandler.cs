using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000350 RID: 848
	// (Invoke) Token: 0x0600440E RID: 17422
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void AppEvents_SheetFollowHyperlinkEventHandler([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh, [MarshalAs(UnmanagedType.Interface)] [In] Hyperlink Target);
}
