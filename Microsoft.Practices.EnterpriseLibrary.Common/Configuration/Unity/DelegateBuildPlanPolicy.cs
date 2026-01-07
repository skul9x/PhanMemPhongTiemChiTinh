using System;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Unity
{
	// Token: 0x020000A7 RID: 167
	public sealed class DelegateBuildPlanPolicy : IBuildPlanPolicy, IBuilderPolicy
	{
		// Token: 0x060003CC RID: 972 RVA: 0x0000AC1A File Offset: 0x00009C1A
		public DelegateBuildPlanPolicy(Func<IBuilderContext, object> factoryDelegate)
		{
			Guard.ArgumentNotNull(factoryDelegate, "factoryDelegate");
			this.factoryDelegate = factoryDelegate;
		}

		// Token: 0x060003CD RID: 973 RVA: 0x0000AC34 File Offset: 0x00009C34
		void IBuildPlanPolicy.BuildUp(IBuilderContext context)
		{
			if (context.Existing == null)
			{
				context.Existing = this.factoryDelegate(context);
			}
		}

		// Token: 0x04000115 RID: 277
		private readonly Func<IBuilderContext, object> factoryDelegate;
	}
}
