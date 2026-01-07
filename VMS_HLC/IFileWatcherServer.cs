using System;

namespace VMS.FSW
{
	// Token: 0x02000003 RID: 3
	internal interface IFileWatcherServer
	{
		// Token: 0x0600000A RID: 10
		void AddWatcher(string folderPath);

		// Token: 0x0600000B RID: 11
		void StartServer();

		// Token: 0x0600000C RID: 12
		void StopServer();
	}
}
