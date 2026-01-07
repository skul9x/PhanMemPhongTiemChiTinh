using System;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x02000034 RID: 52
	public class FixedTypeResolverPolicy : IDependencyResolverPolicy, IBuilderPolicy
	{
		// Token: 0x060000D1 RID: 209 RVA: 0x0000425F File Offset: 0x0000325F
		public FixedTypeResolverPolicy(Type typeToBuild)
		{
			this.typeToBuild = typeToBuild;
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00004270 File Offset: 0x00003270
		public object Resolve(IBuilderContext context)
		{
			Guard.ArgumentNotNull(context, "context");
			IBuilderContext builderContext = context.CloneForNewBuild(this.typeToBuild, null);
			return builderContext.Strategies.ExecuteBuildUp(builderContext);
		}

		// Token: 0x04000033 RID: 51
		private Type typeToBuild;
	}
}
