using System;
using System.Configuration;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Unity
{
	// Token: 0x020000A3 RID: 163
	public interface IContainerPolicyCreator
	{
		// Token: 0x060003C0 RID: 960
		void CreatePolicies(IPolicyList policyList, string instanceName, ConfigurationElement configurationObject, IConfigurationSource configurationSource);
	}
}
