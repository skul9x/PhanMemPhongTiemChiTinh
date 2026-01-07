using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000382 RID: 898
	// (Invoke) Token: 0x06004793 RID: 18323
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void WorkbookEvents_NewSheetEventHandler([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh);
}
