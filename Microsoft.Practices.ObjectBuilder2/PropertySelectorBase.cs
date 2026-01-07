using System;
using System.Collections.Generic;
using System.Reflection;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x0200002E RID: 46
	public abstract class PropertySelectorBase<TResolutionAttribute> : IPropertySelectorPolicy, IBuilderPolicy where TResolutionAttribute : Attribute
	{
		// Token: 0x060000BF RID: 191 RVA: 0x000040C8 File Offset: 0x000030C8
		public virtual IEnumerable<SelectedProperty> SelectProperties(IBuilderContext context)
		{
			PropertySelectorBase<TResolutionAttribute>.<SelectProperties>d__0 <SelectProperties>d__ = new PropertySelectorBase<TResolutionAttribute>.<SelectProperties>d__0(-2);
			<SelectProperties>d__.<>4__this = this;
			<SelectProperties>d__.<>3__context = context;
			return <SelectProperties>d__;
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x000040EC File Offset: 0x000030EC
		private SelectedProperty CreateSelectedProperty(IBuilderContext context, PropertyInfo property)
		{
			string text = Guid.NewGuid().ToString();
			SelectedProperty result = new SelectedProperty(property, text);
			context.PersistentPolicies.Set<IDependencyResolverPolicy>(this.CreateResolver(property), text);
			DependencyResolverTrackerPolicy.TrackKey(context.PersistentPolicies, context.BuildKey, text);
			return result;
		}

		// Token: 0x060000C1 RID: 193
		protected abstract IDependencyResolverPolicy CreateResolver(PropertyInfo property);
	}
}
