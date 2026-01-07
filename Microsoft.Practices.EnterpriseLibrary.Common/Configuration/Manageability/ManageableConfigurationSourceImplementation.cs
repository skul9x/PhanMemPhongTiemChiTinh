using System;
using System.Collections.Generic;
using System.Configuration;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability
{
	// Token: 0x02000061 RID: 97
	public class ManageableConfigurationSourceImplementation : IDisposable
	{
		// Token: 0x0600024C RID: 588 RVA: 0x0000744F File Offset: 0x0000644F
		public ManageableConfigurationSourceImplementation(string configurationFilePath, bool refresh, IDictionary<string, ConfigurationSectionManageabilityProvider> manageabilityProviders, bool readGroupPolicies, bool generateWmiObjects, string applicationName) : this(configurationFilePath, new ManageabilityHelper(manageabilityProviders, readGroupPolicies, generateWmiObjects, applicationName), new GroupPolicyWatcher(), new ConfigurationChangeWatcherCoordinator(configurationFilePath, refresh), new ConfigurationChangeNotificationCoordinator())
		{
		}

		// Token: 0x0600024D RID: 589 RVA: 0x00007478 File Offset: 0x00006478
		public ManageableConfigurationSourceImplementation(string configurationFilePath, IManageabilityHelper manageabilityHelper, IGroupPolicyWatcher groupPolicyWatcher, ConfigurationChangeWatcherCoordinator watcherCoordinator, ConfigurationChangeNotificationCoordinator notificationCoordinator)
		{
			this.fileMap = new ExeConfigurationFileMap();
			this.fileMap.ExeConfigFilename = configurationFilePath;
			this.notificationCoordinator = notificationCoordinator;
			this.AttachManageabilityHelper(manageabilityHelper);
			this.AttachGroupPolicyWatcher(groupPolicyWatcher);
			this.AttachWatcherCoordinator(watcherCoordinator);
			this.InitializeConfiguration();
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x0600024E RID: 590 RVA: 0x000074D1 File Offset: 0x000064D1
		public IManageabilityHelper ManageabilityHelper
		{
			get
			{
				return this.manageabilityHelper;
			}
		}

		// Token: 0x0600024F RID: 591 RVA: 0x000074D9 File Offset: 0x000064D9
		public void AddSectionChangeHandler(string sectionName, ConfigurationChangedEventHandler handler)
		{
			this.notificationCoordinator.AddSectionChangeHandler(sectionName, handler);
		}

		// Token: 0x06000250 RID: 592 RVA: 0x000074E8 File Offset: 0x000064E8
		private void AttachGroupPolicyWatcher(IGroupPolicyWatcher groupPolicyWatcher)
		{
			this.groupPolicyWatcher = groupPolicyWatcher;
			this.groupPolicyWatcher.GroupPolicyUpdated += this.OnGroupPolicyUpdated;
			this.groupPolicyWatcher.StartWatching();
		}

		// Token: 0x06000251 RID: 593 RVA: 0x00007513 File Offset: 0x00006513
		private void AttachManageabilityHelper(IManageabilityHelper manageabilityHelper)
		{
			this.manageabilityHelper = manageabilityHelper;
			this.manageabilityHelper.ConfigurationSettingChanged += this.OnConfigurationSettingChanged;
		}

		// Token: 0x06000252 RID: 594 RVA: 0x00007533 File Offset: 0x00006533
		private void AttachWatcherCoordinator(ConfigurationChangeWatcherCoordinator watcherCoordinator)
		{
			this.watcherCoordinator = watcherCoordinator;
			this.watcherCoordinator.ConfigurationChanged += this.OnConfigurationChanged;
		}

		// Token: 0x06000253 RID: 595 RVA: 0x00007553 File Offset: 0x00006553
		public void Dispose()
		{
			this.groupPolicyWatcher.Dispose();
			this.watcherCoordinator.Dispose();
		}

		// Token: 0x06000254 RID: 596 RVA: 0x0000756C File Offset: 0x0000656C
		public ConfigurationSection GetSection(string sectionName)
		{
			ConfigurationSection section = this.currentConfigurationAccessor.GetSection(sectionName);
			if (section != null)
			{
				lock (this.configurationUpdateLock)
				{
					this.watcherCoordinator.SetWatcherForConfigSource(section.SectionInformation.ConfigSource);
				}
			}
			return section;
		}

		// Token: 0x06000255 RID: 597 RVA: 0x000075C8 File Offset: 0x000065C8
		private void InitializeConfiguration()
		{
			this.currentConfigurationAccessor = new ConfigurationInstanceConfigurationAccessor(ConfigurationManager.OpenMappedExeConfiguration(this.fileMap, ConfigurationUserLevel.None));
			this.manageabilityHelper.UpdateConfigurationManageability(this.currentConfigurationAccessor);
			foreach (string sectionName in this.currentConfigurationAccessor.GetRequestedSectionNames())
			{
				ConfigurationSection section = this.currentConfigurationAccessor.GetSection(sectionName);
				if (section != null)
				{
					this.watcherCoordinator.SetWatcherForConfigSource(section.SectionInformation.ConfigSource);
				}
			}
		}

		// Token: 0x06000256 RID: 598 RVA: 0x00007664 File Offset: 0x00006664
		private void OnConfigurationChanged(object sender, ConfigurationChangedEventArgs e)
		{
			this.UpdateConfiguration(e.SectionName);
		}

		// Token: 0x06000257 RID: 599 RVA: 0x00007672 File Offset: 0x00006672
		private void OnConfigurationSettingChanged(object sender, ConfigurationSettingChangedEventArgs e)
		{
			this.UpdateConfigurationSection(e.SectionName);
		}

		// Token: 0x06000258 RID: 600 RVA: 0x00007680 File Offset: 0x00006680
		private void OnGroupPolicyUpdated(bool machine)
		{
			this.UpdateConfiguration("");
		}

		// Token: 0x06000259 RID: 601 RVA: 0x0000768D File Offset: 0x0000668D
		public void RemoveSectionChangeHandler(string sectionName, ConfigurationChangedEventHandler handler)
		{
			this.notificationCoordinator.RemoveSectionChangeHandler(sectionName, handler);
		}

		// Token: 0x0600025A RID: 602 RVA: 0x0000769C File Offset: 0x0000669C
		private void UpdateConfiguration(string configSource)
		{
			lock (this.configurationUpdateLock)
			{
				ConfigurationInstanceConfigurationAccessor configurationInstanceConfigurationAccessor = new ConfigurationInstanceConfigurationAccessor(ConfigurationManager.OpenMappedExeConfiguration(this.fileMap, ConfigurationUserLevel.None));
				this.manageabilityHelper.UpdateConfigurationManageability(configurationInstanceConfigurationAccessor);
				List<string> list = new List<string>();
				bool flag = "".Equals(configSource);
				foreach (string text in this.currentConfigurationAccessor.GetRequestedSectionNames())
				{
					ConfigurationSection section = this.currentConfigurationAccessor.GetSection(text);
					ConfigurationSection section2 = configurationInstanceConfigurationAccessor.GetSection(text);
					if (section != null || section2 != null)
					{
						this.UpdateWatchers(section, section2);
						if (flag || section2 == null || configSource.Equals(section2.SectionInformation.ConfigSource) || section == null || configSource.Equals(section.SectionInformation.ConfigSource))
						{
							list.Add(text);
						}
					}
				}
				this.currentConfigurationAccessor = configurationInstanceConfigurationAccessor;
				this.notificationCoordinator.NotifyUpdatedSections(list);
			}
		}

		// Token: 0x0600025B RID: 603 RVA: 0x000077B8 File Offset: 0x000067B8
		private void UpdateConfigurationSection(string sectionName)
		{
			lock (this.configurationUpdateLock)
			{
				this.manageabilityHelper.UpdateConfigurationSectionManageability(this.currentConfigurationAccessor, sectionName);
				this.notificationCoordinator.NotifyUpdatedSections(new string[]
				{
					sectionName
				});
			}
		}

		// Token: 0x0600025C RID: 604 RVA: 0x00007814 File Offset: 0x00006814
		private void UpdateWatchers(ConfigurationSection currentSection, ConfigurationSection updatedSection)
		{
			if (currentSection != null)
			{
				if ((updatedSection == null || !currentSection.SectionInformation.ConfigSource.Equals(updatedSection.SectionInformation.ConfigSource)) && !"".Equals(currentSection.SectionInformation.ConfigSource))
				{
					this.watcherCoordinator.RemoveWatcherForConfigSource(currentSection.SectionInformation.ConfigSource);
				}
				if (updatedSection != null)
				{
					this.watcherCoordinator.SetWatcherForConfigSource(updatedSection.SectionInformation.ConfigSource);
					return;
				}
			}
			else
			{
				this.watcherCoordinator.SetWatcherForConfigSource(updatedSection.SectionInformation.ConfigSource);
			}
		}

		// Token: 0x040000BA RID: 186
		private readonly object configurationUpdateLock = new object();

		// Token: 0x040000BB RID: 187
		private IConfigurationAccessor currentConfigurationAccessor;

		// Token: 0x040000BC RID: 188
		private readonly ExeConfigurationFileMap fileMap;

		// Token: 0x040000BD RID: 189
		private IGroupPolicyWatcher groupPolicyWatcher;

		// Token: 0x040000BE RID: 190
		private IManageabilityHelper manageabilityHelper;

		// Token: 0x040000BF RID: 191
		private readonly ConfigurationChangeNotificationCoordinator notificationCoordinator;

		// Token: 0x040000C0 RID: 192
		private ConfigurationChangeWatcherCoordinator watcherCoordinator;
	}
}
