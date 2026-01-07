using System;
using System.Reflection;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x0200001A RID: 26
	public class ConstructorSelectorPolicy<TInjectionConstructorMarkerAttribute> : ConstructorSelectorPolicyBase<TInjectionConstructorMarkerAttribute> where TInjectionConstructorMarkerAttribute : Attribute
	{
		// Token: 0x06000076 RID: 118 RVA: 0x00002BA2 File Offset: 0x00001BA2
		protected override IDependencyResolverPolicy CreateResolver(ParameterInfo param)
		{
			return new FixedTypeResolverPolicy(param.ParameterType);
		}
	}
}
