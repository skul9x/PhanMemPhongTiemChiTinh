using System;
using System.Collections.Generic;
using System.Configuration;

namespace System.Data.SqlClient
{
	// Token: 0x0200023D RID: 573
	internal class SqlColumnEncryptionEnclaveProviderConfigurationManager
	{
		// Token: 0x0600233C RID: 9020 RVA: 0x000F3758 File Offset: 0x000F2B58
		public SqlColumnEncryptionEnclaveProviderConfigurationManager(SqlColumnEncryptionEnclaveProviderConfigurationSection configSection)
		{
			if (configSection != null && configSection.Providers != null && configSection.Providers.Count > 0)
			{
				foreach (object obj in configSection.Providers)
				{
					ProviderSettings providerSettings = (ProviderSettings)obj;
					string text = providerSettings.Name.ToLowerInvariant();
					SqlColumnEncryptionEnclaveProvider value;
					try
					{
						Type type = Type.GetType(providerSettings.Type, true);
						value = (SqlColumnEncryptionEnclaveProvider)Activator.CreateInstance(type);
					}
					catch (Exception innerException)
					{
						throw SQL.CannotCreateSqlColumnEncryptionEnclaveProvider(text, providerSettings.Type, innerException);
					}
					this._enclaveProviders[text] = value;
				}
			}
		}

		// Token: 0x0600233D RID: 9021 RVA: 0x000F384C File Offset: 0x000F2C4C
		public SqlColumnEncryptionEnclaveProvider GetSqlColumnEncryptionEnclaveProvider(string SqlColumnEncryptionEnclaveProviderName)
		{
			if (string.IsNullOrEmpty(SqlColumnEncryptionEnclaveProviderName))
			{
				throw SQL.SqlColumnEncryptionEnclaveProviderNameCannotBeEmpty();
			}
			SqlColumnEncryptionEnclaveProviderName = SqlColumnEncryptionEnclaveProviderName.ToLowerInvariant();
			SqlColumnEncryptionEnclaveProvider result = null;
			this._enclaveProviders.TryGetValue(SqlColumnEncryptionEnclaveProviderName, out result);
			return result;
		}

		// Token: 0x04001556 RID: 5462
		private readonly Dictionary<string, SqlColumnEncryptionEnclaveProvider> _enclaveProviders = new Dictionary<string, SqlColumnEncryptionEnclaveProvider>();
	}
}
