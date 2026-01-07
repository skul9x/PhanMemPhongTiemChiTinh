using System;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x02000005 RID: 5
	public class BuilderContext : IBuilderContext
	{
		// Token: 0x06000016 RID: 22 RVA: 0x00002179 File Offset: 0x00001179
		protected BuilderContext()
		{
		}

		// Token: 0x06000017 RID: 23 RVA: 0x0000218C File Offset: 0x0000118C
		public BuilderContext(IStrategyChain chain, IReadWriteLocator locator, ILifetimeContainer lifetime, IPolicyList policies, object originalBuildKey, object existing)
		{
			this.chain = chain;
			this.locator = locator;
			this.lifetime = lifetime;
			this.originalBuildKey = originalBuildKey;
			this.buildKey = originalBuildKey;
			this.persistentPolicies = policies;
			this.policies = new PolicyList(this.persistentPolicies);
			this.existing = existing;
		}

		// Token: 0x06000018 RID: 24 RVA: 0x000021F0 File Offset: 0x000011F0
		public BuilderContext(IStrategyChain chain, IReadWriteLocator locator, ILifetimeContainer lifetime, IPolicyList persistentPolicies, IPolicyList transientPolicies, object buildKey, object existing)
		{
			this.chain = chain;
			this.lifetime = lifetime;
			this.locator = locator;
			this.persistentPolicies = persistentPolicies;
			this.policies = transientPolicies;
			this.originalBuildKey = buildKey;
			this.buildKey = buildKey;
			this.existing = existing;
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000019 RID: 25 RVA: 0x0000224B File Offset: 0x0000124B
		public IStrategyChain Strategies
		{
			get
			{
				return this.chain;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600001A RID: 26 RVA: 0x00002253 File Offset: 0x00001253
		// (set) Token: 0x0600001B RID: 27 RVA: 0x0000225B File Offset: 0x0000125B
		public object BuildKey
		{
			get
			{
				return this.buildKey;
			}
			set
			{
				this.buildKey = value;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600001C RID: 28 RVA: 0x00002264 File Offset: 0x00001264
		// (set) Token: 0x0600001D RID: 29 RVA: 0x0000226C File Offset: 0x0000126C
		public object Existing
		{
			get
			{
				return this.existing;
			}
			set
			{
				this.existing = value;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600001E RID: 30 RVA: 0x00002275 File Offset: 0x00001275
		public ILifetimeContainer Lifetime
		{
			get
			{
				return this.lifetime;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600001F RID: 31 RVA: 0x0000227D File Offset: 0x0000127D
		public IReadWriteLocator Locator
		{
			get
			{
				return this.locator;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000020 RID: 32 RVA: 0x00002285 File Offset: 0x00001285
		public object OriginalBuildKey
		{
			get
			{
				return this.originalBuildKey;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000021 RID: 33 RVA: 0x0000228D File Offset: 0x0000128D
		public IPolicyList PersistentPolicies
		{
			get
			{
				return this.persistentPolicies;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000022 RID: 34 RVA: 0x00002295 File Offset: 0x00001295
		public IPolicyList Policies
		{
			get
			{
				return this.policies;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000023 RID: 35 RVA: 0x0000229D File Offset: 0x0000129D
		public IRecoveryStack RecoveryStack
		{
			get
			{
				return this.recoveryStack;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000024 RID: 36 RVA: 0x000022A5 File Offset: 0x000012A5
		// (set) Token: 0x06000025 RID: 37 RVA: 0x000022AD File Offset: 0x000012AD
		public bool BuildComplete
		{
			get
			{
				return this.buildComplete;
			}
			set
			{
				this.buildComplete = value;
			}
		}

		// Token: 0x06000026 RID: 38 RVA: 0x000022B6 File Offset: 0x000012B6
		public IBuilderContext CloneForNewBuild(object newBuildKey, object newExistingObject)
		{
			return new BuilderContext(this.chain, this.locator, this.lifetime, this.persistentPolicies, this.policies, newBuildKey, newExistingObject);
		}

		// Token: 0x06000027 RID: 39 RVA: 0x000022E0 File Offset: 0x000012E0
		public static T NewBuildUp<T>(IBuilderContext context)
		{
			IBuilderContext builderContext = context.CloneForNewBuild(NamedTypeBuildKey.Make<T>(), null);
			return (T)((object)builderContext.Strategies.ExecuteBuildUp(builderContext));
		}

		// Token: 0x04000001 RID: 1
		private readonly IStrategyChain chain;

		// Token: 0x04000002 RID: 2
		private readonly ILifetimeContainer lifetime;

		// Token: 0x04000003 RID: 3
		private readonly IReadWriteLocator locator;

		// Token: 0x04000004 RID: 4
		private readonly IRecoveryStack recoveryStack = new RecoveryStack();

		// Token: 0x04000005 RID: 5
		private readonly object originalBuildKey;

		// Token: 0x04000006 RID: 6
		private readonly IPolicyList persistentPolicies;

		// Token: 0x04000007 RID: 7
		private readonly IPolicyList policies;

		// Token: 0x04000008 RID: 8
		private object buildKey;

		// Token: 0x04000009 RID: 9
		private object existing;

		// Token: 0x0400000A RID: 10
		private bool buildComplete;
	}
}
