using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.Unity.ObjectBuilder
{
	// Token: 0x02000024 RID: 36
	public class DefaultUnityConstructorSelectorPolicy : ConstructorSelectorPolicyBase<InjectionConstructorAttribute>
	{
		// Token: 0x060000CE RID: 206 RVA: 0x00003408 File Offset: 0x00002408
		protected override IDependencyResolverPolicy CreateResolver(ParameterInfo param)
		{
			List<DependencyResolutionAttribute> list = new List<DependencyResolutionAttribute>(Sequence.OfType<DependencyResolutionAttribute>(param.GetCustomAttributes(false)));
			if (list.Count > 0)
			{
				return list[0].CreateResolver(param.ParameterType);
			}
			return new NamedTypeDependencyResolverPolicy(param.ParameterType, null);
		}
	}
}
