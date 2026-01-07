using System;
using System.Collections.Generic;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Unity
{
	// Token: 0x020000AB RID: 171
	public sealed class FixedPropertySelectorPolicy : IPropertySelectorPolicy, IBuilderPolicy
	{
		// Token: 0x060003DA RID: 986 RVA: 0x0000AF29 File Offset: 0x00009F29
		public FixedPropertySelectorPolicy(IEnumerable<SelectedProperty> selectedProperties)
		{
			this.selectedProperties = selectedProperties;
		}

		// Token: 0x060003DB RID: 987 RVA: 0x0000AF38 File Offset: 0x00009F38
		IEnumerable<SelectedProperty> IPropertySelectorPolicy.SelectProperties(IBuilderContext context)
		{
			return this.selectedProperties;
		}

		// Token: 0x04000118 RID: 280
		private readonly IEnumerable<SelectedProperty> selectedProperties;
	}
}
