using System;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Unity
{
	// Token: 0x020000B5 RID: 181
	public sealed class ReferenceResolverPolicy : IDependencyResolverPolicy, IBuilderPolicy
	{
		// Token: 0x060003F5 RID: 1013 RVA: 0x0000B71C File Offset: 0x0000A71C
		public ReferenceResolverPolicy(NamedTypeBuildKey referenceKey)
		{
			this.referenceKey = referenceKey;
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x0000B72C File Offset: 0x0000A72C
		object IDependencyResolverPolicy.Resolve(IBuilderContext context)
		{
			IBuilderContext builderContext = context.CloneForNewBuild(this.referenceKey, null);
			return builderContext.Strategies.ExecuteBuildUp(builderContext);
		}

		// Token: 0x04000126 RID: 294
		private readonly NamedTypeBuildKey referenceKey;
	}
}
