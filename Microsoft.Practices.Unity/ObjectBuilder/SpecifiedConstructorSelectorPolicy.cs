using System;
using System.Reflection;
using Microsoft.Practices.ObjectBuilder2;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.Unity.ObjectBuilder
{
	// Token: 0x0200002B RID: 43
	public class SpecifiedConstructorSelectorPolicy : IConstructorSelectorPolicy, IBuilderPolicy
	{
		// Token: 0x060000E1 RID: 225 RVA: 0x00003632 File Offset: 0x00002632
		public SpecifiedConstructorSelectorPolicy(ConstructorInfo ctor, InjectionParameterValue[] parameterValues)
		{
			this.ctor = ctor;
			this.ctorReflector = new MethodReflectionHelper(ctor);
			this.parameterValues = parameterValues;
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00003654 File Offset: 0x00002654
		public SelectedConstructor SelectConstructor(IBuilderContext context)
		{
			Type type = BuildKey.GetType(context.BuildKey);
			ReflectionHelper reflectionHelper = new ReflectionHelper(this.ctor.DeclaringType);
			SelectedConstructor result;
			if (!this.ctorReflector.MethodHasOpenGenericParameters && !reflectionHelper.IsOpenGeneric)
			{
				result = new SelectedConstructor(this.ctor);
			}
			else
			{
				Type[] closedParameterTypes = this.ctorReflector.GetClosedParameterTypes(type.GetGenericArguments());
				result = new SelectedConstructor(type.GetConstructor(closedParameterTypes));
			}
			SpecifiedMemberSelectorHelper.AddParameterResolvers(type, context.PersistentPolicies, this.parameterValues, result);
			return result;
		}

		// Token: 0x0400002A RID: 42
		private readonly ConstructorInfo ctor;

		// Token: 0x0400002B RID: 43
		private readonly MethodReflectionHelper ctorReflector;

		// Token: 0x0400002C RID: 44
		private readonly InjectionParameterValue[] parameterValues;
	}
}
