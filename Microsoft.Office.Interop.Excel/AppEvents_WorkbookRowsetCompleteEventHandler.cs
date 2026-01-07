using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000359 RID: 857
	// (Invoke) Token: 0x06004420 RID: 17440
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void AppEvents_WorkbookRowsetCompleteEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb, [MarshalAs(UnmanagedType.BStr)] [In] string Description, [MarshalAs(UnmanagedType.BStr)] [In] string Sheet, [In] bool Success);
}
