using System;
using System.Collections.Generic;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.Unity.ObjectBuilder
{
	// Token: 0x0200002C RID: 44
	public static class SpecifiedMemberSelectorHelper
	{
		// Token: 0x060000E3 RID: 227 RVA: 0x000036D4 File Offset: 0x000026D4
		public static void AddParameterResolvers(Type typeToBuild, IPolicyList policies, IEnumerable<InjectionParameterValue> parameterValues, SelectedMemberWithParameters result)
		{
			foreach (InjectionParameterValue injectionParameterValue in parameterValues)
			{
				string text = Guid.NewGuid().ToString();
				policies.Set<IDependencyResolverPolicy>(injectionParameterValue.GetResolverPolicy(typeToBuild), text);
				result.AddParameterKey(text);
			}
		}
	}
}
