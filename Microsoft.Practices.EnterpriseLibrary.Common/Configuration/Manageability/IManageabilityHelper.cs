using System;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability
{
	// Token: 0x02000051 RID: 81
	public interface IManageabilityHelper
	{
		// Token: 0x14000004 RID: 4
		// (add) Token: 0x060001FE RID: 510
		// (remove) Token: 0x060001FF RID: 511
		event EventHandler<ConfigurationSettingChangedEventArgs> ConfigurationSettingChanged;

		// Token: 0x06000200 RID: 512
		void UpdateConfigurationManageability(IConfigurationAccessor configurationAccessor);

		// Token: 0x06000201 RID: 513
		void UpdateConfigurationSectionManageability(IConfigurationAccessor configurationAccessor, string sectionName);
	}
}
