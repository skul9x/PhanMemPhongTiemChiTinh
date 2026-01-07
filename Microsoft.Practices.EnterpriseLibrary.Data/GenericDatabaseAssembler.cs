using System;
using System.Configuration;
using System.Data.Common;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration;
using Microsoft.Practices.EnterpriseLibrary.Data.Configuration;

namespace Microsoft.Practices.EnterpriseLibrary.Data
{
	// Token: 0x02000017 RID: 23
	internal class GenericDatabaseAssembler : IDatabaseAssembler
	{
		// Token: 0x06000078 RID: 120 RVA: 0x000035BC File Offset: 0x000025BC
		public Database Assemble(string name, ConnectionStringSettings connectionStringSettings, IConfigurationSource configurationSource)
		{
			DbProviderFactory factory = DbProviderFactories.GetFactory(connectionStringSettings.ProviderName);
			return new GenericDatabase(connectionStringSettings.ConnectionString, factory);
		}
	}
}
