using System;
using Castle.Core;
using Castle.MicroKernel.Lifestyle.Pool;

namespace Castle.MicroKernel.Lifestyle
{
	// Token: 0x02000046 RID: 70
	[Serializable]
	public class PoolableLifestyleManager : AbstractLifestyleManager
	{
		// Token: 0x06000147 RID: 327 RVA: 0x00005FFF File Offset: 0x00004FFF
		public PoolableLifestyleManager(int initialSize, int maxSize)
		{
			this.initialSize = initialSize;
			this.maxSize = maxSize;
		}

		// Token: 0x06000148 RID: 328 RVA: 0x00006015 File Offset: 0x00005015
		public override void Init(IComponentActivator componentActivator, IKernel kernel, ComponentModel model)
		{
			base.Init(componentActivator, kernel, model);
			this.pool = this.CreatePool(this.initialSize, this.maxSize);
		}

		// Token: 0x06000149 RID: 329 RVA: 0x00006038 File Offset: 0x00005038
		public override object Resolve(CreationContext context)
		{
			return this.pool.Request(context);
		}

		// Token: 0x0600014A RID: 330 RVA: 0x00006046 File Offset: 0x00005046
		public override void Release(object instance)
		{
			this.pool.Release(instance);
		}

		// Token: 0x0600014B RID: 331 RVA: 0x00006054 File Offset: 0x00005054
		public override void Dispose()
		{
			this.pool.Dispose();
		}

		// Token: 0x0600014C RID: 332 RVA: 0x00006064 File Offset: 0x00005064
		protected IPool CreatePool(int initialSize, int maxSize)
		{
			if (!base.Kernel.HasComponent(typeof(IPoolFactory)))
			{
				base.Kernel.AddComponent("castle.internal.poolfactory", typeof(IPoolFactory), typeof(DefaultPoolFactory));
			}
			IPoolFactory poolFactory = base.Kernel[typeof(IPoolFactory)] as IPoolFactory;
			return poolFactory.Create(initialSize, maxSize, base.ComponentActivator);
		}

		// Token: 0x0400005B RID: 91
		private IPool pool;

		// Token: 0x0400005C RID: 92
		private int initialSize;

		// Token: 0x0400005D RID: 93
		private int maxSize;
	}
}
