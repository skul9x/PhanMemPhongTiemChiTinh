using System;
using System.Collections.Generic;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x02000029 RID: 41
	public interface IMethodSelectorPolicy : IBuilderPolicy
	{
		// Token: 0x060000B5 RID: 181
		IEnumerable<SelectedMethod> SelectMethods(IBuilderContext context);
	}
}
