using System;
using Castle.Core;

namespace Castle.MicroKernel
{
	// Token: 0x02000041 RID: 65
	public interface ILifestyleManager : IDisposable
	{
		// Token: 0x0600012B RID: 299
		void Init(IComponentActivator componentActivator, IKernel kernel, ComponentModel model);

		// Token: 0x0600012C RID: 300
		object Resolve(CreationContext context);

		// Token: 0x0600012D RID: 301
		void Release(object instance);
	}
}
