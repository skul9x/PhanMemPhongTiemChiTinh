using System;
using System.Globalization;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using Microsoft.Practices.ObjectBuilder2.Properties;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x02000027 RID: 39
	public class DynamicMethodCallStrategy : BuilderStrategy
	{
		// Token: 0x060000A6 RID: 166 RVA: 0x000035D0 File Offset: 0x000025D0
		public override void PreBuildUp(IBuilderContext context)
		{
			DynamicBuildPlanGenerationContext dynamicBuildPlanGenerationContext = (DynamicBuildPlanGenerationContext)context.Existing;
			IMethodSelectorPolicy methodSelectorPolicy = context.Policies.Get<IMethodSelectorPolicy>(context.BuildKey);
			LocalBuilder local = dynamicBuildPlanGenerationContext.IL.DeclareLocal(typeof(string));
			LocalBuilder local2 = dynamicBuildPlanGenerationContext.IL.DeclareLocal(typeof(string));
			dynamicBuildPlanGenerationContext.IL.BeginExceptionBlock();
			foreach (SelectedMethod selectedMethod in methodSelectorPolicy.SelectMethods(context))
			{
				dynamicBuildPlanGenerationContext.IL.Emit(OpCodes.Ldstr, DynamicMethodCallStrategy.GetMethodSignature(selectedMethod.Method));
				dynamicBuildPlanGenerationContext.IL.Emit(OpCodes.Stloc, local);
				dynamicBuildPlanGenerationContext.IL.Emit(OpCodes.Ldnull);
				dynamicBuildPlanGenerationContext.IL.Emit(OpCodes.Stloc, local2);
				DynamicMethodCallStrategy.GuardMethodIsNotOpenGeneric(selectedMethod.Method);
				DynamicMethodCallStrategy.GuardMethodHasNoOutParams(selectedMethod.Method);
				DynamicMethodCallStrategy.GuardMethodHasNoRefParams(selectedMethod.Method);
				ParameterInfo[] parameters = selectedMethod.Method.GetParameters();
				dynamicBuildPlanGenerationContext.EmitLoadExisting();
				int num = 0;
				foreach (string key in selectedMethod.GetParameterKeys())
				{
					dynamicBuildPlanGenerationContext.IL.Emit(OpCodes.Ldstr, parameters[num].Name);
					dynamicBuildPlanGenerationContext.IL.Emit(OpCodes.Stloc, local2);
					dynamicBuildPlanGenerationContext.EmitResolveDependency(parameters[num].ParameterType, key);
					num++;
				}
				dynamicBuildPlanGenerationContext.IL.Emit(OpCodes.Ldnull);
				dynamicBuildPlanGenerationContext.IL.Emit(OpCodes.Stloc, local2);
				dynamicBuildPlanGenerationContext.IL.EmitCall(OpCodes.Callvirt, selectedMethod.Method, null);
				if (selectedMethod.Method.ReturnType != typeof(void))
				{
					dynamicBuildPlanGenerationContext.IL.Emit(OpCodes.Pop);
				}
			}
			dynamicBuildPlanGenerationContext.IL.BeginCatchBlock(typeof(Exception));
			Label label = dynamicBuildPlanGenerationContext.IL.DefineLabel();
			dynamicBuildPlanGenerationContext.IL.Emit(OpCodes.Ldloc, local2);
			dynamicBuildPlanGenerationContext.IL.Emit(OpCodes.Brtrue, label);
			dynamicBuildPlanGenerationContext.IL.Emit(OpCodes.Rethrow);
			dynamicBuildPlanGenerationContext.IL.MarkLabel(label);
			dynamicBuildPlanGenerationContext.IL.Emit(OpCodes.Ldloc, local);
			dynamicBuildPlanGenerationContext.IL.Emit(OpCodes.Ldloc, local2);
			dynamicBuildPlanGenerationContext.IL.EmitCall(OpCodes.Call, DynamicMethodCallStrategy.throwOnParameterResolveFailed, null);
			dynamicBuildPlanGenerationContext.IL.EndExceptionBlock();
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x0000387C File Offset: 0x0000287C
		private static void GuardMethodIsNotOpenGeneric(MethodInfo method)
		{
			if (method.IsGenericMethodDefinition)
			{
				DynamicMethodCallStrategy.ThrowIllegalInjectionMethod(Resources.CannotInjectOpenGenericMethod, method);
			}
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00003899 File Offset: 0x00002899
		private static void GuardMethodHasNoOutParams(MethodInfo method)
		{
			if (Sequence.Exists<ParameterInfo>(method.GetParameters(), (ParameterInfo param) => param.IsOut))
			{
				DynamicMethodCallStrategy.ThrowIllegalInjectionMethod(Resources.CannotInjectMethodWithOutParam, method);
			}
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x000038DD File Offset: 0x000028DD
		private static void GuardMethodHasNoRefParams(MethodInfo method)
		{
			if (Sequence.Exists<ParameterInfo>(method.GetParameters(), (ParameterInfo param) => param.ParameterType.IsByRef))
			{
				DynamicMethodCallStrategy.ThrowIllegalInjectionMethod(Resources.CannotInjectMethodWithOutParam, method);
			}
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00003914 File Offset: 0x00002914
		private static void ThrowIllegalInjectionMethod(string format, MethodInfo method)
		{
			throw new IllegalInjectionMethodException(string.Format(CultureInfo.CurrentCulture, format, new object[]
			{
				method.DeclaringType.Name,
				method.Name
			}));
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00003950 File Offset: 0x00002950
		public static void ThrowOnParameterResolveFailed(Exception inner, string methodName, string parameterName)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.MethodParameterResolutionFailed, new object[]
			{
				methodName,
				parameterName
			}), inner);
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00003984 File Offset: 0x00002984
		private static string GetMethodSignature(MethodBase method)
		{
			string fullName = method.DeclaringType.FullName;
			string name = method.Name;
			ParameterInfo[] parameters = method.GetParameters();
			string[] array = new string[parameters.Length];
			for (int i = 0; i < parameters.Length; i++)
			{
				array[i] = parameters[i].ParameterType.FullName + " " + parameters[i].Name;
			}
			return string.Format(CultureInfo.CurrentCulture, "{0}.{1}({2})", new object[]
			{
				fullName,
				name,
				string.Join(", ", array)
			});
		}

		// Token: 0x0400002C RID: 44
		private static MethodInfo throwOnParameterResolveFailed = typeof(DynamicMethodCallStrategy).GetMethod("ThrowOnParameterResolveFailed");

		// Token: 0x0400002D RID: 45
		[CompilerGenerated]
		private static Predicate<ParameterInfo> <>9__CachedAnonymousMethodDelegate1;

		// Token: 0x0400002E RID: 46
		[CompilerGenerated]
		private static Predicate<ParameterInfo> <>9__CachedAnonymousMethodDelegate3;
	}
}
