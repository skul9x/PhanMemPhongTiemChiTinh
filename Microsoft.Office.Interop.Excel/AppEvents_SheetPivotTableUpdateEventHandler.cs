using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000351 RID: 849
	// (Invoke) Token: 0x06004410 RID: 17424
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void AppEvents_SheetPivotTableUpdateEventHandler([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh, [MarshalAs(UnmanagedType.Interface)] [In] PivotTable Target);
}
