using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.Practices.ObjectBuilder2;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.Unity.ObjectBuilder
{
	// Token: 0x0200002D RID: 45
	public class SpecifiedMethodsSelectorPolicy : IMethodSelectorPolicy, IBuilderPolicy
	{
		// Token: 0x060000E4 RID: 228 RVA: 0x00003740 File Offset: 0x00002740
		public void AddMethodAndParameters(MethodInfo method, IEnumerable<InjectionParameterValue> parameters)
		{
			this.methods.Add(Pair.Make<MethodInfo, IEnumerable<InjectionParameterValue>>(method, parameters));
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x000039CC File Offset: 0x000029CC
		public IEnumerable<SelectedMethod> SelectMethods(IBuilderContext context)
		{
			SpecifiedMethodsSelectorPolicy.<SelectMethods>d__0 <SelectMethods>d__ = new SpecifiedMethodsSelectorPolicy.<SelectMethods>d__0(-2);
			<SelectMethods>d__.<>4__this = this;
			<SelectMethods>d__.<>3__context = context;
			return <SelectMethods>d__;
		}

		// Token: 0x0400002D RID: 45
		private readonly List<Pair<MethodInfo, IEnumerable<InjectionParameterValue>>> methods = new List<Pair<MethodInfo, IEnumerable<InjectionParameterValue>>>();
	}
}
