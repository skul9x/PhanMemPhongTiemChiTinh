using System;
using System.Configuration;

namespace System.Data.SqlClient
{
	// Token: 0x0200023C RID: 572
	internal class SqlColumnEncryptionEnclaveProviderConfigurationSection : ConfigurationSection
	{
		// Token: 0x170005A9 RID: 1449
		// (get) Token: 0x0600233A RID: 9018 RVA: 0x000F3724 File Offset: 0x000F2B24
		[ConfigurationProperty("providers")]
		public ProviderSettingsCollection Providers
		{
			get
			{
				return (ProviderSettingsCollection)base["providers"];
			}
		}
	}
}
