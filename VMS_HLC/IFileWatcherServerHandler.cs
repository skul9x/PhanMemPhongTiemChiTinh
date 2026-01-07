using System;
using System.IO;

namespace VMS.FSW
{
	// Token: 0x02000004 RID: 4
	internal interface IFileWatcherServerHandler
	{
		// Token: 0x0600000D RID: 13
		void OnChanged(object source, FileSystemEventArgs e);

		// Token: 0x0600000E RID: 14
		void OnRenamed(object source, RenamedEventArgs e);
	}
}
