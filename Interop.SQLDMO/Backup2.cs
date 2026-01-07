using System;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001EF RID: 495
	[Guid("10021F16-E260-11CF-AE68-00AA004A34D5")]
	[CoClass(typeof(Backup2Class))]
	[ComImport]
	public interface Backup2 : _Backup2, BackupSink_Event
	{
	}
}
