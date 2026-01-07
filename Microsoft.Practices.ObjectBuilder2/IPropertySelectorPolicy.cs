using System;
using System.Collections.Generic;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x0200002D RID: 45
	public interface IPropertySelectorPolicy : IBuilderPolicy
	{
		// Token: 0x060000BE RID: 190
		IEnumerable<SelectedProperty> SelectProperties(IBuilderContext context);
	}
}
