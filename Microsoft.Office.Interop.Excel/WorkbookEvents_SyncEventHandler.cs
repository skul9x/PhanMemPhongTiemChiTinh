using System;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000393 RID: 915
	// (Invoke) Token: 0x060047B5 RID: 18357
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void WorkbookEvents_SyncEventHandler([In] MsoSyncEventType SyncEventType);
}
