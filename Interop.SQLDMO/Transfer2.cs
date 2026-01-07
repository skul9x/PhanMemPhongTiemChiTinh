using System;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001E5 RID: 485
	[Guid("10021E16-E260-11CF-AE68-00AA004A34D5")]
	[CoClass(typeof(Transfer2Class))]
	[ComImport]
	public interface Transfer2 : _Transfer2, TransferSink_Event
	{
	}
}
