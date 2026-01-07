using System;
using System.Configuration;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration;

namespace Microsoft.Practices.EnterpriseLibrary.Data.Configuration
{
	// Token: 0x02000004 RID: 4
	public class DatabaseSettings : SerializableConfigurationSection
	{
		// Token: 0x0600000B RID: 11 RVA: 0x00002240 File Offset: 0x00001240
		public static DatabaseSettings GetDatabaseSettings(IConfigurationSource configurationSource)
		{
			return (DatabaseSettings)configurationSource.GetSection("dataConfiguration");
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000C RID: 12 RVA: 0x00002252 File Offset: 0x00001252
		// (set) Token: 0x0600000D RID: 13 RVA: 0x00002264 File Offset: 0x00001264
		[ConfigurationProperty("defaultDatabase", IsRequired = false)]
		public string DefaultDatabase
		{
			get
			{
				return (string)base["defaultDatabase"];
			}
			set
			{
				base["defaultDatabase"] = value;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600000E RID: 14 RVA: 0x00002272 File Offset: 0x00001272
		[ConfigurationProperty("providerMappings", IsRequired = false)]
		public NamedElementCollection<DbProviderMapping> ProviderMappings
		{
			get
			{
				return (NamedElementCollection<DbProviderMapping>)base["providerMappings"];
			}
		}

		// Token: 0x04000003 RID: 3
		private const string defaultDatabaseProperty = "defaultDatabase";

		// Token: 0x04000004 RID: 4
		private const string dbProviderMappingsProperty = "providerMappings";

		// Token: 0x04000005 RID: 5
		public const string SectionName = "dataConfiguration";
	}
}
