using System;
using System.Collections.Generic;
using System.Configuration;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability.Adm;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability
{
	// Token: 0x0200003F RID: 63
	public abstract class ConfigurationElementManageabilityProvider
	{
		// Token: 0x06000197 RID: 407
		public abstract void AddAdministrativeTemplateDirectives(AdmContentBuilder contentBuilder, ConfigurationElement configurationObject, IConfigurationSource configurationSource, string parentKey);

		// Token: 0x06000198 RID: 408
		public abstract bool OverrideWithGroupPoliciesAndGenerateWmiObjects(ConfigurationElement configurationObject, bool readGroupPolicies, IRegistryKey machineKey, IRegistryKey userKey, bool generateWmiObjects, ICollection<ConfigurationSetting> wmiSettings);

		// Token: 0x06000199 RID: 409 RVA: 0x00005D10 File Offset: 0x00004D10
		protected virtual void LogExceptionWhileOverriding(Exception exception)
		{
			ManageabilityExtensionsLogger.LogExceptionWhileOverriding(exception);
		}

		// Token: 0x04000087 RID: 135
		public const string PolicyValueName = "Available";
	}
}
