using System;
using System.Configuration;
using System.Data.Common;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Unity;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.EnterpriseLibrary.Data.Configuration.Unity
{
	// Token: 0x02000013 RID: 19
	public class GenericDatabasePolicyCreator : IContainerPolicyCreator
	{
		// Token: 0x0600006F RID: 111 RVA: 0x0000332C File Offset: 0x0000232C
		void IContainerPolicyCreator.CreatePolicies(IPolicyList policyList, string instanceName, ConfigurationElement configurationObject, IConfigurationSource configurationSource)
		{
			ConnectionStringSettings castConfigurationObject = (ConnectionStringSettings)configurationObject;
			new PolicyBuilder<GenericDatabase, ConnectionStringSettings>(instanceName, castConfigurationObject, (ConnectionStringSettings c) => new GenericDatabase(c.ConnectionString, DbProviderFactories.GetFactory(castConfigurationObject.ProviderName))).AddPoliciesToPolicyList(policyList);
		}
	}
}
