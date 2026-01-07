using System;
using System.Reflection;
using System.Reflection.Emit;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x02000021 RID: 33
	public class DynamicBuildPlanGenerationContext
	{
		// Token: 0x0600008A RID: 138 RVA: 0x0000311C File Offset: 0x0000211C
		public DynamicBuildPlanGenerationContext(Type typeToBuild, IDynamicBuilderMethodCreatorPolicy builderMethodCreator)
		{
			Guard.ArgumentNotNull(typeToBuild, "typeToBuild");
			Guard.ArgumentNotNull(builderMethodCreator, "builderMethodCreator");
			this.typeToBuild = typeToBuild;
			this.buildMethod = builderMethodCreator.CreateBuilderMethod(typeToBuild, this.BuildMethodName());
			this.il = this.buildMethod.GetILGenerator();
			this.CreatePreamble();
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x0600008B RID: 139 RVA: 0x00003176 File Offset: 0x00002176
		public ILGenerator IL
		{
			get
			{
				return this.il;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600008C RID: 140 RVA: 0x0000317E File Offset: 0x0000217E
		public Type TypeToBuild
		{
			get
			{
				return this.typeToBuild;
			}
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00003186 File Offset: 0x00002186
		internal DynamicBuildPlanMethod GetBuildMethod()
		{
			this.CreatePostamble();
			return (DynamicBuildPlanMethod)this.buildMethod.CreateDelegate(typeof(DynamicBuildPlanMethod));
		}

		// Token: 0x0600008E RID: 142 RVA: 0x000031A8 File Offset: 0x000021A8
		public void EmitLoadContext()
		{
			this.IL.Emit(OpCodes.Ldarg_0);
		}

		// Token: 0x0600008F RID: 143 RVA: 0x000031BA File Offset: 0x000021BA
		public void EmitLoadBuildKey()
		{
			this.EmitLoadContext();
			this.IL.EmitCall(OpCodes.Callvirt, DynamicBuildPlanGenerationContext.GetBuildKey, null);
		}

		// Token: 0x06000090 RID: 144 RVA: 0x000031D8 File Offset: 0x000021D8
		public void EmitLoadExisting()
		{
			this.IL.Emit(OpCodes.Ldloc, this.existingObjectLocal);
		}

		// Token: 0x06000091 RID: 145 RVA: 0x000031F0 File Offset: 0x000021F0
		public void EmitStoreExisting()
		{
			this.IL.Emit(OpCodes.Stloc, this.existingObjectLocal);
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00003208 File Offset: 0x00002208
		public void EmitLoadTypeOnStack(Type t)
		{
			this.IL.Emit(OpCodes.Ldtoken, t);
			this.IL.EmitCall(OpCodes.Call, DynamicBuildPlanGenerationContext.GetTypeFromHandle, null);
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00003234 File Offset: 0x00002234
		public void EmitResolveDependency(Type dependencyType, string key)
		{
			Guard.ArgumentNotNull(dependencyType, "dependencyType");
			this.EmitLoadContext();
			this.IL.EmitCall(OpCodes.Callvirt, DynamicBuildPlanGenerationContext.GetPoliciesFromContext, null);
			this.EmitLoadTypeOnStack(typeof(IDependencyResolverPolicy));
			this.IL.Emit(OpCodes.Ldstr, key);
			this.IL.EmitCall(OpCodes.Callvirt, DynamicBuildPlanGenerationContext.GetPolicy, null);
			this.IL.Emit(OpCodes.Castclass, typeof(IDependencyResolverPolicy));
			this.EmitLoadContext();
			this.IL.EmitCall(OpCodes.Callvirt, DynamicBuildPlanGenerationContext.ResolveDependency, null);
			if (dependencyType.IsValueType)
			{
				this.IL.Emit(OpCodes.Unbox_Any, dependencyType);
				return;
			}
			this.IL.Emit(OpCodes.Castclass, dependencyType);
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00003300 File Offset: 0x00002300
		public MethodInfo GetPropertyGetter<TImplementor, TProperty>(string name)
		{
			return typeof(TImplementor).GetProperty(name, typeof(TProperty)).GetGetMethod();
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00003321 File Offset: 0x00002321
		public MethodInfo GetMethodInfo<TImplementor>(string name, params Type[] argumentTypes)
		{
			return typeof(TImplementor).GetMethod(name, argumentTypes);
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00003334 File Offset: 0x00002334
		private string BuildMethodName()
		{
			return "BuildUp_" + this.typeToBuild.FullName;
		}

		// Token: 0x06000097 RID: 151 RVA: 0x0000334B File Offset: 0x0000234B
		private static Type[] Types(params Type[] types)
		{
			return types;
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00003350 File Offset: 0x00002350
		private void CreatePreamble()
		{
			this.existingObjectLocal = this.il.DeclareLocal(this.typeToBuild);
			this.EmitLoadContext();
			this.il.EmitCall(OpCodes.Callvirt, DynamicBuildPlanGenerationContext.GetExisting, null);
			this.il.Emit(OpCodes.Castclass, this.typeToBuild);
			this.EmitStoreExisting();
		}

		// Token: 0x06000099 RID: 153 RVA: 0x000033AC File Offset: 0x000023AC
		private void CreatePostamble()
		{
			this.EmitLoadContext();
			this.il.Emit(OpCodes.Ldloc, this.existingObjectLocal);
			this.il.EmitCall(OpCodes.Callvirt, DynamicBuildPlanGenerationContext.SetExisting, null);
			this.il.Emit(OpCodes.Ret);
		}

		// Token: 0x0400001F RID: 31
		private Type typeToBuild;

		// Token: 0x04000020 RID: 32
		private DynamicMethod buildMethod;

		// Token: 0x04000021 RID: 33
		private ILGenerator il;

		// Token: 0x04000022 RID: 34
		private LocalBuilder existingObjectLocal;

		// Token: 0x04000023 RID: 35
		private static readonly MethodInfo GetTypeFromHandle = typeof(Type).GetMethod("GetTypeFromHandle", DynamicBuildPlanGenerationContext.Types(new Type[]
		{
			typeof(RuntimeTypeHandle)
		}));

		// Token: 0x04000024 RID: 36
		private static readonly MethodInfo GetBuildKey = typeof(IBuilderContext).GetProperty("BuildKey").GetGetMethod();

		// Token: 0x04000025 RID: 37
		private static readonly MethodInfo GetExisting = typeof(IBuilderContext).GetProperty("Existing").GetGetMethod();

		// Token: 0x04000026 RID: 38
		private static readonly MethodInfo SetExisting = typeof(IBuilderContext).GetProperty("Existing").GetSetMethod();

		// Token: 0x04000027 RID: 39
		private static readonly MethodInfo GetPoliciesFromContext = typeof(IBuilderContext).GetProperty("Policies").GetGetMethod();

		// Token: 0x04000028 RID: 40
		private static readonly MethodInfo GetPolicy = typeof(IPolicyList).GetMethod("Get", DynamicBuildPlanGenerationContext.Types(new Type[]
		{
			typeof(Type),
			typeof(object)
		}));

		// Token: 0x04000029 RID: 41
		private static readonly MethodInfo ResolveDependency = typeof(IDependencyResolverPolicy).GetMethod("Resolve", DynamicBuildPlanGenerationContext.Types(new Type[]
		{
			typeof(IBuilderContext)
		}));
	}
}
