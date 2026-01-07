using System;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000144 RID: 324
	[Guid("10023203-E260-11CF-AE68-00AA004A34D5")]
	[CoClass(typeof(RestoreClass))]
	[ComImport]
	public interface Restore : _Restore, RestoreSink_Event
	{
	}
}
