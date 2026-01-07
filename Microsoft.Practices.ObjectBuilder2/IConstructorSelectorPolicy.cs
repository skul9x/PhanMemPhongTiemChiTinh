using System;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x02000017 RID: 23
	public interface IConstructorSelectorPolicy : IBuilderPolicy
	{
		// Token: 0x0600006C RID: 108
		SelectedConstructor SelectConstructor(IBuilderContext context);
	}
}
