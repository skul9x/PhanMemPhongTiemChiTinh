using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability.Adm;
using Microsoft.Practices.EnterpriseLibrary.Data.Configuration.Manageability.Properties;
using Microsoft.Practices.EnterpriseLibrary.Data.Oracle.Configuration;

namespace Microsoft.Practices.EnterpriseLibrary.Data.Configuration.Manageability
{
	// Token: 0x0200000E RID: 14
	public class OracleConnectionSettingsManageabilityProvider : ConfigurationSectionManageabilityProviderBase<OracleConnectionSettings>
	{
		// Token: 0x06000047 RID: 71 RVA: 0x00002B7C File Offset: 0x00001B7C
		public OracleConnectionSettingsManageabilityProvider(IDictionary<Type, ConfigurationElementManageabilityProvider> subProviders) : base(subProviders)
		{
			OracleConnectionSettingsWmiMapper.RegisterWmiTypes();
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000048 RID: 72 RVA: 0x00002B8A File Offset: 0x00001B8A
		protected override string SectionCategoryName
		{
			get
			{
				return Resources.DatabaseCategoryName;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000049 RID: 73 RVA: 0x00002B91 File Offset: 0x00001B91
		protected override string SectionName
		{
			get
			{
				return "oracleConnectionSettings";
			}
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00002B98 File Offset: 0x00001B98
		protected override void AddAdministrativeTemplateDirectives(AdmContentBuilder contentBuilder, OracleConnectionSettings configurationSection, IConfigurationSource configurationSource, string sectionKey)
		{
			contentBuilder.StartCategory(Resources.OracleConnectionsCategoryName);
			foreach (OracleConnectionData oracleConnectionData in configurationSection.OracleConnectionsData)
			{
				string policyKey = sectionKey + "\\" + oracleConnectionData.Name;
				contentBuilder.StartPolicy(string.Format(CultureInfo.InvariantCulture, Resources.OracleConnectionPolicyNameTemplate, new object[]
				{
					oracleConnectionData.Name
				}), policyKey);
				contentBuilder.AddEditTextPart(Resources.OracleConnectionPackagesPartName, "packages", OracleConnectionSettingsManageabilityProvider.GenerateRulesString(oracleConnectionData.Packages), 1024, true);
				contentBuilder.EndPolicy();
			}
			contentBuilder.EndCategory();
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00002C50 File Offset: 0x00001C50
		private static string GenerateRulesString(IEnumerable<OraclePackageData> packages)
		{
			KeyValuePairEncoder keyValuePairEncoder = new KeyValuePairEncoder();
			foreach (OraclePackageData oraclePackageData in packages)
			{
				keyValuePairEncoder.AppendKeyValuePair(oraclePackageData.Name, oraclePackageData.Prefix);
			}
			return keyValuePairEncoder.GetEncodedKeyValuePairs();
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00002CB0 File Offset: 0x00001CB0
		protected override void GenerateWmiObjectsForConfigurationSection(OracleConnectionSettings configurationSection, ICollection<ConfigurationSetting> wmiSettings)
		{
			OracleConnectionSettingsWmiMapper.GenerateWmiObjects(configurationSection, wmiSettings);
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00002CBC File Offset: 0x00001CBC
		protected override void OverrideWithGroupPoliciesAndGenerateWmiObjectsForConfigurationElements(OracleConnectionSettings configurationSection, bool readGroupPolicies, IRegistryKey machineKey, IRegistryKey userKey, bool generateWmiObjects, ICollection<ConfigurationSetting> wmiSettings)
		{
			List<OracleConnectionData> list = new List<OracleConnectionData>();
			foreach (OracleConnectionData oracleConnectionData in configurationSection.OracleConnectionsData)
			{
				IRegistryKey registryKey = null;
				IRegistryKey registryKey2 = null;
				try
				{
					ConfigurationSectionManageabilityProvider.LoadRegistrySubKeys(oracleConnectionData.Name, machineKey, userKey, out registryKey, out registryKey2);
					if (!this.OverrideWithGroupPoliciesAndGenerateWmiObjectsForOracleConnection(oracleConnectionData, readGroupPolicies, registryKey, registryKey2, generateWmiObjects, wmiSettings))
					{
						list.Add(oracleConnectionData);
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
			foreach (OracleConnectionData oracleConnectionData2 in list)
			{
				configurationSection.OracleConnectionsData.Remove(oracleConnectionData2.Name);
			}
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00002DAC File Offset: 0x00001DAC
		private bool OverrideWithGroupPoliciesAndGenerateWmiObjectsForOracleConnection(OracleConnectionData connectionData, bool readGroupPolicies, IRegistryKey machineKey, IRegistryKey userKey, bool generateWmiObjects, ICollection<ConfigurationSetting> wmiSettings)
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
						string stringValue = registryKey.GetStringValue("packages");
						connectionData.Packages.Clear();
						Dictionary<string, string> dictionary = new Dictionary<string, string>();
						KeyValuePairParser.ExtractKeyValueEntries(stringValue, dictionary);
						foreach (KeyValuePair<string, string> keyValuePair in dictionary)
						{
							connectionData.Packages.Add(new OraclePackageData(keyValuePair.Key, keyValuePair.Value));
						}
					}
					catch (RegistryAccessException exception)
					{
						this.LogExceptionWhileOverriding(exception);
					}
				}
			}
			if (generateWmiObjects)
			{
				OracleConnectionSettingsWmiMapper.GenerateOracleConnectionSettingWmiObjects(connectionData, wmiSettings);
			}
			return true;
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00002E94 File Offset: 0x00001E94
		protected override void OverrideWithGroupPoliciesForConfigurationSection(OracleConnectionSettings configurationSection, IRegistryKey policyKey)
		{
		}

		// Token: 0x04000015 RID: 21
		public const string PackagesPropertyName = "packages";
	}
}
