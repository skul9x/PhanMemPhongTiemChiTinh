using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000398 RID: 920
	// (Invoke) Token: 0x060047BF RID: 18367
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void WorkbookEvents_RowsetCompleteEventHandler([MarshalAs(UnmanagedType.BStr)] [In] string Description, [MarshalAs(UnmanagedType.BStr)] [In] string Sheet, [In] bool Success);
}
