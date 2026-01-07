using System;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x02000033 RID: 51
	public interface IDependencyResolverPolicy : IBuilderPolicy
	{
		// Token: 0x060000D0 RID: 208
		object Resolve(IBuilderContext context);
	}
}
