using System;
using System.Collections.Generic;
using System.Configuration;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability;
using Microsoft.Practices.EnterpriseLibrary.Data.Oracle.Configuration;

namespace Microsoft.Practices.EnterpriseLibrary.Data.Configuration.Manageability
{
	// Token: 0x0200000F RID: 15
	public static class OracleConnectionSettingsWmiMapper
	{
		// Token: 0x06000050 RID: 80 RVA: 0x00002E96 File Offset: 0x00001E96
		public static void GenerateWmiObjects(OracleConnectionSettings configurationObject, ICollection<ConfigurationSetting> wmiSettings)
		{
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00002E98 File Offset: 0x00001E98
		public static void GenerateOracleConnectionSettingWmiObjects(OracleConnectionData connectionData, ICollection<ConfigurationSetting> wmiSettings)
		{
			string[] packages = OracleConnectionSettingsWmiMapper.GeneratePackagesArray(connectionData.Packages);
			wmiSettings.Add(new OracleConnectionSetting(connectionData, connectionData.Name, packages));
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00002EC4 File Offset: 0x00001EC4
		private static string[] GeneratePackagesArray(NamedElementCollection<OraclePackageData> packages)
		{
			string[] array = new string[packages.Count];
			int num = 0;
			foreach (OraclePackageData oraclePackageData in packages)
			{
				array[num++] = KeyValuePairEncoder.EncodeKeyValuePair(oraclePackageData.Name, oraclePackageData.Prefix);
			}
			return array;
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00002F2C File Offset: 0x00001F2C
		public static bool SaveChanges(OracleConnectionSetting setting, ConfigurationElement sourceElement)
		{
			OracleConnectionData oracleConnectionData = (OracleConnectionData)sourceElement;
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			foreach (string attributes in setting.Packages)
			{
				KeyValuePairParser.ExtractKeyValueEntries(attributes, dictionary);
			}
			oracleConnectionData.Packages.Clear();
			foreach (KeyValuePair<string, string> keyValuePair in dictionary)
			{
				oracleConnectionData.Packages.Add(new OraclePackageData(keyValuePair.Key, keyValuePair.Value));
			}
			return true;
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00002FD4 File Offset: 0x00001FD4
		internal static void RegisterWmiTypes()
		{
			ManagementEntityTypesRegistrar.SafelyRegisterTypes(new Type[]
			{
				typeof(OracleConnectionSetting)
			});
		}
	}
}
