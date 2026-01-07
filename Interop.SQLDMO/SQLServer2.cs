using System;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001C4 RID: 452
	[Guid("10020216-E260-11CF-AE68-00AA004A34D5")]
	[CoClass(typeof(SQLServer2Class))]
	[ComImport]
	public interface SQLServer2 : _SQLServer2, ServerSink_Event
	{
	}
}
