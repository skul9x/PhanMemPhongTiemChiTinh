using System;
using System.Collections.Generic;
using System.Configuration;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability.Configuration
{
	// Token: 0x02000049 RID: 73
	public class ConfigurationSectionManageabilityProviderData : NameTypeConfigurationElement
	{
		// Token: 0x060001CF RID: 463 RVA: 0x000063AF File Offset: 0x000053AF
		public ConfigurationSectionManageabilityProviderData()
		{
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x000063B7 File Offset: 0x000053B7
		public ConfigurationSectionManageabilityProviderData(string sectionName, Type providerType) : base(sectionName, providerType)
		{
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x060001D1 RID: 465 RVA: 0x000063C1 File Offset: 0x000053C1
		[ConfigurationProperty("manageabilityProviders")]
		public NamedElementCollection<ConfigurationElementManageabilityProviderData> ManageabilityProviders
		{
			get
			{
				return (NamedElementCollection<ConfigurationElementManageabilityProviderData>)base["manageabilityProviders"];
			}
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x000063D4 File Offset: 0x000053D4
		internal ConfigurationSectionManageabilityProvider CreateManageabilityProvider()
		{
			IDictionary<Type, ConfigurationElementManageabilityProvider> dictionary = new Dictionary<Type, ConfigurationElementManageabilityProvider>();
			foreach (ConfigurationElementManageabilityProviderData configurationElementManageabilityProviderData in this.ManageabilityProviders)
			{
				ConfigurationElementManageabilityProvider value = configurationElementManageabilityProviderData.CreateManageabilityProvider();
				dictionary.Add(configurationElementManageabilityProviderData.TargetType, value);
			}
			return (ConfigurationSectionManageabilityProvider)Activator.CreateInstance(base.Type, new object[]
			{
				dictionary
			});
		}

		// Token: 0x04000093 RID: 147
		private const string manageabilityProvidersCollectionPropertyName = "manageabilityProviders";
	}
}
