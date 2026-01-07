using System;

namespace Castle.MicroKernel.Lifestyle.Pool
{
	// Token: 0x0200003E RID: 62
	public interface IPoolFactory
	{
		// Token: 0x06000126 RID: 294
		IPool Create(int initialsize, int maxSize, IComponentActivator activator);
	}
}
