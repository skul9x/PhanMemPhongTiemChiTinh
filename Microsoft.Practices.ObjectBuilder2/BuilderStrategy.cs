using System;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x0200000D RID: 13
	public abstract class BuilderStrategy : IBuilderStrategy
	{
		// Token: 0x06000057 RID: 87 RVA: 0x0000277C File Offset: 0x0000177C
		public virtual void PreBuildUp(IBuilderContext context)
		{
		}

		// Token: 0x06000058 RID: 88 RVA: 0x0000277E File Offset: 0x0000177E
		public virtual void PostBuildUp(IBuilderContext context)
		{
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00002780 File Offset: 0x00001780
		public virtual void PreTearDown(IBuilderContext context)
		{
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00002782 File Offset: 0x00001782
		public virtual void PostTearDown(IBuilderContext context)
		{
		}
	}
}
