using System;
using System.Collections.Generic;
using System.Configuration;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability.Adm;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability
{
	// Token: 0x02000044 RID: 68
	public abstract class ConfigurationSectionManageabilityProvider
	{
		// Token: 0x060001AD RID: 429 RVA: 0x00005F39 File Offset: 0x00004F39
		protected ConfigurationSectionManageabilityProvider(IDictionary<Type, ConfigurationElementManageabilityProvider> providers)
		{
			this.providers = providers;
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060001AE RID: 430 RVA: 0x00005F48 File Offset: 0x00004F48
		public IDictionary<Type, ConfigurationElementManageabilityProvider> Providers
		{
			get
			{
				return this.providers;
			}
		}

		// Token: 0x060001AF RID: 431
		public abstract void AddAdministrativeTemplateDirectives(AdmContentBuilder contentBuilder, ConfigurationSection configurationObject, IConfigurationSource configurationSource, string applicationName);

		// Token: 0x060001B0 RID: 432 RVA: 0x00005F50 File Offset: 0x00004F50
		protected static void AddAdministrativeTemplateDirectivesForElement<T>(AdmContentBuilder contentBuilder, T element, ConfigurationElementManageabilityProvider subProvider, IConfigurationSource configurationSource, string parentKey) where T : NamedConfigurationElement, new()
		{
			subProvider.AddAdministrativeTemplateDirectives(contentBuilder, element, configurationSource, parentKey);
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x00005F64 File Offset: 0x00004F64
		protected void AddElementsPolicies<T>(AdmContentBuilder contentBuilder, NamedElementCollection<T> elements, IConfigurationSource configurationSource, string parentKey, string categoryName) where T : NamedConfigurationElement, new()
		{
			contentBuilder.StartCategory(categoryName);
			foreach (T element in elements)
			{
				ConfigurationElementManageabilityProvider subProvider = this.GetSubProvider(element.GetType());
				if (subProvider != null)
				{
					ConfigurationSectionManageabilityProvider.AddAdministrativeTemplateDirectivesForElement<T>(contentBuilder, element, subProvider, configurationSource, parentKey);
				}
			}
			contentBuilder.EndCategory();
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x00005FD8 File Offset: 0x00004FD8
		protected static IRegistryKey GetPolicyKey(IRegistryKey machineKey, IRegistryKey userKey)
		{
			if (machineKey != null && machineKey.IsPolicyKey)
			{
				return machineKey;
			}
			if (userKey != null && userKey.IsPolicyKey)
			{
				return userKey;
			}
			return null;
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x00005FF5 File Offset: 0x00004FF5
		protected ConfigurationElementManageabilityProvider GetSubProvider(Type configurationObjectType)
		{
			if (this.providers.ContainsKey(configurationObjectType))
			{
				return this.providers[configurationObjectType];
			}
			return null;
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x00006013 File Offset: 0x00005013
		protected static void LoadRegistrySubKeys(string subKeyName, IRegistryKey machineKey, IRegistryKey userKey, out IRegistryKey machineSubKey, out IRegistryKey userSubKey)
		{
			machineSubKey = ((machineKey != null) ? machineKey.OpenSubKey(subKeyName) : null);
			userSubKey = ((userKey != null) ? userKey.OpenSubKey(subKeyName) : null);
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x00006034 File Offset: 0x00005034
		protected virtual void LogExceptionWhileOverriding(Exception exception)
		{
			ManageabilityExtensionsLogger.LogExceptionWhileOverriding(exception);
		}

		// Token: 0x060001B6 RID: 438
		public abstract bool OverrideWithGroupPoliciesAndGenerateWmiObjects(ConfigurationSection configurationObject, bool readGroupPolicies, IRegistryKey machineKey, IRegistryKey userKey, bool generateWmiObjects, ICollection<ConfigurationSetting> wmiSettings);

		// Token: 0x060001B7 RID: 439 RVA: 0x0000603C File Offset: 0x0000503C
		protected static bool OverrideWithGroupPoliciesAndGenerateWmiObjectsForElement<T>(T element, ConfigurationElementManageabilityProvider subProvider, bool readGroupPolicies, IRegistryKey machineKey, IRegistryKey userKey, bool generateWmiObjects, ICollection<ConfigurationSetting> wmiSettings) where T : NamedConfigurationElement, new()
		{
			return subProvider.OverrideWithGroupPoliciesAndGenerateWmiObjects(element, readGroupPolicies, machineKey, userKey, generateWmiObjects, wmiSettings);
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x00006054 File Offset: 0x00005054
		protected void OverrideWithGroupPoliciesAndGenerateWmiObjectsForElementCollection<T>(NamedElementCollection<T> elements, string keyName, bool readGroupPolicies, IRegistryKey machineKey, IRegistryKey userKey, bool generateWmiObjects, ICollection<ConfigurationSetting> wmiSettings) where T : NamedConfigurationElement, new()
		{
			List<T> list = new List<T>();
			IRegistryKey registryKey = null;
			IRegistryKey registryKey2 = null;
			try
			{
				ConfigurationSectionManageabilityProvider.LoadRegistrySubKeys(keyName, machineKey, userKey, out registryKey, out registryKey2);
				foreach (T t in elements)
				{
					IRegistryKey registryKey3 = null;
					IRegistryKey registryKey4 = null;
					try
					{
						ConfigurationSectionManageabilityProvider.LoadRegistrySubKeys(t.Name, registryKey, registryKey2, out registryKey3, out registryKey4);
						ConfigurationElementManageabilityProvider subProvider = this.GetSubProvider(t.GetType());
						if (subProvider != null && !ConfigurationSectionManageabilityProvider.OverrideWithGroupPoliciesAndGenerateWmiObjectsForElement<T>(t, subProvider, readGroupPolicies, registryKey3, registryKey4, generateWmiObjects, wmiSettings))
						{
							list.Add(t);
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
			foreach (T t2 in list)
			{
				elements.Remove(t2.Name);
			}
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x000061A0 File Offset: 0x000051A0
		protected static void ReleaseRegistryKeys(params IRegistryKey[] keys)
		{
			foreach (IRegistryKey registryKey in keys)
			{
				if (registryKey != null)
				{
					try
					{
						registryKey.Close();
					}
					catch (Exception)
					{
					}
				}
			}
		}

		// Token: 0x0400008D RID: 141
		public const string PolicyValueName = "Available";

		// Token: 0x0400008E RID: 142
		private readonly IDictionary<Type, ConfigurationElementManageabilityProvider> providers;
	}
}
