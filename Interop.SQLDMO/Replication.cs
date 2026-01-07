using System;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x0200014C RID: 332
	[Guid("10031006-E260-11CF-AE68-00AA004A34D5")]
	[CoClass(typeof(ReplicationClass))]
	[ComImport]
	public interface Replication : _Replication, ReplicationSink_Event
	{
	}
}
