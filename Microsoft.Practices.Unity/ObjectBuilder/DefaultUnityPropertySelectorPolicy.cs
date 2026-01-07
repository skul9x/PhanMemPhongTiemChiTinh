using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.Unity.ObjectBuilder
{
	// Token: 0x02000026 RID: 38
	public class DefaultUnityPropertySelectorPolicy : PropertySelectorBase<DependencyResolutionAttribute>
	{
		// Token: 0x060000D2 RID: 210 RVA: 0x000034A8 File Offset: 0x000024A8
		protected override IDependencyResolverPolicy CreateResolver(PropertyInfo property)
		{
			List<DependencyResolutionAttribute> list = new List<DependencyResolutionAttribute>(Sequence.OfType<DependencyResolutionAttribute>(property.GetCustomAttributes(typeof(DependencyResolutionAttribute), false)));
			return list[0].CreateResolver(property.PropertyType);
		}
	}
}
