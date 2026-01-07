using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000367 RID: 871
	// (Invoke) Token: 0x0600451A RID: 17690
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void ChartEvents_BeforeDoubleClickEventHandler([In] int ElementID, [In] int Arg1, [In] int Arg2, [In] [Out] ref bool Cancel);
}
