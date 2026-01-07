using System;
using Microsoft.Practices.ObjectBuilder2;
using Microsoft.Practices.Unity.ObjectBuilder;

namespace Microsoft.Practices.Unity
{
	// Token: 0x02000008 RID: 8
	public class UnityDefaultStrategiesExtension : UnityContainerExtension
	{
		// Token: 0x06000010 RID: 16 RVA: 0x00002159 File Offset: 0x00001159
		protected void SetDynamicBuilderMethodCreatorPolicy()
		{
			base.Context.Policies.SetDefault<IDynamicBuilderMethodCreatorPolicy>(new DefaultDynamicBuilderMethodCreatorPolicy());
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002170 File Offset: 0x00001170
		protected override void Initialize()
		{
			base.Context.Strategies.AddNew<BuildKeyMappingStrategy>(UnityBuildStage.TypeMapping);
			base.Context.Strategies.AddNew<LifetimeStrategy>(UnityBuildStage.Lifetime);
			base.Context.Strategies.AddNew<ArrayResolutionStrategy>(UnityBuildStage.Creation);
			base.Context.Strategies.AddNew<BuildPlanStrategy>(UnityBuildStage.Creation);
			base.Context.BuildPlanStrategies.AddNew<DynamicMethodConstructorStrategy>(UnityBuildStage.Creation);
			base.Context.BuildPlanStrategies.AddNew<DynamicMethodPropertySetterStrategy>(UnityBuildStage.Initialization);
			base.Context.BuildPlanStrategies.AddNew<DynamicMethodCallStrategy>(UnityBuildStage.Initialization);
			base.Context.Policies.SetDefault<IConstructorSelectorPolicy>(new DefaultUnityConstructorSelectorPolicy());
			base.Context.Policies.SetDefault<IPropertySelectorPolicy>(new DefaultUnityPropertySelectorPolicy());
			base.Context.Policies.SetDefault<IMethodSelectorPolicy>(new DefaultUnityMethodSelectorPolicy());
			this.SetDynamicBuilderMethodCreatorPolicy();
			base.Context.Policies.SetDefault<IBuildPlanCreatorPolicy>(new DynamicMethodBuildPlanCreatorPolicy(base.Context.BuildPlanStrategies));
		}
	}
}
