using System;
using System.Configuration;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration
{
	// Token: 0x02000025 RID: 37
	public interface IConfigurationSource
	{
		// Token: 0x060000E2 RID: 226
		ConfigurationSection GetSection(string sectionName);

		// Token: 0x060000E3 RID: 227
		void Add(IConfigurationParameter saveParameter, string sectionName, ConfigurationSection configurationSection);

		// Token: 0x060000E4 RID: 228
		void Remove(IConfigurationParameter removeParameter, string sectionName);

		// Token: 0x060000E5 RID: 229
		void AddSectionChangeHandler(string sectionName, ConfigurationChangedEventHandler handler);

		// Token: 0x060000E6 RID: 230
		void RemoveSectionChangeHandler(string sectionName, ConfigurationChangedEventHandler handler);
	}
}
