using System;
using System.Reflection.Emit;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x0200001F RID: 31
	public interface IDynamicBuilderMethodCreatorPolicy : IBuilderPolicy
	{
		// Token: 0x06000086 RID: 134
		DynamicMethod CreateBuilderMethod(Type typeToBuild, string methodName);
	}
}
