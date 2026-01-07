using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200036E RID: 878
	// (Invoke) Token: 0x060045D7 RID: 17879
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void DocEvents_SelectionChangeEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Range Target);
}
