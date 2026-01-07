using System;

namespace Castle.MicroKernel
{
	// Token: 0x02000061 RID: 97
	public interface IDependencyResolver : ISubDependencyResolver
	{
		// Token: 0x060001BA RID: 442
		void Initialize(DependencyDelegate resolving);

		// Token: 0x060001BB RID: 443
		void AddSubResolver(ISubDependencyResolver subResolver);

		// Token: 0x060001BC RID: 444
		void RemoveSubResolver(ISubDependencyResolver subResolver);
	}
}
