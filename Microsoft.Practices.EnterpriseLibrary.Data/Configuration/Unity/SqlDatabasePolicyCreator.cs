using System;
using System.Configuration;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Unity;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.EnterpriseLibrary.Data.Configuration.Unity
{
	// Token: 0x02000015 RID: 21
	public class SqlDatabasePolicyCreator : IContainerPolicyCreator
	{
		// Token: 0x06000074 RID: 116 RVA: 0x00003528 File Offset: 0x00002528
		void IContainerPolicyCreator.CreatePolicies(IPolicyList policyList, string instanceName, ConfigurationElement configurationObject, IConfigurationSource configurationSource)
		{
			ConnectionStringSettings source = (ConnectionStringSettings)configurationObject;
			new PolicyBuilder<SqlDatabase, ConnectionStringSettings>(instanceName, source, (ConnectionStringSettings c) => new SqlDatabase(c.ConnectionString)).AddPoliciesToPolicyList(policyList);
		}
	}
}
