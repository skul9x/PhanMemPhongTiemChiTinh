using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.Unity.ObjectBuilder
{
	// Token: 0x02000025 RID: 37
	public class DefaultUnityMethodSelectorPolicy : MethodSelectorPolicyBase<InjectionMethodAttribute>
	{
		// Token: 0x060000D0 RID: 208 RVA: 0x00003458 File Offset: 0x00002458
		protected override IDependencyResolverPolicy CreateResolver(ParameterInfo parameter)
		{
			List<DependencyResolutionAttribute> list = new List<DependencyResolutionAttribute>(Sequence.OfType<DependencyResolutionAttribute>(parameter.GetCustomAttributes(false)));
			if (list.Count > 0)
			{
				return list[0].CreateResolver(parameter.ParameterType);
			}
			return new NamedTypeDependencyResolverPolicy(parameter.ParameterType, null);
		}
	}
}
