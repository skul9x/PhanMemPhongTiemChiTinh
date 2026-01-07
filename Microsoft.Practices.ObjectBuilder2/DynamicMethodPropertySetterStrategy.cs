using System;
using System.Globalization;
using System.Reflection;
using System.Reflection.Emit;
using Microsoft.Practices.ObjectBuilder2.Properties;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x02000028 RID: 40
	public class DynamicMethodPropertySetterStrategy : BuilderStrategy
	{
		// Token: 0x060000B1 RID: 177 RVA: 0x00003A40 File Offset: 0x00002A40
		public override void PreBuildUp(IBuilderContext context)
		{
			DynamicBuildPlanGenerationContext dynamicBuildPlanGenerationContext = (DynamicBuildPlanGenerationContext)context.Existing;
			IPropertySelectorPolicy propertySelectorPolicy = context.Policies.Get<IPropertySelectorPolicy>(context.BuildKey);
			LocalBuilder local = dynamicBuildPlanGenerationContext.IL.DeclareLocal(typeof(bool));
			LocalBuilder local2 = dynamicBuildPlanGenerationContext.IL.DeclareLocal(typeof(string));
			dynamicBuildPlanGenerationContext.IL.BeginExceptionBlock();
			foreach (SelectedProperty selectedProperty in propertySelectorPolicy.SelectProperties(context))
			{
				dynamicBuildPlanGenerationContext.IL.Emit(OpCodes.Ldstr, selectedProperty.Property.Name);
				dynamicBuildPlanGenerationContext.IL.Emit(OpCodes.Stloc, local2);
				dynamicBuildPlanGenerationContext.IL.Emit(OpCodes.Ldc_I4_1);
				dynamicBuildPlanGenerationContext.IL.Emit(OpCodes.Stloc, local);
				dynamicBuildPlanGenerationContext.EmitLoadExisting();
				dynamicBuildPlanGenerationContext.EmitResolveDependency(selectedProperty.Property.PropertyType, selectedProperty.Key);
				dynamicBuildPlanGenerationContext.IL.Emit(OpCodes.Ldc_I4_0);
				dynamicBuildPlanGenerationContext.IL.Emit(OpCodes.Stloc, local);
				dynamicBuildPlanGenerationContext.IL.EmitCall(OpCodes.Callvirt, selectedProperty.Property.GetSetMethod(), null);
			}
			dynamicBuildPlanGenerationContext.IL.BeginCatchBlock(typeof(Exception));
			Label label = dynamicBuildPlanGenerationContext.IL.DefineLabel();
			dynamicBuildPlanGenerationContext.IL.Emit(OpCodes.Ldloc, local);
			dynamicBuildPlanGenerationContext.IL.Emit(OpCodes.Brtrue, label);
			dynamicBuildPlanGenerationContext.IL.Emit(OpCodes.Rethrow);
			dynamicBuildPlanGenerationContext.IL.MarkLabel(label);
			dynamicBuildPlanGenerationContext.IL.Emit(OpCodes.Ldloc, local2);
			dynamicBuildPlanGenerationContext.IL.EmitCall(OpCodes.Call, DynamicMethodPropertySetterStrategy.throwOnFailedPropertyValueResolution, null);
			dynamicBuildPlanGenerationContext.IL.EndExceptionBlock();
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00003C28 File Offset: 0x00002C28
		public static void ThrowOnFailedPropertyValueResolution(Exception inner, string propertyName)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.PropertyValueResolutionFailed, new object[]
			{
				propertyName
			}), inner);
		}

		// Token: 0x0400002F RID: 47
		private static MethodInfo throwOnFailedPropertyValueResolution = typeof(DynamicMethodPropertySetterStrategy).GetMethod("ThrowOnFailedPropertyValueResolution");
	}
}
