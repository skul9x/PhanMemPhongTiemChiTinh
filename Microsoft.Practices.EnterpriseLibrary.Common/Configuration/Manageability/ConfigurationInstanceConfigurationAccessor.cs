using System;
using System.Collections.Generic;
using System.Configuration;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability
{
	// Token: 0x02000043 RID: 67
	public class ConfigurationInstanceConfigurationAccessor : IConfigurationAccessor
	{
		// Token: 0x060001A9 RID: 425 RVA: 0x00005EA4 File Offset: 0x00004EA4
		public ConfigurationInstanceConfigurationAccessor(Configuration configuration)
		{
			this.configuration = configuration;
			this.requestedSections = new Dictionary<string, bool>();
		}

		// Token: 0x060001AA RID: 426 RVA: 0x00005EC0 File Offset: 0x00004EC0
		public IEnumerable<string> GetRequestedSectionNames()
		{
			string[] array = new string[this.requestedSections.Keys.Count];
			this.requestedSections.Keys.CopyTo(array, 0);
			return array;
		}

		// Token: 0x060001AB RID: 427 RVA: 0x00005EF8 File Offset: 0x00004EF8
		public ConfigurationSection GetSection(string sectionName)
		{
			ConfigurationSection section = this.configuration.GetSection(sectionName);
			this.requestedSections[sectionName] = (section != null);
			return section;
		}

		// Token: 0x060001AC RID: 428 RVA: 0x00005F26 File Offset: 0x00004F26
		public void RemoveSection(string sectionName)
		{
			this.configuration.Sections.Remove(sectionName);
		}

		// Token: 0x0400008B RID: 139
		private readonly Configuration configuration;

		// Token: 0x0400008C RID: 140
		private readonly IDictionary<string, bool> requestedSections;
	}
}
