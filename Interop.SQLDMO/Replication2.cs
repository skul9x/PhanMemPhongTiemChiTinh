using System;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000200 RID: 512
	[Guid("10031016-E260-11CF-AE68-00AA004A34D5")]
	[CoClass(typeof(Replication2Class))]
	[ComImport]
	public interface Replication2 : _Replication2, ReplicationSink_Event
	{
	}
}
