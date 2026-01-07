using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000376 RID: 886
	// (Invoke) Token: 0x060045E7 RID: 17895
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void DocEvents_PivotTableUpdateEventHandler([MarshalAs(UnmanagedType.Interface)] [In] PivotTable Target);
}
