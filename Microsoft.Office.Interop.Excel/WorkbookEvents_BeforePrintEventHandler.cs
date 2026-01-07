using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000381 RID: 897
	// (Invoke) Token: 0x06004791 RID: 18321
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void WorkbookEvents_BeforePrintEventHandler([In] [Out] ref bool Cancel);
}
