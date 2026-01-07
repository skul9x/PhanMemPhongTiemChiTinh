using System;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.Unity
{
	// Token: 0x02000002 RID: 2
	public abstract class DependencyResolutionAttribute : Attribute
	{
		// Token: 0x06000001 RID: 1
		public abstract IDependencyResolverPolicy CreateResolver(Type typeToResolve);
	}
}
