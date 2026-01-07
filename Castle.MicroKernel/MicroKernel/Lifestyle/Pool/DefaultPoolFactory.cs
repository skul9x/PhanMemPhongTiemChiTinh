using System;

namespace Castle.MicroKernel.Lifestyle.Pool
{
	// Token: 0x0200003F RID: 63
	[Serializable]
	public class DefaultPoolFactory : IPoolFactory
	{
		// Token: 0x06000128 RID: 296 RVA: 0x00005C5C File Offset: 0x00004C5C
		public IPool Create(int initialsize, int maxSize, IComponentActivator activator)
		{
			return new DefaultPool(initialsize, maxSize, activator);
		}
	}
}
