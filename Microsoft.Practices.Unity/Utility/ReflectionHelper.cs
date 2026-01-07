using System;
using System.Reflection;

namespace Microsoft.Practices.Unity.Utility
{
	// Token: 0x0200003F RID: 63
	public class ReflectionHelper
	{
		// Token: 0x06000181 RID: 385 RVA: 0x000059C3 File Offset: 0x000049C3
		public ReflectionHelper(Type typeToReflect)
		{
			this.t = typeToReflect;
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000182 RID: 386 RVA: 0x000059D2 File Offset: 0x000049D2
		public Type Type
		{
			get
			{
				return this.t;
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000183 RID: 387 RVA: 0x000059DA File Offset: 0x000049DA
		public bool IsGenericType
		{
			get
			{
				return this.t.IsGenericType;
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000184 RID: 388 RVA: 0x000059E7 File Offset: 0x000049E7
		public bool IsOpenGeneric
		{
			get
			{
				return this.t.IsGenericType && this.t.ContainsGenericParameters;
			}
		}

		// Token: 0x06000185 RID: 389 RVA: 0x00005A04 File Offset: 0x00004A04
		public static bool MethodHasOpenGenericParameters(MethodBase method)
		{
			Guard.ArgumentNotNull(method, "method");
			foreach (ParameterInfo parameterInfo in method.GetParameters())
			{
				ReflectionHelper reflectionHelper = new ReflectionHelper(parameterInfo.ParameterType);
				if (reflectionHelper.IsOpenGeneric)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000186 RID: 390 RVA: 0x00005A58 File Offset: 0x00004A58
		public Type GetClosedParameterType(Type[] genericArguments)
		{
			if (this.IsOpenGeneric)
			{
				Type[] genericArguments2 = this.Type.GetGenericArguments();
				for (int i = 0; i < genericArguments2.Length; i++)
				{
					genericArguments2[i] = genericArguments[genericArguments2[i].GenericParameterPosition];
				}
				return this.Type.GetGenericTypeDefinition().MakeGenericType(genericArguments2);
			}
			if (this.Type.IsGenericParameter)
			{
				return genericArguments[this.Type.GenericParameterPosition];
			}
			if (!this.Type.IsArray || !this.Type.GetElementType().IsGenericParameter)
			{
				return this.Type;
			}
			int arrayRank;
			if ((arrayRank = this.Type.GetArrayRank()) == 1)
			{
				return genericArguments[this.Type.GetElementType().GenericParameterPosition].MakeArrayType();
			}
			return genericArguments[this.Type.GetElementType().GenericParameterPosition].MakeArrayType(arrayRank);
		}

		// Token: 0x06000187 RID: 391 RVA: 0x00005B28 File Offset: 0x00004B28
		public Type GetNamedGenericParameter(string parameterName)
		{
			Type genericTypeDefinition = this.Type.GetGenericTypeDefinition();
			Type result = null;
			int num = -1;
			foreach (Type type in genericTypeDefinition.GetGenericArguments())
			{
				if (type.Name == parameterName)
				{
					num = type.GenericParameterPosition;
					break;
				}
			}
			if (num != -1)
			{
				result = this.Type.GetGenericArguments()[num];
			}
			return result;
		}

		// Token: 0x04000054 RID: 84
		private readonly Type t;
	}
}
