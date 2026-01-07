using System;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000FF RID: 255
	[CoClass(typeof(BackupDeviceClass))]
	[Guid("10021106-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface BackupDevice : _BackupDevice
	{
	}
}
