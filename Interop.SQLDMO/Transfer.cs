using System;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000E1 RID: 225
	[Guid("10021E06-E260-11CF-AE68-00AA004A34D5")]
	[CoClass(typeof(TransferClass))]
	[ComImport]
	public interface Transfer : _Transfer, TransferSink_Event
	{
	}
}
