using System;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001F1 RID: 497
	[CoClass(typeof(BulkCopy2Class))]
	[Guid("10021C16-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface BulkCopy2 : _BulkCopy2, BulkCopySink_Event
	{
	}
}
