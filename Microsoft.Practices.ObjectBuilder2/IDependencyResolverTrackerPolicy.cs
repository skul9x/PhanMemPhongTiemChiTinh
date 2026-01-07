using System;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x02000031 RID: 49
	public interface IDependencyResolverTrackerPolicy : IBuilderPolicy
	{
		// Token: 0x060000C8 RID: 200
		void AddResolverKey(object key);

		// Token: 0x060000C9 RID: 201
		void RemoveResolvers(IPolicyList policies);
	}
}
