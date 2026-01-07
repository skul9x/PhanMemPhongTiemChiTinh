using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200038B RID: 907
	// (Invoke) Token: 0x060047A5 RID: 18341
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void WorkbookEvents_SheetActivateEventHandler([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh);
}
