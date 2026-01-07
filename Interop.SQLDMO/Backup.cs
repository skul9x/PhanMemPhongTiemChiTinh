using System;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001ED RID: 493
	[Guid("10021F06-E260-11CF-AE68-00AA004A34D5")]
	[CoClass(typeof(BackupClass))]
	[ComImport]
	public interface Backup : _Backup, BackupSink_Event
	{
	}
}
