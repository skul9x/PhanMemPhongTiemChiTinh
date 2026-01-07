using System;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Unity
{
	// Token: 0x020000AA RID: 170
	public sealed class FixedConstructorSelectorPolicy : IConstructorSelectorPolicy, IBuilderPolicy
	{
		// Token: 0x060003D8 RID: 984 RVA: 0x0000AF07 File Offset: 0x00009F07
		public FixedConstructorSelectorPolicy(SelectedConstructor selectedConstructor)
		{
			Guard.ArgumentNotNull(selectedConstructor, "selectedConstructor");
			this.selectedConstructor = selectedConstructor;
		}

		// Token: 0x060003D9 RID: 985 RVA: 0x0000AF21 File Offset: 0x00009F21
		SelectedConstructor IConstructorSelectorPolicy.SelectConstructor(IBuilderContext context)
		{
			return this.selectedConstructor;
		}

		// Token: 0x04000117 RID: 279
		private readonly SelectedConstructor selectedConstructor;
	}
}
