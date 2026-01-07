using System;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.ObjectBuilder
{
	// Token: 0x02000091 RID: 145
	public interface IConfigurationObjectPolicy : IBuilderPolicy
	{
		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x0600036C RID: 876
		IConfigurationSource ConfigurationSource { get; }
	}
}
