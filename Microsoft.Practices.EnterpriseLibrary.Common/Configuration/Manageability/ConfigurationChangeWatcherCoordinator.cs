using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Storage;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability
{
	// Token: 0x0200003E RID: 62
	public class ConfigurationChangeWatcherCoordinator : IDisposable
	{
		// Token: 0x0600018C RID: 396 RVA: 0x00005B5E File Offset: 0x00004B5E
		public ConfigurationChangeWatcherCoordinator(string mainConfigurationFileName, bool refresh)
		{
			this.mainConfigurationFileName = mainConfigurationFileName;
			this.mainConfigurationFilePath = Path.GetDirectoryName(mainConfigurationFileName);
			this.refresh = refresh;
			this.configSourceWatcherMapping = new Dictionary<string, ConfigurationChangeFileWatcher>();
			this.CreateWatcherForConfigSource("");
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x0600018D RID: 397 RVA: 0x00005B96 File Offset: 0x00004B96
		public ICollection<string> WatchedConfigSources
		{
			get
			{
				return this.configSourceWatcherMapping.Keys;
			}
		}

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x0600018E RID: 398 RVA: 0x00005BA3 File Offset: 0x00004BA3
		// (remove) Token: 0x0600018F RID: 399 RVA: 0x00005BBC File Offset: 0x00004BBC
		public event ConfigurationChangedEventHandler ConfigurationChanged;

		// Token: 0x06000190 RID: 400 RVA: 0x00005BD8 File Offset: 0x00004BD8
		private void CreateWatcherForConfigSource(string configSource)
		{
			ConfigurationChangeFileWatcher configurationChangeFileWatcher;
			if ("".Equals(configSource))
			{
				configurationChangeFileWatcher = new ConfigurationChangeFileWatcher(this.mainConfigurationFileName, configSource);
			}
			else
			{
				configurationChangeFileWatcher = new ConfigurationChangeFileWatcher(Path.Combine(this.mainConfigurationFilePath, configSource), configSource);
			}
			configurationChangeFileWatcher.ConfigurationChanged += this.OnConfigurationChanged;
			this.configSourceWatcherMapping.Add(configSource, configurationChangeFileWatcher);
			if (this.refresh)
			{
				configurationChangeFileWatcher.StartWatching();
			}
		}

		// Token: 0x06000191 RID: 401 RVA: 0x00005C44 File Offset: 0x00004C44
		public void Dispose()
		{
			foreach (IDisposable disposable in this.configSourceWatcherMapping.Values)
			{
				disposable.Dispose();
			}
		}

		// Token: 0x06000192 RID: 402 RVA: 0x00005C9C File Offset: 0x00004C9C
		public bool IsWatchingConfigSource(string configSource)
		{
			return this.configSourceWatcherMapping.ContainsKey(configSource);
		}

		// Token: 0x06000193 RID: 403 RVA: 0x00005CAA File Offset: 0x00004CAA
		public void OnConfigurationChanged(object sender, ConfigurationChangedEventArgs args)
		{
			if (this.ConfigurationChanged != null)
			{
				this.ConfigurationChanged(this, args);
			}
		}

		// Token: 0x06000194 RID: 404 RVA: 0x00005CC4 File Offset: 0x00004CC4
		public void RemoveWatcherForConfigSource(string configSource)
		{
			ConfigurationChangeFileWatcher configurationChangeFileWatcher;
			this.configSourceWatcherMapping.TryGetValue(configSource, out configurationChangeFileWatcher);
			if (configurationChangeFileWatcher != null)
			{
				this.configSourceWatcherMapping.Remove(configSource);
				configurationChangeFileWatcher.Dispose();
			}
		}

		// Token: 0x06000195 RID: 405 RVA: 0x00005CF6 File Offset: 0x00004CF6
		public void SetWatcherForConfigSource(string configSource)
		{
			if (!this.IsWatchingConfigSource(configSource))
			{
				this.CreateWatcherForConfigSource(configSource);
			}
		}

		// Token: 0x04000081 RID: 129
		public const string MainConfigurationFileSource = "";

		// Token: 0x04000082 RID: 130
		private readonly Dictionary<string, ConfigurationChangeFileWatcher> configSourceWatcherMapping;

		// Token: 0x04000083 RID: 131
		private readonly string mainConfigurationFileName;

		// Token: 0x04000084 RID: 132
		private readonly string mainConfigurationFilePath;

		// Token: 0x04000085 RID: 133
		private readonly bool refresh;
	}
}
