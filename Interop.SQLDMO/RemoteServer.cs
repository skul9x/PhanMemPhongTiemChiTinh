using System;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000108 RID: 264
	[Guid("10021506-E260-11CF-AE68-00AA004A34D5")]
	[CoClass(typeof(RemoteServerClass))]
	[ComImport]
	public interface RemoteServer : _RemoteServer
	{
	}
}
