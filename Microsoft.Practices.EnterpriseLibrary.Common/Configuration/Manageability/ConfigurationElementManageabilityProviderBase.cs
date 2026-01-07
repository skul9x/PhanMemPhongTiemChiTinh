using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability.Adm;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability.Properties;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability
{
	// Token: 0x02000041 RID: 65
	public abstract class ConfigurationElementManageabilityProviderBase<T> : ConfigurationElementManageabilityProvider where T : NamedConfigurationElement
	{
		// Token: 0x0600019F RID: 415 RVA: 0x00005D58 File Offset: 0x00004D58
		public sealed override void AddAdministrativeTemplateDirectives(AdmContentBuilder contentBuilder, ConfigurationElement configurationObject, IConfigurationSource configurationSource, string parentKey)
		{
			T configurationObject2 = (T)((object)configurationObject);
			string elementPolicyKeyName = parentKey + "\\" + configurationObject2.Name;
			this.AddAdministrativeTemplateDirectives(contentBuilder, configurationObject2, configurationSource, elementPolicyKeyName);
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x00005D90 File Offset: 0x00004D90
		protected virtual void AddAdministrativeTemplateDirectives(AdmContentBuilder contentBuilder, T configurationObject, IConfigurationSource configurationSource, string elementPolicyKeyName)
		{
			contentBuilder.StartPolicy(string.Format(CultureInfo.InvariantCulture, this.ElementPolicyNameTemplate, new object[]
			{
				configurationObject.Name
			}), elementPolicyKeyName);
			this.AddElementAdministrativeTemplateParts(contentBuilder, configurationObject, configurationSource, elementPolicyKeyName);
			contentBuilder.EndPolicy();
		}

		// Token: 0x060001A1 RID: 417
		protected abstract void AddElementAdministrativeTemplateParts(AdmContentBuilder contentBuilder, T configurationObject, IConfigurationSource configurationSource, string elementPolicyKeyName);

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060001A2 RID: 418
		protected abstract string ElementPolicyNameTemplate { get; }

		// Token: 0x060001A3 RID: 419 RVA: 0x00005DE0 File Offset: 0x00004DE0
		public sealed override bool OverrideWithGroupPoliciesAndGenerateWmiObjects(ConfigurationElement configurationObject, bool readGroupPolicies, IRegistryKey machineKey, IRegistryKey userKey, bool generateWmiObjects, ICollection<ConfigurationSetting> wmiSettings)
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
			if (readGroupPolicies)
			{
				IRegistryKey registryKey = (machineKey != null) ? machineKey : userKey;
				if (registryKey != null)
				{
					if (registryKey.IsPolicyKey && !registryKey.GetBoolValue("Available").Value)
					{
						return false;
					}
					try
					{
						this.OverrideWithGroupPolicies(t, registryKey);
					}
					catch (Exception exception)
					{
						this.LogExceptionWhileOverriding(exception);
					}
				}
			}
			if (generateWmiObjects)
			{
				this.GenerateWmiObjects(t, wmiSettings);
			}
			return true;
		}

		// Token: 0x060001A4 RID: 420
		protected abstract void OverrideWithGroupPolicies(T configurationObject, IRegistryKey policyKey);

		// Token: 0x060001A5 RID: 421
		protected abstract void GenerateWmiObjects(T configurationObject, ICollection<ConfigurationSetting> wmiSettings);
	}
}
