using System;
using Microsoft.Practices.ObjectBuilder2;
using Microsoft.Practices.Unity.ObjectBuilder;

namespace Microsoft.Practices.Unity
{
	// Token: 0x02000009 RID: 9
	public abstract class ExtensionContext
	{
		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000013 RID: 19
		public abstract IUnityContainer Container { get; }

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000014 RID: 20
		public abstract StagedStrategyChain<UnityBuildStage> Strategies { get; }

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000015 RID: 21
		public abstract StagedStrategyChain<UnityBuildStage> BuildPlanStrategies { get; }

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000016 RID: 22
		public abstract IPolicyList Policies { get; }

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000017 RID: 23
		public abstract IReadWriteLocator Locator { get; }

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000018 RID: 24
		public abstract ILifetimeContainer Lifetime { get; }

		// Token: 0x06000019 RID: 25
		public abstract void RegisterNamedType(Type t, string name);

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x0600001A RID: 26
		// (remove) Token: 0x0600001B RID: 27
		public abstract event EventHandler<RegisterEventArgs> Registering;

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x0600001C RID: 28
		// (remove) Token: 0x0600001D RID: 29
		public abstract event EventHandler<RegisterInstanceEventArgs> RegisteringInstance;
	}
}
