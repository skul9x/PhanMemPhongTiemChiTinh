using System;
using System.Collections.Generic;
using System.Configuration;
using System.Security;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration
{
	// Token: 0x020000A1 RID: 161
	public class SystemConfigurationSourceImplementation : BaseFileConfigurationSourceImplementation
	{
		// Token: 0x060003B8 RID: 952 RVA: 0x0000A658 File Offset: 0x00009658
		public SystemConfigurationSourceImplementation() : base(SystemConfigurationSourceImplementation.SafeGetCurrentConfigurationFile())
		{
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x0000A665 File Offset: 0x00009665
		public SystemConfigurationSourceImplementation(bool refresh) : base(SystemConfigurationSourceImplementation.SafeGetCurrentConfigurationFile(), refresh)
		{
		}

		// Token: 0x060003BA RID: 954 RVA: 0x0000A674 File Offset: 0x00009674
		private static string SafeGetCurrentConfigurationFile()
		{
			string result;
			try
			{
				result = AppDomain.CurrentDomain.SetupInformation.ConfigurationFile;
			}
			catch (SecurityException)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060003BB RID: 955 RVA: 0x0000A6AC File Offset: 0x000096AC
		public override ConfigurationSection GetSection(string sectionName)
		{
			ConfigurationSection configurationSection = ConfigurationManager.GetSection(sectionName) as ConfigurationSection;
			base.SetConfigurationWatchers(sectionName, configurationSection);
			return configurationSection;
		}

		// Token: 0x060003BC RID: 956 RVA: 0x0000A6D0 File Offset: 0x000096D0
		protected override void RefreshAndValidateSections(IDictionary<string, string> localSectionsToRefresh, IDictionary<string, string> externalSectionsToRefresh, out ICollection<string> sectionsToNotify, out IDictionary<string, string> sectionsWithChangedConfigSource)
		{
			sectionsToNotify = new List<string>();
			sectionsWithChangedConfigSource = new Dictionary<string, string>();
			foreach (KeyValuePair<string, string> keyValuePair in localSectionsToRefresh)
			{
				ConfigurationManager.RefreshSection(keyValuePair.Key);
				ConfigurationSection configurationSection = ConfigurationManager.GetSection(keyValuePair.Key) as ConfigurationSection;
				string value = (configurationSection != null) ? configurationSection.SectionInformation.ConfigSource : "__null__";
				if (!keyValuePair.Value.Equals(value))
				{
					sectionsWithChangedConfigSource.Add(keyValuePair.Key, value);
				}
				sectionsToNotify.Add(keyValuePair.Key);
			}
			foreach (KeyValuePair<string, string> keyValuePair2 in externalSectionsToRefresh)
			{
				ConfigurationManager.RefreshSection(keyValuePair2.Key);
				ConfigurationSection configurationSection2 = ConfigurationManager.GetSection(keyValuePair2.Key) as ConfigurationSection;
				string value2 = (configurationSection2 != null) ? configurationSection2.SectionInformation.ConfigSource : "__null__";
				if (!keyValuePair2.Value.Equals(value2))
				{
					sectionsWithChangedConfigSource.Add(keyValuePair2.Key, value2);
					sectionsToNotify.Add(keyValuePair2.Key);
				}
			}
		}

		// Token: 0x060003BD RID: 957 RVA: 0x0000A824 File Offset: 0x00009824
		protected override void RefreshExternalSections(string[] sectionsToRefresh)
		{
			foreach (string sectionName in sectionsToRefresh)
			{
				ConfigurationManager.RefreshSection(sectionName);
			}
		}
	}
}
