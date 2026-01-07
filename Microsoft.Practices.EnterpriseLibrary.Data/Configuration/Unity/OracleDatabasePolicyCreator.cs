using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Unity;
using Microsoft.Practices.EnterpriseLibrary.Data.Oracle;
using Microsoft.Practices.EnterpriseLibrary.Data.Oracle.Configuration;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.EnterpriseLibrary.Data.Configuration.Unity
{
	// Token: 0x02000014 RID: 20
	public class OracleDatabasePolicyCreator : IContainerPolicyCreator
	{
		// Token: 0x06000071 RID: 113 RVA: 0x0000341C File Offset: 0x0000241C
		void IContainerPolicyCreator.CreatePolicies(IPolicyList policyList, string instanceName, ConfigurationElement configurationObject, IConfigurationSource configurationSource)
		{
			ConnectionStringSettings connectionStringSettings = (ConnectionStringSettings)configurationObject;
			IList<IOraclePackage> packages = new IOraclePackage[0];
			OracleConnectionSettings settings = OracleConnectionSettings.GetSettings(configurationSource);
			if (settings != null)
			{
				OracleConnectionData oracleConnectionData = settings.OracleConnectionsData.Get(connectionStringSettings.Name);
				if (oracleConnectionData != null)
				{
					packages = new List<IOraclePackage>(from op in oracleConnectionData.Packages
					select op);
				}
			}
			new PolicyBuilder<OracleDatabase, ConnectionStringSettings>(instanceName, connectionStringSettings, (ConnectionStringSettings c) => new OracleDatabase(c.ConnectionString, packages)).AddPoliciesToPolicyList(policyList);
		}
	}
}
