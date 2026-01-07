using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000362 RID: 866
	// (Invoke) Token: 0x06004510 RID: 17680
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void ChartEvents_MouseUpEventHandler([In] int Button, [In] int Shift, [In] int x, [In] int y);
}
