using System;
using System.Collections.Generic;
using System.Configuration;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability.Adm
{
	// Token: 0x02000039 RID: 57
	public static class AdministrativeTemplateGenerator
	{
		// Token: 0x06000177 RID: 375 RVA: 0x000056C4 File Offset: 0x000046C4
		public static AdmContent GenerateAdministrativeTemplateContent(IConfigurationSource configurationSource, string applicationName, IDictionary<string, ConfigurationSectionManageabilityProvider> manageabilityProviders)
		{
			AdmContentBuilder admContentBuilder = new AdmContentBuilder();
			admContentBuilder.StartCategory(applicationName);
			foreach (KeyValuePair<string, ConfigurationSectionManageabilityProvider> keyValuePair in manageabilityProviders)
			{
				ConfigurationSection section = configurationSource.GetSection(keyValuePair.Key);
				if (section != null)
				{
					keyValuePair.Value.AddAdministrativeTemplateDirectives(admContentBuilder, section, configurationSource, applicationName);
				}
			}
			admContentBuilder.EndCategory();
			return admContentBuilder.GetContent();
		}
	}
}
