using System;
using System.Reflection;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x0200002F RID: 47
	public class PropertySelectorPolicy<TResolutionAttribute> : PropertySelectorBase<TResolutionAttribute> where TResolutionAttribute : Attribute
	{
		// Token: 0x060000C3 RID: 195 RVA: 0x00004143 File Offset: 0x00003143
		protected override IDependencyResolverPolicy CreateResolver(PropertyInfo property)
		{
			return new FixedTypeResolverPolicy(property.PropertyType);
		}
	}
}
