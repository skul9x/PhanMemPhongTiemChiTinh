using System;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x02000024 RID: 36
	internal class DynamicMethodBuildPlan : IBuildPlanPolicy, IBuilderPolicy
	{
		// Token: 0x060000A0 RID: 160 RVA: 0x00003527 File Offset: 0x00002527
		public DynamicMethodBuildPlan(DynamicBuildPlanMethod planMethod)
		{
			this.planMethod = planMethod;
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00003536 File Offset: 0x00002536
		public void BuildUp(IBuilderContext context)
		{
			this.planMethod(context);
		}

		// Token: 0x0400002A RID: 42
		private DynamicBuildPlanMethod planMethod;
	}
}
