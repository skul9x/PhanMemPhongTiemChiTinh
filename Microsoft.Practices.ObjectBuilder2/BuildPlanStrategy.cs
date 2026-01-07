using System;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x02000016 RID: 22
	public class BuildPlanStrategy : BuilderStrategy
	{
		// Token: 0x0600006A RID: 106 RVA: 0x00002948 File Offset: 0x00001948
		public override void PreBuildUp(IBuilderContext context)
		{
			IBuildPlanPolicy buildPlanPolicy = context.Policies.Get<IBuildPlanPolicy>(context.BuildKey);
			if (buildPlanPolicy == null)
			{
				IBuildPlanCreatorPolicy buildPlanCreatorPolicy = context.Policies.Get<IBuildPlanCreatorPolicy>(context.BuildKey);
				if (buildPlanCreatorPolicy != null)
				{
					buildPlanPolicy = buildPlanCreatorPolicy.CreatePlan(context, context.BuildKey);
					context.PersistentPolicies.Set<IBuildPlanPolicy>(buildPlanPolicy, context.BuildKey);
				}
			}
			if (buildPlanPolicy != null)
			{
				buildPlanPolicy.BuildUp(context);
			}
		}
	}
}
