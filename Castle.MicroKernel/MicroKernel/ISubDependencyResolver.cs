using System;
using Castle.Core;

namespace Castle.MicroKernel
{
	// Token: 0x0200000A RID: 10
	public interface ISubDependencyResolver
	{
		// Token: 0x06000028 RID: 40
		object Resolve(CreationContext context, ISubDependencyResolver parentResolver, ComponentModel model, DependencyModel dependency);

		// Token: 0x06000029 RID: 41
		bool CanResolve(CreationContext context, ISubDependencyResolver parentResolver, ComponentModel model, DependencyModel dependency);
	}
}
