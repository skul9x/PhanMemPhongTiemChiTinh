using System;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x0200008C RID: 140
	[Guid("10020506-E260-11CF-AE68-00AA004A34D5")]
	[CoClass(typeof(ColumnClass))]
	[ComImport]
	public interface Column : _Column
	{
	}
}
