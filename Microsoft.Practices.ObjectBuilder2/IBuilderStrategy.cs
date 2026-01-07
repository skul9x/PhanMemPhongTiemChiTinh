using System;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x0200000C RID: 12
	public interface IBuilderStrategy
	{
		// Token: 0x06000053 RID: 83
		void PreBuildUp(IBuilderContext context);

		// Token: 0x06000054 RID: 84
		void PostBuildUp(IBuilderContext context);

		// Token: 0x06000055 RID: 85
		void PreTearDown(IBuilderContext context);

		// Token: 0x06000056 RID: 86
		void PostTearDown(IBuilderContext context);
	}
}
