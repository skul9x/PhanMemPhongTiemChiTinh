using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Common;
using System.Data.OracleClient;
using System.Data.SqlClient;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration;
using Microsoft.Practices.EnterpriseLibrary.Data.Configuration;
using Microsoft.Practices.EnterpriseLibrary.Data.Oracle;
using Microsoft.Practices.EnterpriseLibrary.Data.Properties;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;

namespace Microsoft.Practices.EnterpriseLibrary.Data
{
	// Token: 0x02000028 RID: 40
	public class DatabaseConfigurationView
	{
		// Token: 0x06000107 RID: 263 RVA: 0x00005157 File Offset: 0x00004157
		public DatabaseConfigurationView(IConfigurationSource configurationSource)
		{
			this.configurationSource = configurationSource;
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000108 RID: 264 RVA: 0x00005166 File Offset: 0x00004166
		public DatabaseSettings DatabaseSettings
		{
			get
			{
				return (DatabaseSettings)this.configurationSource.GetSection("dataConfiguration");
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000109 RID: 265 RVA: 0x00005180 File Offset: 0x00004180
		public string DefaultName
		{
			get
			{
				DatabaseSettings databaseSettings = this.DatabaseSettings;
				return (databaseSettings != null) ? databaseSettings.DefaultDatabase : null;
			}
		}

		// Token: 0x0600010A RID: 266 RVA: 0x000051A4 File Offset: 0x000041A4
		public ConnectionStringSettings GetConnectionStringSettings(string name)
		{
			this.ValidateInstanceName(name);
			ConfigurationSection section = this.configurationSource.GetSection("connectionStrings");
			ConnectionStringSettings connectionStringSettings;
			if (section != null && section is ConnectionStringsSection)
			{
				ConnectionStringsSection connectionStringsSection = section as ConnectionStringsSection;
				connectionStringSettings = connectionStringsSection.ConnectionStrings[name];
			}
			else
			{
				connectionStringSettings = ConfigurationManager.ConnectionStrings[name];
			}
			DatabaseConfigurationView.ValidateConnectionStringSettings(name, connectionStringSettings);
			return connectionStringSettings;
		}

		// Token: 0x0600010B RID: 267 RVA: 0x000053F8 File Offset: 0x000043F8
		public IEnumerable<ConnectionStringSettings> GetConnectionStringSettingsCollection()
		{
			ConfigurationSection configSection = this.configurationSource.GetSection("connectionStrings");
			ConnectionStringSettingsCollection collection;
			if (configSection != null && configSection is ConnectionStringsSection)
			{
				ConnectionStringsSection connectionStringsSection = configSection as ConnectionStringsSection;
				collection = connectionStringsSection.ConnectionStrings;
			}
			else
			{
				collection = ConfigurationManager.ConnectionStrings;
			}
			foreach (object obj in collection)
			{
				ConnectionStringSettings settings = (ConnectionStringSettings)obj;
				yield return settings;
			}
			yield break;
		}

		// Token: 0x0600010C RID: 268 RVA: 0x00005415 File Offset: 0x00004415
		private void ValidateInstanceName(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentException(Resources.ExceptionNullOrEmptyString);
			}
		}

		// Token: 0x0600010D RID: 269 RVA: 0x0000542C File Offset: 0x0000442C
		private static void ValidateDbProviderFactory(string name, DbProviderFactory providerFactory)
		{
			if (providerFactory == null)
			{
				throw new ConfigurationErrorsException(string.Format(Resources.Culture, Resources.ExceptionNoProviderDefinedForConnectionString, new object[]
				{
					name
				}));
			}
		}

		// Token: 0x0600010E RID: 270 RVA: 0x00005460 File Offset: 0x00004460
		private static void ValidateConnectionStringSettings(string name, ConnectionStringSettings connectionStringSettings)
		{
			if (connectionStringSettings == null)
			{
				throw new ConfigurationErrorsException(string.Format(Resources.Culture, Resources.ExceptionNoDatabaseDefined, new object[]
				{
					name
				}));
			}
			if (string.IsNullOrEmpty(connectionStringSettings.ProviderName))
			{
				throw new ConfigurationErrorsException(string.Format(Resources.Culture, Resources.ExceptionNoProviderDefinedForConnectionString, new object[]
				{
					name
				}));
			}
		}

		// Token: 0x0600010F RID: 271 RVA: 0x000054C0 File Offset: 0x000044C0
		public DbProviderMapping GetProviderMapping(string name, string dbProviderName)
		{
			DatabaseSettings databaseSettings = this.DatabaseSettings;
			if (databaseSettings != null)
			{
				DbProviderMapping dbProviderMapping = databaseSettings.ProviderMappings.Get(dbProviderName);
				if (dbProviderMapping != null)
				{
					return dbProviderMapping;
				}
			}
			DbProviderMapping defaultMapping = this.GetDefaultMapping(name, dbProviderName);
			if (defaultMapping != null)
			{
				return defaultMapping;
			}
			return this.GetGenericMapping();
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00005500 File Offset: 0x00004500
		private DbProviderMapping GetDefaultMapping(string name, string dbProviderName)
		{
			if ("System.Data.SqlClient".Equals(dbProviderName))
			{
				return DatabaseConfigurationView.defaultSqlMapping;
			}
			if ("System.Data.OracleClient".Equals(dbProviderName))
			{
				return DatabaseConfigurationView.defaultOracleMapping;
			}
			DbProviderFactory factory = DbProviderFactories.GetFactory(dbProviderName);
			DatabaseConfigurationView.ValidateDbProviderFactory(name, factory);
			if (SqlClientFactory.Instance == factory)
			{
				return DatabaseConfigurationView.defaultSqlMapping;
			}
			if (OracleClientFactory.Instance == factory)
			{
				return DatabaseConfigurationView.defaultOracleMapping;
			}
			return null;
		}

		// Token: 0x06000111 RID: 273 RVA: 0x0000555E File Offset: 0x0000455E
		private DbProviderMapping GetGenericMapping()
		{
			return DatabaseConfigurationView.defaultGenericMapping;
		}

		// Token: 0x04000039 RID: 57
		private static readonly DbProviderMapping defaultSqlMapping = new DbProviderMapping("System.Data.SqlClient", typeof(SqlDatabase));

		// Token: 0x0400003A RID: 58
		private static readonly DbProviderMapping defaultOracleMapping = new DbProviderMapping("System.Data.OracleClient", typeof(OracleDatabase));

		// Token: 0x0400003B RID: 59
		private static readonly DbProviderMapping defaultGenericMapping = new DbProviderMapping("generic", typeof(GenericDatabase));

		// Token: 0x0400003C RID: 60
		private readonly IConfigurationSource configurationSource;
	}
}
