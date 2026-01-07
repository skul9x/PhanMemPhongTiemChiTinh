using System;
using Castle.Core;

namespace Castle.MicroKernel
{
	// Token: 0x02000057 RID: 87
	public interface IProxyFactory
	{
		// Token: 0x06000190 RID: 400
		object Create(IKernel kernel, object instance, ComponentModel model, params object[] constructorArguments);

		// Token: 0x06000191 RID: 401
		bool RequiresTargetInstance(IKernel kernel, ComponentModel model);
	}
}
