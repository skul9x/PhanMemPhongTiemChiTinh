using System;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000A3 RID: 163
	[Guid("10021C06-E260-11CF-AE68-00AA004A34D5")]
	[CoClass(typeof(BulkCopyClass))]
	[ComImport]
	public interface BulkCopy : _BulkCopy, BulkCopySink_Event
	{
	}
}
