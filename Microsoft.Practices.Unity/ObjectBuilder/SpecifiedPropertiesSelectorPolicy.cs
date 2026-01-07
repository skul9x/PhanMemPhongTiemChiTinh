using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.Practices.ObjectBuilder2;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.Unity.ObjectBuilder
{
	// Token: 0x0200002E RID: 46
	public class SpecifiedPropertiesSelectorPolicy : IPropertySelectorPolicy, IBuilderPolicy
	{
		// Token: 0x060000E7 RID: 231 RVA: 0x00003A03 File Offset: 0x00002A03
		public void AddPropertyAndValue(PropertyInfo property, InjectionParameterValue value)
		{
			this.propertiesAndValues.Add(Pair.Make<PropertyInfo, InjectionParameterValue>(property, value));
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00003C80 File Offset: 0x00002C80
		public IEnumerable<SelectedProperty> SelectProperties(IBuilderContext context)
		{
			SpecifiedPropertiesSelectorPolicy.<SelectProperties>d__0 <SelectProperties>d__ = new SpecifiedPropertiesSelectorPolicy.<SelectProperties>d__0(-2);
			<SelectProperties>d__.<>4__this = this;
			<SelectProperties>d__.<>3__context = context;
			return <SelectProperties>d__;
		}

		// Token: 0x0400002E RID: 46
		private readonly List<Pair<PropertyInfo, InjectionParameterValue>> propertiesAndValues = new List<Pair<PropertyInfo, InjectionParameterValue>>();
	}
}
