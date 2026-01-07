using System;
using System.Configuration;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration;
using Microsoft.Practices.EnterpriseLibrary.Data.Configuration;

namespace Microsoft.Practices.EnterpriseLibrary.Data.Sql
{
	// Token: 0x02000037 RID: 55
	public class SqlDatabaseAssembler : IDatabaseAssembler
	{
		// Token: 0x0600018C RID: 396 RVA: 0x000065E7 File Offset: 0x000055E7
		public Database Assemble(string name, ConnectionStringSettings connectionStringSettings, IConfigurationSource configurationSource)
		{
			return new SqlDatabase(connectionStringSettings.ConnectionString);
		}
	}
}
