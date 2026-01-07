using System;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x02000044 RID: 68
	public interface ILifetimeFactoryPolicy : IBuilderPolicy
	{
		// Token: 0x0600014A RID: 330
		ILifetimePolicy CreateLifetimePolicy();
	}
}
