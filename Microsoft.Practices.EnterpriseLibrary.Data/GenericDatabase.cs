using System;
using System.Data.Common;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Unity;
using Microsoft.Practices.EnterpriseLibrary.Data.Configuration;
using Microsoft.Practices.EnterpriseLibrary.Data.Configuration.Unity;
using Microsoft.Practices.EnterpriseLibrary.Data.Properties;

namespace Microsoft.Practices.EnterpriseLibrary.Data
{
	// Token: 0x0200002B RID: 43
	[DatabaseAssembler(typeof(GenericDatabaseAssembler))]
	[ContainerPolicyCreator(typeof(GenericDatabasePolicyCreator))]
	public class GenericDatabase : Database
	{
		// Token: 0x06000118 RID: 280 RVA: 0x0000568E File Offset: 0x0000468E
		public GenericDatabase(string connectionString, DbProviderFactory dbProviderFactory) : base(connectionString, dbProviderFactory)
		{
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00005698 File Offset: 0x00004698
		protected override void DeriveParameters(DbCommand discoveryCommand)
		{
			throw new NotSupportedException(Resources.ExceptionParameterDiscoveryNotSupportedOnGenericDatabase);
		}
	}
}
