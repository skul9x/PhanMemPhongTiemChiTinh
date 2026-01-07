using System;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000080 RID: 128
	[CoClass(typeof(SQLServerClass))]
	[Guid("10020206-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface SQLServer : _SQLServer, ServerSink_Event
	{
	}
}
