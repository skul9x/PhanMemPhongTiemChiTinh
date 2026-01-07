using System;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x02000013 RID: 19
	public class BuildKeyMappingPolicy : IBuildKeyMappingPolicy, IBuilderPolicy
	{
		// Token: 0x06000062 RID: 98 RVA: 0x000027F5 File Offset: 0x000017F5
		public BuildKeyMappingPolicy(object newBuildKey)
		{
			this.newBuildKey = newBuildKey;
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00002804 File Offset: 0x00001804
		public object Map(object buildKey)
		{
			return this.newBuildKey;
		}

		// Token: 0x04000017 RID: 23
		private readonly object newBuildKey;
	}
}
