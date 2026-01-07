using System;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x02000004 RID: 4
	public interface IBuilderContext
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000008 RID: 8
		IStrategyChain Strategies { get; }

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000009 RID: 9
		ILifetimeContainer Lifetime { get; }

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600000A RID: 10
		IReadWriteLocator Locator { get; }

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600000B RID: 11
		object OriginalBuildKey { get; }

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600000C RID: 12
		IPolicyList PersistentPolicies { get; }

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600000D RID: 13
		IPolicyList Policies { get; }

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600000E RID: 14
		IRecoveryStack RecoveryStack { get; }

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600000F RID: 15
		// (set) Token: 0x06000010 RID: 16
		object BuildKey { get; set; }

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000011 RID: 17
		// (set) Token: 0x06000012 RID: 18
		object Existing { get; set; }

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000013 RID: 19
		// (set) Token: 0x06000014 RID: 20
		bool BuildComplete { get; set; }

		// Token: 0x06000015 RID: 21
		IBuilderContext CloneForNewBuild(object newBuildKey, object newExistingObject);
	}
}
