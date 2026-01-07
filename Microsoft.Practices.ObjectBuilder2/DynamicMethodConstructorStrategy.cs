using System;
using System.Globalization;
using System.Reflection;
using System.Reflection.Emit;
using Microsoft.Practices.ObjectBuilder2.Properties;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x0200001E RID: 30
	public class DynamicMethodConstructorStrategy : BuilderStrategy
	{
		// Token: 0x0600007F RID: 127 RVA: 0x00002C10 File Offset: 0x00001C10
		public override void PreBuildUp(IBuilderContext context)
		{
			Guard.ArgumentNotNull(context, "context");
			DynamicBuildPlanGenerationContext dynamicBuildPlanGenerationContext = (DynamicBuildPlanGenerationContext)context.Existing;
			IConstructorSelectorPolicy constructorSelectorPolicy = context.Policies.Get<IConstructorSelectorPolicy>(context.BuildKey);
			SelectedConstructor selectedConstructor = constructorSelectorPolicy.SelectConstructor(context);
			Label label = dynamicBuildPlanGenerationContext.IL.DefineLabel();
			dynamicBuildPlanGenerationContext.EmitLoadExisting();
			dynamicBuildPlanGenerationContext.IL.Emit(OpCodes.Ldnull);
			dynamicBuildPlanGenerationContext.IL.Emit(OpCodes.Ceq);
			dynamicBuildPlanGenerationContext.IL.Emit(OpCodes.Brfalse, label);
			dynamicBuildPlanGenerationContext.EmitLoadContext();
			dynamicBuildPlanGenerationContext.IL.EmitCall(OpCodes.Call, DynamicMethodConstructorStrategy.throwForAttemptingToConstructInterface, null);
			if (selectedConstructor != null)
			{
				string str = DynamicMethodConstructorStrategy.CreateSignatureString(selectedConstructor.Constructor);
				LocalBuilder local = dynamicBuildPlanGenerationContext.IL.DeclareLocal(typeof(string));
				ParameterInfo[] parameters = selectedConstructor.Constructor.GetParameters();
				dynamicBuildPlanGenerationContext.IL.BeginExceptionBlock();
				int num = 0;
				foreach (string key in selectedConstructor.GetParameterKeys())
				{
					dynamicBuildPlanGenerationContext.IL.Emit(OpCodes.Ldstr, parameters[num].Name);
					dynamicBuildPlanGenerationContext.IL.Emit(OpCodes.Stloc, local);
					dynamicBuildPlanGenerationContext.EmitResolveDependency(parameters[num].ParameterType, key);
					num++;
				}
				dynamicBuildPlanGenerationContext.IL.Emit(OpCodes.Ldnull);
				dynamicBuildPlanGenerationContext.IL.Emit(OpCodes.Stloc, local);
				dynamicBuildPlanGenerationContext.IL.Emit(OpCodes.Newobj, selectedConstructor.Constructor);
				dynamicBuildPlanGenerationContext.EmitStoreExisting();
				dynamicBuildPlanGenerationContext.IL.BeginCatchBlock(typeof(Exception));
				Label label2 = dynamicBuildPlanGenerationContext.IL.DefineLabel();
				dynamicBuildPlanGenerationContext.IL.Emit(OpCodes.Ldloc, local);
				dynamicBuildPlanGenerationContext.IL.Emit(OpCodes.Ldnull);
				dynamicBuildPlanGenerationContext.IL.Emit(OpCodes.Ceq);
				dynamicBuildPlanGenerationContext.IL.Emit(OpCodes.Brfalse, label2);
				dynamicBuildPlanGenerationContext.IL.Emit(OpCodes.Rethrow);
				dynamicBuildPlanGenerationContext.IL.MarkLabel(label2);
				dynamicBuildPlanGenerationContext.IL.Emit(OpCodes.Ldloc, local);
				dynamicBuildPlanGenerationContext.IL.Emit(OpCodes.Ldstr, str);
				dynamicBuildPlanGenerationContext.EmitLoadContext();
				dynamicBuildPlanGenerationContext.IL.EmitCall(OpCodes.Call, DynamicMethodConstructorStrategy.throwForResolutionFailed, null);
				dynamicBuildPlanGenerationContext.IL.EndExceptionBlock();
			}
			else
			{
				dynamicBuildPlanGenerationContext.EmitLoadContext();
				dynamicBuildPlanGenerationContext.IL.EmitCall(OpCodes.Call, DynamicMethodConstructorStrategy.throwForNullExistingObject, null);
			}
			dynamicBuildPlanGenerationContext.IL.MarkLabel(label);
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00002E90 File Offset: 0x00001E90
		public static void ThrowForNullExistingObject(IBuilderContext context)
		{
			Guard.ArgumentNotNull(context, "context");
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.NoConstructorFound, new object[]
			{
				BuildKey.GetType(context.BuildKey).Name
			}));
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00002ED8 File Offset: 0x00001ED8
		public static void ThrowForResolutionFailed(Exception inner, string parameterName, string constructorSignature, IBuilderContext context)
		{
			Guard.ArgumentNotNull(context, "context");
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ConstructorParameterResolutionFailed, new object[]
			{
				parameterName,
				constructorSignature
			}), inner);
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00002F18 File Offset: 0x00001F18
		public static void ThrowForAttemptingToConstructInterface(IBuilderContext context)
		{
			Guard.ArgumentNotNull(context, "context");
			if (BuildKey.GetType(context.BuildKey).IsInterface)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.CannotConstructInterface, new object[]
				{
					BuildKey.GetType(context.BuildKey),
					context.BuildKey
				}));
			}
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00002F78 File Offset: 0x00001F78
		private static string CreateSignatureString(ConstructorInfo ctor)
		{
			string fullName = ctor.DeclaringType.FullName;
			ParameterInfo[] parameters = ctor.GetParameters();
			string[] array = new string[parameters.Length];
			for (int i = 0; i < parameters.Length; i++)
			{
				array[i] = string.Format(CultureInfo.CurrentCulture, "{0} {1}", new object[]
				{
					parameters[i].ParameterType.FullName,
					parameters[i].Name
				});
			}
			return string.Format(CultureInfo.CurrentCulture, "{0}({1})", new object[]
			{
				fullName,
				string.Join(", ", array)
			});
		}

		// Token: 0x0400001C RID: 28
		private static MethodInfo throwForNullExistingObject = typeof(DynamicMethodConstructorStrategy).GetMethod("ThrowForNullExistingObject");

		// Token: 0x0400001D RID: 29
		private static MethodInfo throwForResolutionFailed = typeof(DynamicMethodConstructorStrategy).GetMethod("ThrowForResolutionFailed");

		// Token: 0x0400001E RID: 30
		private static MethodInfo throwForAttemptingToConstructInterface = typeof(DynamicMethodConstructorStrategy).GetMethod("ThrowForAttemptingToConstructInterface");
	}
}
