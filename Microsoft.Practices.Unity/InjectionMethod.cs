using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.Practices.ObjectBuilder2;
using Microsoft.Practices.Unity.ObjectBuilder;
using Microsoft.Practices.Unity.Properties;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.Unity
{
	// Token: 0x02000013 RID: 19
	public class InjectionMethod : InjectionMember
	{
		// Token: 0x06000053 RID: 83 RVA: 0x00002A01 File Offset: 0x00001A01
		public InjectionMethod(string methodName, params object[] methodParameters)
		{
			this.methodName = methodName;
			this.methodParameters = Sequence.ToList<InjectionParameterValue>(InjectionParameterValue.ToParameters(methodParameters));
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00002A24 File Offset: 0x00001A24
		public override void AddPolicies(Type typeToCreate, string name, IPolicyList policies)
		{
			MethodInfo method = this.FindMethod(typeToCreate);
			this.ValidateMethodCanBeInjected(method, typeToCreate);
			SpecifiedMethodsSelectorPolicy selectorPolicy = InjectionMethod.GetSelectorPolicy(policies, typeToCreate, name);
			selectorPolicy.AddMethodAndParameters(method, this.methodParameters);
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00002A57 File Offset: 0x00001A57
		protected virtual bool MethodNameMatches(MemberInfo targetMethod, string nameToMatch)
		{
			return targetMethod.Name == nameToMatch;
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00002A68 File Offset: 0x00001A68
		private MethodInfo FindMethod(Type typeToCreate)
		{
			ParameterMatcher parameterMatcher = new ParameterMatcher(this.methodParameters);
			foreach (MethodInfo methodInfo in typeToCreate.GetMethods())
			{
				if (this.MethodNameMatches(methodInfo, this.methodName) && parameterMatcher.Matches(methodInfo.GetParameters()))
				{
					return methodInfo;
				}
			}
			return null;
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00002AC3 File Offset: 0x00001AC3
		private void ValidateMethodCanBeInjected(MethodInfo method, Type typeToCreate)
		{
			this.GuardMethodNotNull(method, typeToCreate);
			this.GuardMethodNotStatic(method, typeToCreate);
			this.GuardMethodNotGeneric(method, typeToCreate);
			this.GuardMethodHasNoOutParams(method, typeToCreate);
			this.GuardMethodHasNoRefParams(method, typeToCreate);
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00002AED File Offset: 0x00001AED
		private void GuardMethodNotNull(MethodInfo info, Type typeToCreate)
		{
			if (info == null)
			{
				this.ThrowIllegalInjectionMethod(Resources.NoSuchMethod, typeToCreate);
			}
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00002AFE File Offset: 0x00001AFE
		private void GuardMethodNotStatic(MethodInfo info, Type typeToCreate)
		{
			if (info.IsStatic)
			{
				this.ThrowIllegalInjectionMethod(Resources.CannotInjectStaticMethod, typeToCreate);
			}
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00002B14 File Offset: 0x00001B14
		private void GuardMethodNotGeneric(MethodInfo info, Type typeToCreate)
		{
			if (info.IsGenericMethodDefinition)
			{
				this.ThrowIllegalInjectionMethod(Resources.CannotInjectGenericMethod, typeToCreate);
			}
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00002B32 File Offset: 0x00001B32
		private void GuardMethodHasNoOutParams(MethodInfo info, Type typeToCreate)
		{
			if (Sequence.Exists<ParameterInfo>(info.GetParameters(), (ParameterInfo param) => param.IsOut))
			{
				this.ThrowIllegalInjectionMethod(Resources.CannotInjectMethodWithOutParams, typeToCreate);
			}
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00002B77 File Offset: 0x00001B77
		private void GuardMethodHasNoRefParams(MethodInfo info, Type typeToCreate)
		{
			if (Sequence.Exists<ParameterInfo>(info.GetParameters(), (ParameterInfo param) => param.ParameterType.IsByRef))
			{
				this.ThrowIllegalInjectionMethod(Resources.CannotInjectMethodWithRefParams, typeToCreate);
			}
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00002BB8 File Offset: 0x00001BB8
		private void ThrowIllegalInjectionMethod(string message, Type typeToCreate)
		{
			IFormatProvider currentCulture = CultureInfo.CurrentCulture;
			object[] array = new object[3];
			array[0] = typeToCreate.Name;
			array[1] = this.methodName;
			array[2] = Sequence.ToString<InjectionParameterValue>(this.methodParameters, ", ", (InjectionParameterValue value) => value.ParameterTypeName);
			throw new InvalidOperationException(string.Format(currentCulture, message, array));
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00002C20 File Offset: 0x00001C20
		private static SpecifiedMethodsSelectorPolicy GetSelectorPolicy(IPolicyList policies, Type typeToCreate, string name)
		{
			NamedTypeBuildKey namedTypeBuildKey = new NamedTypeBuildKey(typeToCreate, name);
			IMethodSelectorPolicy methodSelectorPolicy = policies.GetNoDefault<IMethodSelectorPolicy>(namedTypeBuildKey, false);
			if (methodSelectorPolicy == null || !(methodSelectorPolicy is SpecifiedMethodsSelectorPolicy))
			{
				methodSelectorPolicy = new SpecifiedMethodsSelectorPolicy();
				policies.Set<IMethodSelectorPolicy>(methodSelectorPolicy, namedTypeBuildKey);
			}
			return (SpecifiedMethodsSelectorPolicy)methodSelectorPolicy;
		}

		// Token: 0x04000011 RID: 17
		private readonly string methodName;

		// Token: 0x04000012 RID: 18
		private readonly List<InjectionParameterValue> methodParameters;

		// Token: 0x04000013 RID: 19
		[CompilerGenerated]
		private static Predicate<ParameterInfo> <>9__CachedAnonymousMethodDelegate1;

		// Token: 0x04000014 RID: 20
		[CompilerGenerated]
		private static Predicate<ParameterInfo> <>9__CachedAnonymousMethodDelegate3;

		// Token: 0x04000015 RID: 21
		[CompilerGenerated]
		private static Converter<InjectionParameterValue, string> <>9__CachedAnonymousMethodDelegate5;
	}
}
