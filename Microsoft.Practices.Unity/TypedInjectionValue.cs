using System;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.Unity
{
	// Token: 0x02000014 RID: 20
	public abstract class TypedInjectionValue : InjectionParameterValue
	{
		// Token: 0x06000062 RID: 98 RVA: 0x00002C68 File Offset: 0x00001C68
		protected TypedInjectionValue(Type parameterType)
		{
			this.parameterReflector = new ReflectionHelper(parameterType);
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000063 RID: 99 RVA: 0x00002C7C File Offset: 0x00001C7C
		public virtual Type ParameterType
		{
			get
			{
				return this.parameterReflector.Type;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000064 RID: 100 RVA: 0x00002C89 File Offset: 0x00001C89
		public override string ParameterTypeName
		{
			get
			{
				return this.parameterReflector.Type.Name;
			}
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00002C9C File Offset: 0x00001C9C
		public override bool MatchesType(Type t)
		{
			Guard.ArgumentNotNull(t, "t");
			ReflectionHelper reflectionHelper = new ReflectionHelper(t);
			if (reflectionHelper.IsOpenGeneric && this.parameterReflector.IsOpenGeneric)
			{
				return reflectionHelper.Type.GetGenericTypeDefinition() == this.parameterReflector.Type.GetGenericTypeDefinition();
			}
			return t.IsAssignableFrom(this.parameterReflector.Type);
		}

		// Token: 0x04000016 RID: 22
		private readonly ReflectionHelper parameterReflector;
	}
}
