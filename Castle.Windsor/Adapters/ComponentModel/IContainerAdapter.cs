using System;
using System.ComponentModel;
using System.ComponentModel.Design;

namespace Castle.Windsor.Adapters.ComponentModel
{
	// Token: 0x02000003 RID: 3
	public interface IContainerAdapter : IComponent, IContainer, IDisposable, IServiceContainer, IServiceProvider, IContainerAccessor
	{
	}
}
