using System;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x02000026 RID: 38
	public class DynamicMethodBuildPlanCreatorPolicy : IBuildPlanCreatorPolicy, IBuilderPolicy
	{
		// Token: 0x060000A3 RID: 163 RVA: 0x00003544 File Offset: 0x00002544
		public DynamicMethodBuildPlanCreatorPolicy(IStagedStrategyChain strategies)
		{
			this.strategies = strategies;
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00003554 File Offset: 0x00002554
		public IBuildPlanPolicy CreatePlan(IBuilderContext context, object buildKey)
		{
			IDynamicBuilderMethodCreatorPolicy builderMethodCreator = context.Policies.Get<IDynamicBuilderMethodCreatorPolicy>(context.BuildKey);
			DynamicBuildPlanGenerationContext dynamicBuildPlanGenerationContext = new DynamicBuildPlanGenerationContext(BuildKey.GetType(buildKey), builderMethodCreator);
			IBuilderContext context2 = this.GetContext(context, buildKey, dynamicBuildPlanGenerationContext);
			context2.Strategies.ExecuteBuildUp(context2);
			return new DynamicMethodBuildPlan(dynamicBuildPlanGenerationContext.GetBuildMethod());
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x000035A2 File Offset: 0x000025A2
		private IBuilderContext GetContext(IBuilderContext originalContext, object buildKey, DynamicBuildPlanGenerationContext ilContext)
		{
			return new BuilderContext(this.strategies.MakeStrategyChain(), originalContext.Locator, originalContext.Lifetime, originalContext.PersistentPolicies, originalContext.Policies, buildKey, ilContext);
		}

		// Token: 0x0400002B RID: 43
		private IStagedStrategyChain strategies;
	}
}
