using System;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x02000002 RID: 2
	public interface IBuilder
	{
		// Token: 0x06000001 RID: 1
		object BuildUp(IReadWriteLocator locator, ILifetimeContainer lifetime, IPolicyList policies, IStrategyChain strategies, object buildKey, object existing);

		// Token: 0x06000002 RID: 2
		TTypeToBuild BuildUp<TTypeToBuild>(IReadWriteLocator locator, ILifetimeContainer lifetime, IPolicyList policies, IStrategyChain strategies, object buildKey, object existing);

		// Token: 0x06000003 RID: 3
		TItem TearDown<TItem>(IReadWriteLocator locator, ILifetimeContainer lifetime, IPolicyList policies, IStrategyChain strategies, TItem item);
	}
}
