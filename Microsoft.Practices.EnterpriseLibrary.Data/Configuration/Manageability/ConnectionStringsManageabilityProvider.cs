using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability.Adm;
using Microsoft.Practices.EnterpriseLibrary.Data.Configuration.Manageability.Properties;

namespace Microsoft.Practices.EnterpriseLibrary.Data.Configuration.Manageability
{
	// Token: 0x02000008 RID: 8
	public class ConnectionStringsManageabilityProvider : ConfigurationSectionManageabilityProviderBase<ConnectionStringsSection>
	{
		// Token: 0x06000021 RID: 33 RVA: 0x00002372 File Offset: 0x00001372
		public ConnectionStringsManageabilityProvider(IDictionary<Type, ConfigurationElementManageabilityProvider> subProviders) : base(subProviders)
		{
			ConnectionStringsWmiMapper.RegisterWmiTypes();
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002380 File Offset: 0x00001380
		protected override void AddAdministrativeTemplateDirectives(AdmContentBuilder contentBuilder, ConnectionStringsSection configurationSection, IConfigurationSource configurationSource, string sectionKey)
		{
			contentBuilder.StartCategory(Resources.ConnectionStringsCategoryName);
			foreach (object obj in configurationSection.ConnectionStrings)
			{
				ConnectionStringSettings connectionStringSettings = (ConnectionStringSettings)obj;
				contentBuilder.StartPolicy(string.Format(CultureInfo.InvariantCulture, Resources.ConnectionStringPolicyNameTemplate, new object[]
				{
					connectionStringSettings.Name
				}), sectionKey + "\\" + connectionStringSettings.Name);
				contentBuilder.AddEditTextPart(Resources.ConnectionStringConnectionStringPartName, "connectionString", connectionStringSettings.ConnectionString, 500, true);
				contentBuilder.AddComboBoxPart(Resources.ConnectionStringProviderNamePartName, "providerName", connectionStringSettings.ProviderName, 255, true, new string[]
				{
					"System.Data.SqlClient",
					"System.Data.OracleClient"
				});
				contentBuilder.EndPolicy();
			}
			contentBuilder.EndCategory();
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000023 RID: 35 RVA: 0x0000247C File Offset: 0x0000147C
		protected override string SectionCategoryName
		{
			get
			{
				return Resources.DatabaseCategoryName;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000024 RID: 36 RVA: 0x00002483 File Offset: 0x00001483
		protected override string SectionName
		{
			get
			{
				return "connectionStrings";
			}
		}

		// Token: 0x06000025 RID: 37 RVA: 0x0000248A File Offset: 0x0000148A
		protected override void OverrideWithGroupPoliciesForConfigurationSection(ConnectionStringsSection configurationSection, IRegistryKey policyKey)
		{
		}

		// Token: 0x06000026 RID: 38 RVA: 0x0000248C File Offset: 0x0000148C
		protected override void GenerateWmiObjectsForConfigurationSection(ConnectionStringsSection configurationSection, ICollection<ConfigurationSetting> wmiSettings)
		{
			ConnectionStringsWmiMapper.GenerateWmiObjects(configurationSection, wmiSettings);
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002498 File Offset: 0x00001498
		protected override void OverrideWithGroupPoliciesAndGenerateWmiObjectsForConfigurationElements(ConnectionStringsSection configurationSection, bool readGroupPolicies, IRegistryKey machineKey, IRegistryKey userKey, bool generateWmiObjects, ICollection<ConfigurationSetting> wmiSettings)
		{
			List<ConnectionStringSettings> list = new List<ConnectionStringSettings>();
			foreach (object obj in configurationSection.ConnectionStrings)
			{
				ConnectionStringSettings connectionStringSettings = (ConnectionStringSettings)obj;
				IRegistryKey registryKey = null;
				IRegistryKey registryKey2 = null;
				try
				{
					ConfigurationSectionManageabilityProvider.LoadRegistrySubKeys(connectionStringSettings.Name, machineKey, userKey, out registryKey, out registryKey2);
					if (!this.OverrideWithGroupPoliciesAndGenerateWmiObjectsForConnectionString(connectionStringSettings, readGroupPolicies, registryKey, registryKey2, generateWmiObjects, wmiSettings))
					{
						list.Add(connectionStringSettings);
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
			}
			foreach (ConnectionStringSettings settings in list)
			{
				configurationSection.ConnectionStrings.Remove(settings);
			}
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002594 File Offset: 0x00001594
		private bool OverrideWithGroupPoliciesAndGenerateWmiObjectsForConnectionString(ConnectionStringSettings connectionString, bool readGroupPolicies, IRegistryKey machineKey, IRegistryKey userKey, bool generateWmiObjects, ICollection<ConfigurationSetting> wmiSettings)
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
						string stringValue = registryKey.GetStringValue("connectionString");
						string stringValue2 = registryKey.GetStringValue("providerName");
						connectionString.ConnectionString = stringValue;
						connectionString.ProviderName = stringValue2;
					}
					catch (RegistryAccessException exception)
					{
						this.LogExceptionWhileOverriding(exception);
					}
				}
			}
			if (generateWmiObjects)
			{
				ConnectionStringsWmiMapper.GenerateConnectionStringWmiObjects(connectionString, wmiSettings);
			}
			return true;
		}

		// Token: 0x0400000D RID: 13
		public const string ConnectionStringPropertyName = "connectionString";

		// Token: 0x0400000E RID: 14
		public const string ProviderNamePropertyName = "providerName";
	}
}
