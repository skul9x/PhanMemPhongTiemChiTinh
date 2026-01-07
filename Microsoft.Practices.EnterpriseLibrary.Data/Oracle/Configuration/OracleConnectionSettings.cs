using System;
using System.Configuration;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration;

namespace Microsoft.Practices.EnterpriseLibrary.Data.Oracle.Configuration
{
	// Token: 0x02000022 RID: 34
	public class OracleConnectionSettings : SerializableConfigurationSection
	{
		// Token: 0x0600009E RID: 158 RVA: 0x00003A1A File Offset: 0x00002A1A
		public static OracleConnectionSettings GetSettings(IConfigurationSource configurationSource)
		{
			return configurationSource.GetSection("oracleConnectionSettings") as OracleConnectionSettings;
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600009F RID: 159 RVA: 0x00003A2C File Offset: 0x00002A2C
		[ConfigurationProperty("", IsRequired = false, IsDefaultCollection = true)]
		public NamedElementCollection<OracleConnectionData> OracleConnectionsData
		{
			get
			{
				return (NamedElementCollection<OracleConnectionData>)base[""];
			}
		}

		// Token: 0x04000029 RID: 41
		private const string oracleConnectionDataCollectionProperty = "";

		// Token: 0x0400002A RID: 42
		public const string SectionName = "oracleConnectionSettings";
	}
}
