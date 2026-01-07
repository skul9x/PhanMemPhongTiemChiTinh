using System;

namespace Castle.Core
{
	// Token: 0x02000061 RID: 97
	public interface IServiceProviderEx : IServiceProvider
	{
		// Token: 0x06000276 RID: 630
		T GetService<T>();
	}
}
