using System;
using Castle.Core;

namespace Castle.MicroKernel.Proxy
{
	// Token: 0x02000059 RID: 89
	[Serializable]
	public class NotSupportedProxyFactory : IProxyFactory
	{
		// Token: 0x06000195 RID: 405 RVA: 0x0000714F File Offset: 0x0000614F
		public object Create(IKernel kernel, object instance, ComponentModel mode, params object[] constructorArguments)
		{
			throw new NotImplementedException("You must supply an implementation of IProxyFactory to use interceptors on the Microkernel");
		}

		// Token: 0x06000196 RID: 406 RVA: 0x0000715B File Offset: 0x0000615B
		public bool RequiresTargetInstance(IKernel kernel, ComponentModel model)
		{
			return false;
		}
	}
}
