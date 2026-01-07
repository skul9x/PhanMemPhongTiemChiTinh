using System;
using System.Configuration;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration
{
	// Token: 0x02000029 RID: 41
	public interface IProtectedConfigurationSource
	{
		// Token: 0x060000F2 RID: 242
		void Add(IConfigurationParameter saveParameter, string sectionName, ConfigurationSection configurationSection, string protectionProviderName);
	}
}
