using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200036F RID: 879
	// (Invoke) Token: 0x060045D9 RID: 17881
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void DocEvents_BeforeDoubleClickEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Range Target, [In] [Out] ref bool Cancel);
}
