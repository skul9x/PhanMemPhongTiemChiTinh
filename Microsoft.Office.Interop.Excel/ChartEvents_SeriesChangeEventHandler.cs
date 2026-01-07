using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000369 RID: 873
	// (Invoke) Token: 0x0600451E RID: 17694
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void ChartEvents_SeriesChangeEventHandler([In] int SeriesIndex, [In] int PointIndex);
}
