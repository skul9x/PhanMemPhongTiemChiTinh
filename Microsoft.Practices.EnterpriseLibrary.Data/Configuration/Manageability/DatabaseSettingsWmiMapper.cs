using System;
using System.Collections.Generic;
using System.Configuration;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability;

namespace Microsoft.Practices.EnterpriseLibrary.Data.Configuration.Manageability
{
	// Token: 0x0200000C RID: 12
	public static class DatabaseSettingsWmiMapper
	{
		// Token: 0x0600003C RID: 60 RVA: 0x00002A94 File Offset: 0x00001A94
		public static void GenerateWmiObjects(DatabaseSettings configurationObject, ICollection<ConfigurationSetting> wmiSettings)
		{
			wmiSettings.Add(new DatabaseBlockSetting(configurationObject, configurationObject.DefaultDatabase));
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00002AA8 File Offset: 0x00001AA8
		public static bool SaveChanges(DatabaseBlockSetting setting, ConfigurationElement sourceElement)
		{
			DatabaseSettings databaseSettings = (DatabaseSettings)sourceElement;
			databaseSettings.DefaultDatabase = setting.DefaultDatabase;
			return true;
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00002AC9 File Offset: 0x00001AC9
		public static void GenerateDbProviderMappingWmiObjects(DbProviderMapping providerMapping, ICollection<ConfigurationSetting> wmiSettings)
		{
			wmiSettings.Add(new ProviderMappingSetting(providerMapping, providerMapping.DbProviderName, providerMapping.DatabaseType.AssemblyQualifiedName));
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00002AE8 File Offset: 0x00001AE8
		public static bool SaveChanges(ProviderMappingSetting providerMappingSetting, ConfigurationElement sourceElement)
		{
			DbProviderMapping dbProviderMapping = (DbProviderMapping)sourceElement;
			dbProviderMapping.DatabaseTypeName = providerMappingSetting.DatabaseType;
			return true;
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00002B0C File Offset: 0x00001B0C
		internal static void RegisterWmiTypes()
		{
			ManagementEntityTypesRegistrar.SafelyRegisterTypes(new Type[]
			{
				typeof(DatabaseBlockSetting),
				typeof(ProviderMappingSetting)
			});
		}
	}
}
