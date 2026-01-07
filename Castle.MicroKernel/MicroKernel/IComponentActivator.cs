using System;

namespace Castle.MicroKernel
{
	// Token: 0x02000002 RID: 2
	public interface IComponentActivator
	{
		// Token: 0x06000001 RID: 1
		object Create(CreationContext context);

		// Token: 0x06000002 RID: 2
		void Destroy(object instance);
	}
}
