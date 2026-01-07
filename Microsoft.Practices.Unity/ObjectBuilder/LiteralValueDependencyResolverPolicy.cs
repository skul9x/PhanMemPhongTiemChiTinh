using System;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.Unity.ObjectBuilder
{
	// Token: 0x02000027 RID: 39
	public class LiteralValueDependencyResolverPolicy : IDependencyResolverPolicy, IBuilderPolicy
	{
		// Token: 0x060000D4 RID: 212 RVA: 0x000034EB File Offset: 0x000024EB
		public LiteralValueDependencyResolverPolicy(object dependencyValue)
		{
			this.dependencyValue = dependencyValue;
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x000034FA File Offset: 0x000024FA
		public object Resolve(IBuilderContext context)
		{
			return this.dependencyValue;
		}

		// Token: 0x04000025 RID: 37
		private object dependencyValue;
	}
}
