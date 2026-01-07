using System;
using Microsoft.Practices.ObjectBuilder2;
using Microsoft.Practices.Unity.ObjectBuilder;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.Unity
{
	// Token: 0x02000030 RID: 48
	public class ResolvedParameter : TypedInjectionValue
	{
		// Token: 0x060000F0 RID: 240 RVA: 0x00003DAF File Offset: 0x00002DAF
		public ResolvedParameter(Type parameterType) : this(parameterType, null)
		{
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x00003DB9 File Offset: 0x00002DB9
		public ResolvedParameter(Type parameterType, string name) : base(parameterType)
		{
			this.name = name;
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x00003DCC File Offset: 0x00002DCC
		public override IDependencyResolverPolicy GetResolverPolicy(Type typeToBuild)
		{
			Microsoft.Practices.Unity.Utility.Guard.ArgumentNotNull(typeToBuild, "typeToBuild");
			ReflectionHelper reflectionHelper = new ReflectionHelper(this.ParameterType);
			Type type = reflectionHelper.Type;
			if (reflectionHelper.IsOpenGeneric)
			{
				type = reflectionHelper.GetClosedParameterType(typeToBuild.GetGenericArguments());
			}
			return new NamedTypeDependencyResolverPolicy(type, this.name);
		}

		// Token: 0x04000031 RID: 49
		private readonly string name;
	}
}
