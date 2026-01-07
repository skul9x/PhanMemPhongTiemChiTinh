using System;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x0200000E RID: 14
	public class BuilderAwareStrategy : BuilderStrategy
	{
		// Token: 0x0600005C RID: 92 RVA: 0x0000278C File Offset: 0x0000178C
		public override void PreBuildUp(IBuilderContext context)
		{
			Guard.ArgumentNotNull(context, "context");
			IBuilderAware builderAware = context.Existing as IBuilderAware;
			if (builderAware != null)
			{
				builderAware.OnBuiltUp(context.BuildKey);
			}
		}

		// Token: 0x0600005D RID: 93 RVA: 0x000027C0 File Offset: 0x000017C0
		public override void PreTearDown(IBuilderContext context)
		{
			Guard.ArgumentNotNull(context, "context");
			IBuilderAware builderAware = context.Existing as IBuilderAware;
			if (builderAware != null)
			{
				builderAware.OnTearingDown();
			}
		}
	}
}
