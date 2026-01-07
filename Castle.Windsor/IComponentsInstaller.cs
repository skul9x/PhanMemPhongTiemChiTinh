using System;
using Castle.MicroKernel;

namespace Castle.Windsor
{
	// Token: 0x02000025 RID: 37
	public interface IComponentsInstaller
	{
		// Token: 0x060000FD RID: 253
		void SetUp(IWindsorContainer container, IConfigurationStore store);
	}
}
