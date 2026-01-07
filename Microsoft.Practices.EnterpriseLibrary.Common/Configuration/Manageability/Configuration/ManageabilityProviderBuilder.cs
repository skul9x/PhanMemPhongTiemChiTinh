using System;
using System.Collections.Generic;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability.Configuration
{
	// Token: 0x0200006A RID: 106
	public class ManageabilityProviderBuilder
	{
		// Token: 0x060002B7 RID: 695 RVA: 0x0000826F File Offset: 0x0000726F
		public ConfigurationElementManageabilityProvider CreateConfigurationElementManageabilityProvider(ConfigurationElementManageabilityProviderData manageabilityProviderData)
		{
			return (ConfigurationElementManageabilityProvider)Activator.CreateInstance(manageabilityProviderData.Type);
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x00008284 File Offset: 0x00007284
		public ConfigurationSectionManageabilityProvider CreateConfigurationSectionManageabilityProvider(ConfigurationSectionManageabilityProviderData manageabilityProviderData)
		{
			IDictionary<Type, ConfigurationElementManageabilityProvider> dictionary = new Dictionary<Type, ConfigurationElementManageabilityProvider>();
			foreach (ConfigurationElementManageabilityProviderData configurationElementManageabilityProviderData in manageabilityProviderData.ManageabilityProviders)
			{
				ConfigurationElementManageabilityProvider value = this.CreateConfigurationElementManageabilityProvider(configurationElementManageabilityProviderData);
				dictionary.Add(configurationElementManageabilityProviderData.TargetType, value);
			}
			return (ConfigurationSectionManageabilityProvider)Activator.CreateInstance(manageabilityProviderData.Type, new object[]
			{
				dictionary
			});
		}
	}
}
