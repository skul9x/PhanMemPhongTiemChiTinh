using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability.Adm;
using Microsoft.Practices.EnterpriseLibrary.Data.Configuration.Manageability.Properties;
using Microsoft.Practices.EnterpriseLibrary.Data.Oracle;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;

namespace Microsoft.Practices.EnterpriseLibrary.Data.Configuration.Manageability
{
	// Token: 0x0200000B RID: 11
	public class DatabaseSettingsManageabilityProvider : ConfigurationSectionManageabilityProviderBase<DatabaseSettings>
	{
		// Token: 0x06000033 RID: 51 RVA: 0x000026D5 File Offset: 0x000016D5
		public DatabaseSettingsManageabilityProvider(IDictionary<Type, ConfigurationElementManageabilityProvider> subProviders) : base(subProviders)
		{
			DatabaseSettingsWmiMapper.RegisterWmiTypes();
		}

		// Token: 0x06000034 RID: 52 RVA: 0x000026E4 File Offset: 0x000016E4
		protected override void AddAdministrativeTemplateDirectives(AdmContentBuilder contentBuilder, DatabaseSettings configurationSection, IConfigurationSource configurationSource, string sectionKey)
		{
			contentBuilder.StartPolicy(Resources.DatabaseSettingsPolicyName, sectionKey);
			List<AdmDropDownListItem> list = new List<AdmDropDownListItem>();
			ConnectionStringsSection connectionStringsSection = (ConnectionStringsSection)configurationSource.GetSection("connectionStrings");
			if (connectionStringsSection != null)
			{
				foreach (object obj in connectionStringsSection.ConnectionStrings)
				{
					ConnectionStringSettings connectionStringSettings = (ConnectionStringSettings)obj;
					list.Add(new AdmDropDownListItem(connectionStringSettings.Name, connectionStringSettings.Name));
				}
			}
			contentBuilder.AddDropDownListPart(Resources.DatabaseSettingsDefaultDatabasePartName, "defaultDatabase", list, configurationSection.DefaultDatabase);
			contentBuilder.EndPolicy();
			if (configurationSection.ProviderMappings.Count > 0)
			{
				contentBuilder.StartCategory(Resources.ProviderMappingsCategoryName);
				foreach (DbProviderMapping dbProviderMapping in configurationSection.ProviderMappings)
				{
					contentBuilder.StartPolicy(string.Format(CultureInfo.InvariantCulture, Resources.ProviderMappingPolicyNameTemplate, new object[]
					{
						dbProviderMapping.Name
					}), sectionKey + "\\providerMappings\\" + dbProviderMapping.Name);
					contentBuilder.AddComboBoxPart(Resources.ProviderMappingDatabaseTypePartName, "databaseType", dbProviderMapping.DatabaseType.AssemblyQualifiedName, 255, false, DatabaseSettingsManageabilityProvider.DatabaseTypeNames);
					contentBuilder.EndPolicy();
				}
				contentBuilder.EndCategory();
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000035 RID: 53 RVA: 0x0000285C File Offset: 0x0000185C
		protected override string SectionCategoryName
		{
			get
			{
				return Resources.DatabaseCategoryName;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000036 RID: 54 RVA: 0x00002863 File Offset: 0x00001863
		protected override string SectionName
		{
			get
			{
				return "dataConfiguration";
			}
		}

		// Token: 0x06000037 RID: 55 RVA: 0x0000286C File Offset: 0x0000186C
		protected override void OverrideWithGroupPoliciesForConfigurationSection(DatabaseSettings configurationSection, IRegistryKey policyKey)
		{
			string stringValue = policyKey.GetStringValue("defaultDatabase");
			configurationSection.DefaultDatabase = stringValue;
		}

		// Token: 0x06000038 RID: 56 RVA: 0x0000288C File Offset: 0x0000188C
		protected override void GenerateWmiObjectsForConfigurationSection(DatabaseSettings configurationSection, ICollection<ConfigurationSetting> wmiSettings)
		{
			DatabaseSettingsWmiMapper.GenerateWmiObjects(configurationSection, wmiSettings);
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00002898 File Offset: 0x00001898
		protected override void OverrideWithGroupPoliciesAndGenerateWmiObjectsForConfigurationElements(DatabaseSettings configurationSection, bool readGroupPolicies, IRegistryKey machineKey, IRegistryKey userKey, bool generateWmiObjects, ICollection<ConfigurationSetting> wmiSettings)
		{
			List<DbProviderMapping> list = new List<DbProviderMapping>();
			IRegistryKey registryKey = null;
			IRegistryKey registryKey2 = null;
			try
			{
				ConfigurationSectionManageabilityProvider.LoadRegistrySubKeys("providerMappings", machineKey, userKey, out registryKey, out registryKey2);
				foreach (DbProviderMapping dbProviderMapping in configurationSection.ProviderMappings)
				{
					IRegistryKey registryKey3 = null;
					IRegistryKey registryKey4 = null;
					try
					{
						ConfigurationSectionManageabilityProvider.LoadRegistrySubKeys(dbProviderMapping.Name, registryKey, registryKey2, out registryKey3, out registryKey4);
						if (!this.OverrideWithGroupPoliciesAndGenerateWmiObjectsForDbProviderMapping(dbProviderMapping, readGroupPolicies, registryKey3, registryKey4, generateWmiObjects, wmiSettings))
						{
							list.Add(dbProviderMapping);
						}
					}
					finally
					{
						ConfigurationSectionManageabilityProvider.ReleaseRegistryKeys(new IRegistryKey[]
						{
							registryKey3,
							registryKey4
						});
					}
				}
			}
			finally
			{
				ConfigurationSectionManageabilityProvider.ReleaseRegistryKeys(new IRegistryKey[]
				{
					registryKey,
					registryKey2
				});
			}
			foreach (DbProviderMapping dbProviderMapping2 in list)
			{
				configurationSection.ProviderMappings.Remove(dbProviderMapping2.Name);
			}
		}

		// Token: 0x0600003A RID: 58 RVA: 0x000029CC File Offset: 0x000019CC
		private bool OverrideWithGroupPoliciesAndGenerateWmiObjectsForDbProviderMapping(DbProviderMapping providerMapping, bool readGroupPolicies, IRegistryKey machineKey, IRegistryKey userKey, bool generateWmiObjects, ICollection<ConfigurationSetting> wmiSettings)
		{
			if (readGroupPolicies)
			{
				IRegistryKey registryKey = machineKey ?? userKey;
				if (registryKey != null)
				{
					if (registryKey.IsPolicyKey && !registryKey.GetBoolValue("Available").Value)
					{
						return false;
					}
					try
					{
						Type typeValue = registryKey.GetTypeValue("databaseType");
						providerMapping.DatabaseType = typeValue;
					}
					catch (RegistryAccessException exception)
					{
						this.LogExceptionWhileOverriding(exception);
					}
				}
			}
			if (generateWmiObjects)
			{
				DatabaseSettingsWmiMapper.GenerateDbProviderMappingWmiObjects(providerMapping, wmiSettings);
			}
			return true;
		}

		// Token: 0x04000010 RID: 16
		public const string DefaultDatabasePropertyName = "defaultDatabase";

		// Token: 0x04000011 RID: 17
		public const string ProviderMappingsKeyName = "providerMappings";

		// Token: 0x04000012 RID: 18
		public const string DatabaseTypePropertyName = "databaseType";

		// Token: 0x04000013 RID: 19
		private static readonly string[] DatabaseTypeNames = new string[]
		{
			typeof(SqlDatabase).AssemblyQualifiedName,
			typeof(OracleDatabase).AssemblyQualifiedName,
			typeof(GenericDatabase).AssemblyQualifiedName
		};
	}
}
