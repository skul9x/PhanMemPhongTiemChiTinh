using System;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001FA RID: 506
	[Guid("10023213-E260-11CF-AE68-00AA004A34D5")]
	[CoClass(typeof(Restore2Class))]
	[ComImport]
	public interface Restore2 : _Restore2, RestoreSink_Event
	{
	}
}
