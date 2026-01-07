using System;
using System.Configuration;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration
{
	// Token: 0x02000078 RID: 120
	public class NullConfigurationSource : IConfigurationSource
	{
		// Token: 0x0600031A RID: 794 RVA: 0x00008FA2 File Offset: 0x00007FA2
		public ConfigurationSection GetSection(string sectionName)
		{
			return null;
		}

		// Token: 0x0600031B RID: 795 RVA: 0x00008FA5 File Offset: 0x00007FA5
		public void Add(IConfigurationParameter saveParameter, string sectionName, ConfigurationSection configurationSection)
		{
		}

		// Token: 0x0600031C RID: 796 RVA: 0x00008FA7 File Offset: 0x00007FA7
		public void Remove(IConfigurationParameter removeParameter, string sectionName)
		{
		}

		// Token: 0x0600031D RID: 797 RVA: 0x00008FA9 File Offset: 0x00007FA9
		public void AddSectionChangeHandler(string sectionName, ConfigurationChangedEventHandler handler)
		{
		}

		// Token: 0x0600031E RID: 798 RVA: 0x00008FAB File Offset: 0x00007FAB
		public void RemoveSectionChangeHandler(string sectionName, ConfigurationChangedEventHandler handler)
		{
		}
	}
}
