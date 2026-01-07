using System;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.ObjectBuilder
{
	// Token: 0x02000084 RID: 132
	internal interface IReflectionCachePolicy : IBuilderPolicy
	{
		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x06000342 RID: 834
		ConfigurationReflectionCache ReflectionCache { get; }
	}
}
