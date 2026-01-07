using System;
using System.Configuration;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration
{
	// Token: 0x0200001C RID: 28
	public class ConfigurationSourceSection : SerializableConfigurationSection
	{
		// Token: 0x060000B4 RID: 180 RVA: 0x00003586 File Offset: 0x00002586
		public static ConfigurationSourceSection GetConfigurationSourceSection()
		{
			return (ConfigurationSourceSection)ConfigurationManager.GetSection("enterpriseLibrary.ConfigurationSource");
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060000B5 RID: 181 RVA: 0x00003597 File Offset: 0x00002597
		// (set) Token: 0x060000B6 RID: 182 RVA: 0x000035A9 File Offset: 0x000025A9
		[ConfigurationProperty("selectedSource", IsRequired = true)]
		public string SelectedSource
		{
			get
			{
				return (string)base["selectedSource"];
			}
			set
			{
				base["selectedSource"] = value;
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060000B7 RID: 183 RVA: 0x000035B7 File Offset: 0x000025B7
		[ConfigurationProperty("sources", IsRequired = true)]
		public NameTypeConfigurationElementCollection<ConfigurationSourceElement, ConfigurationSourceElement> Sources
		{
			get
			{
				return (NameTypeConfigurationElementCollection<ConfigurationSourceElement, ConfigurationSourceElement>)base["sources"];
			}
		}

		// Token: 0x04000024 RID: 36
		private const string selectedSourceProperty = "selectedSource";

		// Token: 0x04000025 RID: 37
		private const string sourcesProperty = "sources";

		// Token: 0x04000026 RID: 38
		public const string SectionName = "enterpriseLibrary.ConfigurationSource";
	}
}
