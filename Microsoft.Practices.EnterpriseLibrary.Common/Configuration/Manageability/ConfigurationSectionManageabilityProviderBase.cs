using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability.Adm;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability.Properties;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability
{
	// Token: 0x02000046 RID: 70
	public abstract class ConfigurationSectionManageabilityProviderBase<T> : ConfigurationSectionManageabilityProvider where T : ConfigurationSection
	{
		// Token: 0x060001BD RID: 445 RVA: 0x00006206 File Offset: 0x00005206
		protected ConfigurationSectionManageabilityProviderBase(IDictionary<Type, ConfigurationElementManageabilityProvider> subProviders) : base(subProviders)
		{
		}

		// Token: 0x060001BE RID: 446 RVA: 0x00006210 File Offset: 0x00005210
		public sealed override void AddAdministrativeTemplateDirectives(AdmContentBuilder contentBuilder, ConfigurationSection configurationObject, IConfigurationSource configurationSource, string applicationName)
		{
			T configurationSection = (T)((object)configurationObject);
			string sectionKey = applicationName + "\\" + this.SectionName;
			contentBuilder.StartCategory(this.SectionCategoryName);
			this.AddAdministrativeTemplateDirectives(contentBuilder, configurationSection, configurationSource, sectionKey);
			contentBuilder.EndCategory();
		}

		// Token: 0x060001BF RID: 447
		protected abstract void AddAdministrativeTemplateDirectives(AdmContentBuilder contentBuilder, T configurationSection, IConfigurationSource configurationSource, string sectionKey);

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x060001C0 RID: 448
		protected abstract string SectionCategoryName { get; }

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x060001C1 RID: 449
		protected abstract string SectionName { get; }

		// Token: 0x060001C2 RID: 450 RVA: 0x00006254 File Offset: 0x00005254
		public sealed override bool OverrideWithGroupPoliciesAndGenerateWmiObjects(ConfigurationSection configurationObject, bool readGroupPolicies, IRegistryKey machineKey, IRegistryKey userKey, bool generateWmiObjects, ICollection<ConfigurationSetting> wmiSettings)
		{
			T t = configurationObject as T;
			if (t == null)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentUICulture, Resources.ConfigurationElementOfWrongType, new object[]
				{
					typeof(T).FullName,
					configurationObject.GetType().FullName
				}), "configurationObject");
			}
			if (!this.OverrideWithGroupPoliciesAndGenerateWmiObjectsForConfigurationSection(t, readGroupPolicies, machineKey, userKey, generateWmiObjects, wmiSettings))
			{
				return false;
			}
			this.OverrideWithGroupPoliciesAndGenerateWmiObjectsForConfigurationElements(t, readGroupPolicies, machineKey, userKey, generateWmiObjects, wmiSettings);
			return true;
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x000062DC File Offset: 0x000052DC
		private bool OverrideWithGroupPoliciesAndGenerateWmiObjectsForConfigurationSection(T configurationSection, bool readGroupPolicies, IRegistryKey machineKey, IRegistryKey userKey, bool generateWmiObjects, ICollection<ConfigurationSetting> wmiSettings)
		{
			if (readGroupPolicies)
			{
				IRegistryKey policyKey = ConfigurationSectionManageabilityProvider.GetPolicyKey(machineKey, userKey);
				if (policyKey != null)
				{
					if (!policyKey.GetBoolValue("Available").Value)
					{
						return false;
					}
					try
					{
						this.OverrideWithGroupPoliciesForConfigurationSection(configurationSection, policyKey);
					}
					catch (Exception exception)
					{
						this.LogExceptionWhileOverriding(exception);
					}
				}
			}
			if (generateWmiObjects)
			{
				this.GenerateWmiObjectsForConfigurationSection(configurationSection, wmiSettings);
			}
			return true;
		}

		// Token: 0x060001C4 RID: 452
		protected abstract void OverrideWithGroupPoliciesForConfigurationSection(T configurationSection, IRegistryKey policyKey);

		// Token: 0x060001C5 RID: 453
		protected abstract void GenerateWmiObjectsForConfigurationSection(T configurationSection, ICollection<ConfigurationSetting> wmiSettings);

		// Token: 0x060001C6 RID: 454
		protected abstract void OverrideWithGroupPoliciesAndGenerateWmiObjectsForConfigurationElements(T configurationSection, bool readGroupPolicies, IRegistryKey machineKey, IRegistryKey userKey, bool generateWmiObjects, ICollection<ConfigurationSetting> wmiSettings);
	}
}
