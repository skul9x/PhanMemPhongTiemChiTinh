using System;
using System.Reflection;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x0200002B RID: 43
	public class MethodSelectorPolicy<TMarkerAttribute> : MethodSelectorPolicyBase<TMarkerAttribute> where TMarkerAttribute : Attribute
	{
		// Token: 0x060000BA RID: 186 RVA: 0x00003EC9 File Offset: 0x00002EC9
		protected override IDependencyResolverPolicy CreateResolver(ParameterInfo parameter)
		{
			return new FixedTypeResolverPolicy(parameter.ParameterType);
		}
	}
}
