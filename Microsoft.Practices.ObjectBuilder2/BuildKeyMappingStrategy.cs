using System;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x02000014 RID: 20
	public class BuildKeyMappingStrategy : BuilderStrategy
	{
		// Token: 0x06000064 RID: 100 RVA: 0x0000280C File Offset: 0x0000180C
		public override void PreBuildUp(IBuilderContext context)
		{
			IBuildKeyMappingPolicy buildKeyMappingPolicy = context.Policies.Get<IBuildKeyMappingPolicy>(context.BuildKey);
			if (buildKeyMappingPolicy != null)
			{
				context.BuildKey = buildKeyMappingPolicy.Map(context.BuildKey);
			}
		}
	}
}
