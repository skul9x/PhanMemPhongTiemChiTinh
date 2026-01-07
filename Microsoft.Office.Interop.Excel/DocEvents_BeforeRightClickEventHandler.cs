using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000370 RID: 880
	// (Invoke) Token: 0x060045DB RID: 17883
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void DocEvents_BeforeRightClickEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Range Target, [In] [Out] ref bool Cancel);
}
