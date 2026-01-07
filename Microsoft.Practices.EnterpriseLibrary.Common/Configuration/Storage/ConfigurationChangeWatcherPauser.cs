using System;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Storage
{
	// Token: 0x0200009E RID: 158
	internal class ConfigurationChangeWatcherPauser : IDisposable
	{
		// Token: 0x060003A7 RID: 935 RVA: 0x0000A3C1 File Offset: 0x000093C1
		public ConfigurationChangeWatcherPauser(IConfigurationChangeWatcher watcher)
		{
			this.watcher = watcher;
			if (watcher != null)
			{
				watcher.StopWatching();
			}
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x0000A3D9 File Offset: 0x000093D9
		public void Dispose()
		{
			if (this.watcher != null)
			{
				this.watcher.StartWatching();
			}
		}

		// Token: 0x0400010E RID: 270
		private readonly IConfigurationChangeWatcher watcher;
	}
}
