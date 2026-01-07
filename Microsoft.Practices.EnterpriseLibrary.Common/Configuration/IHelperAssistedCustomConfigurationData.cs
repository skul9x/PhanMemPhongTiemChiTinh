using System;
using System.Configuration;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration
{
	// Token: 0x0200002F RID: 47
	public interface IHelperAssistedCustomConfigurationData<T> : ICustomProviderData where T : NameTypeConfigurationElement, IHelperAssistedCustomConfigurationData<T>
	{
		// Token: 0x17000061 RID: 97
		// (get) Token: 0x0600011D RID: 285
		CustomProviderDataHelper<T> Helper { get; }

		// Token: 0x0600011E RID: 286
		object BaseGetPropertyValue(ConfigurationProperty property);

		// Token: 0x0600011F RID: 287
		bool BaseIsModified();

		// Token: 0x06000120 RID: 288
		void BaseReset(ConfigurationElement parentElement);

		// Token: 0x06000121 RID: 289
		void BaseSetPropertyValue(ConfigurationProperty property, object value);

		// Token: 0x06000122 RID: 290
		void BaseUnmerge(ConfigurationElement sourceElement, ConfigurationElement parentElement, ConfigurationSaveMode saveMode);
	}
}
