using System;
using System.Configuration;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration;
using Microsoft.Practices.EnterpriseLibrary.Data.Configuration;
using Microsoft.Practices.EnterpriseLibrary.Data.Oracle.Configuration;

namespace Microsoft.Practices.EnterpriseLibrary.Data.Oracle
{
	// Token: 0x02000033 RID: 51
	internal class OracleDatabaseAssembler : IDatabaseAssembler
	{
		// Token: 0x0600014C RID: 332 RVA: 0x00005F30 File Offset: 0x00004F30
		public Database Assemble(string name, ConnectionStringSettings connectionStringSettings, IConfigurationSource configurationSource)
		{
			OracleConnectionSettings settings = OracleConnectionSettings.GetSettings(configurationSource);
			if (settings != null)
			{
				OracleConnectionData oracleConnectionData = settings.OracleConnectionsData.Get(name);
				if (oracleConnectionData != null)
				{
					IOraclePackage[] array = new IOraclePackage[oracleConnectionData.Packages.Count];
					int num = 0;
					foreach (IOraclePackage oraclePackage in oracleConnectionData.Packages)
					{
						array[num++] = oraclePackage;
					}
					return new OracleDatabase(connectionStringSettings.ConnectionString, array);
				}
			}
			return new OracleDatabase(connectionStringSettings.ConnectionString);
		}
	}
}
