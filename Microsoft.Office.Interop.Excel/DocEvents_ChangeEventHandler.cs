using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000374 RID: 884
	// (Invoke) Token: 0x060045E3 RID: 17891
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void DocEvents_ChangeEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Range Target);
}
