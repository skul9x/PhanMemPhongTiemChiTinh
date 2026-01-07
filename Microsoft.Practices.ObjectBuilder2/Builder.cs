using System;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x02000003 RID: 3
	public class Builder : IBuilder
	{
		// Token: 0x06000004 RID: 4 RVA: 0x000020D0 File Offset: 0x000010D0
		public object BuildUp(IReadWriteLocator locator, ILifetimeContainer lifetime, IPolicyList policies, IStrategyChain strategies, object buildKey, object existing)
		{
			Guard.ArgumentNotNull(strategies, "strategies");
			BuilderContext context = new BuilderContext(strategies, locator, lifetime, policies, buildKey, existing);
			return strategies.ExecuteBuildUp(context);
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002100 File Offset: 0x00001100
		public TTypeToBuild BuildUp<TTypeToBuild>(IReadWriteLocator locator, ILifetimeContainer lifetime, IPolicyList policies, IStrategyChain strategies, object buildKey, object existing)
		{
			return (TTypeToBuild)((object)this.BuildUp(locator, lifetime, policies, strategies, buildKey, existing));
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002118 File Offset: 0x00001118
		public TItem TearDown<TItem>(IReadWriteLocator locator, ILifetimeContainer lifetime, IPolicyList policies, IStrategyChain strategies, TItem item)
		{
			Guard.ArgumentNotNull(item, "item");
			Guard.ArgumentNotNull(strategies, "strategies");
			BuilderContext builderContext = new BuilderContext(strategies.Reverse(), locator, lifetime, policies, null, item);
			builderContext.Strategies.ExecuteTearDown(builderContext);
			return (TItem)((object)builderContext.Existing);
		}
	}
}
