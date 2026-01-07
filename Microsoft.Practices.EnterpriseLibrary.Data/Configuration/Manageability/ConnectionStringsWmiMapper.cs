using System;
using System.Collections.Generic;
using System.Configuration;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability;

namespace Microsoft.Practices.EnterpriseLibrary.Data.Configuration.Manageability
{
	// Token: 0x02000009 RID: 9
	public static class ConnectionStringsWmiMapper
	{
		// Token: 0x06000029 RID: 41 RVA: 0x00002620 File Offset: 0x00001620
		public static void GenerateWmiObjects(ConnectionStringsSection configurationObject, ICollection<ConfigurationSetting> wmiSettings)
		{
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002622 File Offset: 0x00001622
		public static void GenerateConnectionStringWmiObjects(ConnectionStringSettings connectionString, ICollection<ConfigurationSetting> wmiSettings)
		{
			wmiSettings.Add(new ConnectionStringSetting(connectionString, connectionString.Name, connectionString.ConnectionString, connectionString.ProviderName));
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00002644 File Offset: 0x00001644
		public static bool SaveChanges(ConnectionStringSetting setting, ConfigurationElement sourceElement)
		{
			ConnectionStringSettings connectionStringSettings = (ConnectionStringSettings)sourceElement;
			connectionStringSettings.ConnectionString = setting.ConnectionString;
			connectionStringSettings.ProviderName = setting.ProviderName;
			return true;
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00002674 File Offset: 0x00001674
		internal static void RegisterWmiTypes()
		{
			ManagementEntityTypesRegistrar.SafelyRegisterTypes(new Type[]
			{
				typeof(ConnectionStringSetting)
			});
		}
	}
}
