using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000342 RID: 834
	// (Invoke) Token: 0x060043F2 RID: 17394
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void AppEvents_SheetCalculateEventHandler([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh);
}
