using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x02000037 RID: 55
	public interface IStrategyChain : IEnumerable<IBuilderStrategy>, IEnumerable
	{
		// Token: 0x060000E3 RID: 227
		IStrategyChain Reverse();

		// Token: 0x060000E4 RID: 228
		object ExecuteBuildUp(IBuilderContext context);

		// Token: 0x060000E5 RID: 229
		void ExecuteTearDown(IBuilderContext context);
	}
}
