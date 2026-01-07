using System;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x02000025 RID: 37
	public interface IBuildPlanCreatorPolicy : IBuilderPolicy
	{
		// Token: 0x060000A2 RID: 162
		IBuildPlanPolicy CreatePlan(IBuilderContext context, object buildKey);
	}
}
