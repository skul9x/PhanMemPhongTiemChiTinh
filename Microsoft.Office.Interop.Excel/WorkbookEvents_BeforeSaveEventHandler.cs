using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000380 RID: 896
	// (Invoke) Token: 0x0600478F RID: 18319
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void WorkbookEvents_BeforeSaveEventHandler([In] bool SaveAsUI, [In] [Out] ref bool Cancel);
}
