using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration
{
	// Token: 0x02000011 RID: 17
	public abstract class BaseFileConfigurationSourceImplementation : IDisposable
	{
		// Token: 0x06000070 RID: 112 RVA: 0x00002BF0 File Offset: 0x00001BF0
		public BaseFileConfigurationSourceImplementation(string configurationFilepath, bool refresh)
		{
			this.configurationFilepath = configurationFilepath;
			this.refresh = (refresh && !string.IsNullOrEmpty(configurationFilepath));
			this.watchedConfigSourceMapping = new Dictionary<string, ConfigurationSourceWatcher>();
			this.watchedSectionMapping = new Dictionary<string, ConfigurationSourceWatcher>();
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00002C5D File Offset: 0x00001C5D
		public BaseFileConfigurationSourceImplementation(string configurationFilepath) : this(configurationFilepath, true)
		{
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000072 RID: 114 RVA: 0x00002C67 File Offset: 0x00001C67
		public IDictionary<string, ConfigurationSourceWatcher> ConfigSourceWatcherMappings
		{
			get
			{
				return this.watchedConfigSourceMapping;
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000073 RID: 115 RVA: 0x00002C6F File Offset: 0x00001C6F
		public EventHandlerList SectionChangedHandlers
		{
			get
			{
				return this.eventHandlers;
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000074 RID: 116 RVA: 0x00002C77 File Offset: 0x00001C77
		public ICollection<string> WatchedConfigSources
		{
			get
			{
				return this.watchedConfigSourceMapping.Keys;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000075 RID: 117 RVA: 0x00002C84 File Offset: 0x00001C84
		public ICollection<string> WatchedSections
		{
			get
			{
				return this.watchedSectionMapping.Keys;
			}
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00002C94 File Offset: 0x00001C94
		public void AddSectionChangeHandler(string sectionName, ConfigurationChangedEventHandler handler)
		{
			lock (this.eventHandlersLock)
			{
				this.eventHandlers.AddHandler(sectionName, handler);
			}
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00002CD4 File Offset: 0x00001CD4
		private static void AddSectionsToUpdate(ConfigurationSourceWatcher watcher, IDictionary<string, string> sectionsToUpdate)
		{
			foreach (string key in watcher.WatchedSections)
			{
				sectionsToUpdate.Add(key, watcher.ConfigSource);
			}
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00002D28 File Offset: 0x00001D28
		public void ConfigSourceChanged(string configSource)
		{
			IDictionary<string, string> dictionary = new Dictionary<string, string>();
			IDictionary<string, string> dictionary2 = new Dictionary<string, string>();
			ICollection<string> sectionsToNotify = new List<string>();
			lock (this.lockMe)
			{
				if (this.configFileWatcher != null)
				{
					BaseFileConfigurationSourceImplementation.AddSectionsToUpdate(this.configFileWatcher, dictionary);
				}
				foreach (ConfigurationSourceWatcher configurationSourceWatcher in this.watchedConfigSourceMapping.Values)
				{
					if (configurationSourceWatcher != this.configFileWatcher)
					{
						BaseFileConfigurationSourceImplementation.AddSectionsToUpdate(configurationSourceWatcher, dictionary2);
					}
				}
			}
			IDictionary<string, string> sectionsChangingSource;
			this.RefreshAndValidateSections(dictionary, dictionary2, out sectionsToNotify, out sectionsChangingSource);
			this.UpdateWatchersForSections(sectionsChangingSource);
			this.NotifyUpdatedSections(sectionsToNotify);
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00002DF4 File Offset: 0x00001DF4
		private ConfigurationSourceWatcher CreateWatcherForConfigSource(string configSource)
		{
			ConfigurationSourceWatcher configurationSourceWatcher;
			if (string.Empty == configSource)
			{
				configurationSourceWatcher = new ConfigurationFileSourceWatcher(this.configurationFilepath, configSource, this.refresh, new ConfigurationChangedEventHandler(this.OnConfigurationChanged));
				this.configFileWatcher = configurationSourceWatcher;
			}
			else
			{
				configurationSourceWatcher = new ConfigurationFileSourceWatcher(this.configurationFilepath, configSource, this.refresh && !"__null__".Equals(configSource), new ConfigurationChangedEventHandler(this.OnExternalConfigurationChanged));
			}
			this.watchedConfigSourceMapping.Add(configSource, configurationSourceWatcher);
			return configurationSourceWatcher;
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00002E78 File Offset: 0x00001E78
		public void Dispose()
		{
			foreach (IDisposable disposable in this.watchedConfigSourceMapping.Values)
			{
				disposable.Dispose();
			}
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00002ED0 File Offset: 0x00001ED0
		public void ExternalConfigSourceChanged(string configSource)
		{
			string[] array;
			lock (this.lockMe)
			{
				ConfigurationSourceWatcher configurationSourceWatcher;
				this.watchedConfigSourceMapping.TryGetValue(configSource, out configurationSourceWatcher);
				array = new string[configurationSourceWatcher.WatchedSections.Count];
				configurationSourceWatcher.WatchedSections.CopyTo(array, 0);
			}
			this.RefreshExternalSections(array);
			this.NotifyUpdatedSections(array);
		}

		// Token: 0x0600007C RID: 124
		public abstract ConfigurationSection GetSection(string sectionName);

		// Token: 0x0600007D RID: 125 RVA: 0x00002F40 File Offset: 0x00001F40
		private bool IsWatchingConfigSource(string configSource)
		{
			return this.watchedConfigSourceMapping.ContainsKey(configSource);
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00002F4E File Offset: 0x00001F4E
		private bool IsWatchingSection(string sectionName)
		{
			return this.watchedSectionMapping.ContainsKey(sectionName);
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00002F5C File Offset: 0x00001F5C
		private void LinkWatcherForSection(ConfigurationSourceWatcher watcher, string sectionName)
		{
			this.watchedSectionMapping.Add(sectionName, watcher);
			watcher.WatchedSections.Add(sectionName);
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00002F78 File Offset: 0x00001F78
		private void NotifyUpdatedSections(IEnumerable<string> sectionsToNotify)
		{
			foreach (string text in sectionsToNotify)
			{
				Delegate[] invocationList;
				lock (this.eventHandlersLock)
				{
					ConfigurationChangedEventHandler configurationChangedEventHandler = (ConfigurationChangedEventHandler)this.eventHandlers[text];
					if (configurationChangedEventHandler == null)
					{
						continue;
					}
					invocationList = configurationChangedEventHandler.GetInvocationList();
				}
				ConfigurationChangedEventArgs e = new ConfigurationChangedEventArgs(text);
				try
				{
					foreach (ConfigurationChangedEventHandler configurationChangedEventHandler2 in invocationList)
					{
						if (configurationChangedEventHandler2 != null)
						{
							configurationChangedEventHandler2(this, e);
						}
					}
				}
				catch
				{
				}
			}
		}

		// Token: 0x06000081 RID: 129 RVA: 0x0000304C File Offset: 0x0000204C
		private void OnConfigurationChanged(object sender, ConfigurationChangedEventArgs args)
		{
			this.ConfigSourceChanged(args.SectionName);
		}

		// Token: 0x06000082 RID: 130 RVA: 0x0000305A File Offset: 0x0000205A
		private void OnExternalConfigurationChanged(object sender, ConfigurationChangedEventArgs args)
		{
			this.ExternalConfigSourceChanged(args.SectionName);
		}

		// Token: 0x06000083 RID: 131
		protected abstract void RefreshAndValidateSections(IDictionary<string, string> localSectionsToRefresh, IDictionary<string, string> externalSectionsToRefresh, out ICollection<string> sectionsToNotify, out IDictionary<string, string> sectionsWithChangedConfigSource);

		// Token: 0x06000084 RID: 132
		protected abstract void RefreshExternalSections(string[] sectionsToRefresh);

		// Token: 0x06000085 RID: 133 RVA: 0x00003068 File Offset: 0x00002068
		private void RemoveConfigSourceWatcher(ConfigurationSourceWatcher watcher)
		{
			this.watchedConfigSourceMapping.Remove(watcher.ConfigSource);
			((IDisposable)watcher).Dispose();
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00003084 File Offset: 0x00002084
		public void RemoveSectionChangeHandler(string sectionName, ConfigurationChangedEventHandler handler)
		{
			lock (this.eventHandlersLock)
			{
				this.eventHandlers.RemoveHandler(sectionName, handler);
			}
		}

		// Token: 0x06000087 RID: 135 RVA: 0x000030C4 File Offset: 0x000020C4
		protected void SetConfigurationWatchers(string sectionName, ConfigurationSection configurationSection)
		{
			if (configurationSection != null)
			{
				lock (this.lockMe)
				{
					if (!this.IsWatchingSection(sectionName))
					{
						this.SetWatcherForSection(sectionName, configurationSection.SectionInformation.ConfigSource);
					}
				}
			}
		}

		// Token: 0x06000088 RID: 136 RVA: 0x00003118 File Offset: 0x00002118
		private void SetWatcherForSection(string sectionName, string configSource)
		{
			ConfigurationSourceWatcher configurationSourceWatcher;
			this.watchedConfigSourceMapping.TryGetValue(configSource, out configurationSourceWatcher);
			if (configurationSourceWatcher == null)
			{
				configurationSourceWatcher = this.CreateWatcherForConfigSource(configSource);
			}
			else
			{
				configurationSourceWatcher.StopWatching();
			}
			this.LinkWatcherForSection(configurationSourceWatcher, sectionName);
			configurationSourceWatcher.StartWatching();
			if (string.Empty != configSource && !this.IsWatchingConfigSource(string.Empty))
			{
				this.CreateWatcherForConfigSource(string.Empty).StartWatching();
			}
		}

		// Token: 0x06000089 RID: 137 RVA: 0x0000317F File Offset: 0x0000217F
		private void UnlinkWatcherForSection(ConfigurationSourceWatcher watcher, string sectionName)
		{
			this.watchedSectionMapping.Remove(sectionName);
			watcher.WatchedSections.Remove(sectionName);
			if (watcher.WatchedSections.Count == 0 && this.configFileWatcher != watcher)
			{
				this.RemoveConfigSourceWatcher(watcher);
			}
		}

		// Token: 0x0600008A RID: 138 RVA: 0x000031B8 File Offset: 0x000021B8
		private void UpdateWatcherForSection(string sectionName, string configSource)
		{
			ConfigurationSourceWatcher configurationSourceWatcher;
			this.watchedSectionMapping.TryGetValue(sectionName, out configurationSourceWatcher);
			if (configurationSourceWatcher == null || configurationSourceWatcher.ConfigSource != configSource)
			{
				if (configurationSourceWatcher != null)
				{
					this.UnlinkWatcherForSection(configurationSourceWatcher, sectionName);
				}
				if (configSource != null)
				{
					this.SetWatcherForSection(sectionName, configSource);
				}
			}
		}

		// Token: 0x0600008B RID: 139 RVA: 0x000031FC File Offset: 0x000021FC
		private void UpdateWatchersForSections(IEnumerable<KeyValuePair<string, string>> sectionsChangingSource)
		{
			lock (this.lockMe)
			{
				foreach (KeyValuePair<string, string> keyValuePair in sectionsChangingSource)
				{
					this.UpdateWatcherForSection(keyValuePair.Key, keyValuePair.Value);
				}
			}
		}

		// Token: 0x04000014 RID: 20
		public const string NullConfigSource = "__null__";

		// Token: 0x04000015 RID: 21
		private ConfigurationSourceWatcher configFileWatcher;

		// Token: 0x04000016 RID: 22
		private readonly string configurationFilepath;

		// Token: 0x04000017 RID: 23
		private readonly EventHandlerList eventHandlers = new EventHandlerList();

		// Token: 0x04000018 RID: 24
		private readonly object eventHandlersLock = new object();

		// Token: 0x04000019 RID: 25
		private readonly object lockMe = new object();

		// Token: 0x0400001A RID: 26
		private readonly bool refresh = true;

		// Token: 0x0400001B RID: 27
		private readonly Dictionary<string, ConfigurationSourceWatcher> watchedConfigSourceMapping;

		// Token: 0x0400001C RID: 28
		private readonly Dictionary<string, ConfigurationSourceWatcher> watchedSectionMapping;
	}
}
