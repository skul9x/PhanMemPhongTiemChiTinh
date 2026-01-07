using System;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000354 RID: 852
	// (Invoke) Token: 0x06004416 RID: 17430
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void AppEvents_WorkbookSyncEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb, [In] MsoSyncEventType SyncEventType);
}
