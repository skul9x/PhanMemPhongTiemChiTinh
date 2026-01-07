using System;
using System.Collections.Generic;
using System.Configuration;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration
{
	// Token: 0x0200002C RID: 44
	public class FileConfigurationSourceImplementation : BaseFileConfigurationSourceImplementation
	{
		// Token: 0x0600010E RID: 270 RVA: 0x000043EA File Offset: 0x000033EA
		public FileConfigurationSourceImplementation(string configurationFilepath) : this(configurationFilepath, true)
		{
		}

		// Token: 0x0600010F RID: 271 RVA: 0x000043F4 File Offset: 0x000033F4
		public FileConfigurationSourceImplementation(string configurationFilepath, bool refresh) : base(configurationFilepath, refresh)
		{
			this.configurationFilepath = configurationFilepath;
			this.fileMap = new ExeConfigurationFileMap();
			this.fileMap.ExeConfigFilename = configurationFilepath;
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00004428 File Offset: 0x00003428
		public override ConfigurationSection GetSection(string sectionName)
		{
			Configuration configuration = this.GetConfiguration();
			ConfigurationSection section = configuration.GetSection(sectionName);
			base.SetConfigurationWatchers(sectionName, section);
			return section;
		}

		// Token: 0x06000111 RID: 273 RVA: 0x00004450 File Offset: 0x00003450
		protected override void RefreshAndValidateSections(IDictionary<string, string> localSectionsToRefresh, IDictionary<string, string> externalSectionsToRefresh, out ICollection<string> sectionsToNotify, out IDictionary<string, string> sectionsWithChangedConfigSource)
		{
			this.UpdateCache();
			sectionsToNotify = new List<string>();
			sectionsWithChangedConfigSource = new Dictionary<string, string>();
			foreach (KeyValuePair<string, string> keyValuePair in localSectionsToRefresh)
			{
				ConfigurationSection section = this.cachedConfiguration.GetSection(keyValuePair.Key);
				string value = (section != null) ? section.SectionInformation.ConfigSource : "__null__";
				if (!keyValuePair.Value.Equals(value))
				{
					sectionsWithChangedConfigSource.Add(keyValuePair.Key, value);
				}
				sectionsToNotify.Add(keyValuePair.Key);
			}
			foreach (KeyValuePair<string, string> keyValuePair2 in externalSectionsToRefresh)
			{
				ConfigurationSection section2 = this.cachedConfiguration.GetSection(keyValuePair2.Key);
				string value2 = (section2 != null) ? section2.SectionInformation.ConfigSource : "__null__";
				if (!keyValuePair2.Value.Equals(value2))
				{
					sectionsWithChangedConfigSource.Add(keyValuePair2.Key, value2);
					sectionsToNotify.Add(keyValuePair2.Key);
				}
			}
		}

		// Token: 0x06000112 RID: 274 RVA: 0x00004594 File Offset: 0x00003594
		protected override void RefreshExternalSections(string[] sectionsToRefresh)
		{
			this.UpdateCache();
		}

		// Token: 0x06000113 RID: 275 RVA: 0x0000459C File Offset: 0x0000359C
		private Configuration GetConfiguration()
		{
			if (this.cachedConfiguration == null)
			{
				lock (this.cachedConfigurationLock)
				{
					if (this.cachedConfiguration == null)
					{
						this.cachedConfiguration = ConfigurationManager.OpenMappedExeConfiguration(this.fileMap, ConfigurationUserLevel.None);
					}
				}
			}
			return this.cachedConfiguration;
		}

		// Token: 0x06000114 RID: 276 RVA: 0x000045F8 File Offset: 0x000035F8
		internal void UpdateCache()
		{
			Configuration configuration = ConfigurationManager.OpenMappedExeConfiguration(this.fileMap, ConfigurationUserLevel.None);
			lock (this.cachedConfigurationLock)
			{
				this.cachedConfiguration = configuration;
			}
		}

		// Token: 0x04000039 RID: 57
		private string configurationFilepath;

		// Token: 0x0400003A RID: 58
		private ExeConfigurationFileMap fileMap;

		// Token: 0x0400003B RID: 59
		private Configuration cachedConfiguration;

		// Token: 0x0400003C RID: 60
		private object cachedConfigurationLock = new object();
	}
}
