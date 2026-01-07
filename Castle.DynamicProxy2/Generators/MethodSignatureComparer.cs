using System;
using System.Collections.Generic;
using System.Reflection;

namespace Castle.DynamicProxy.Generators
{
	// Token: 0x0200004A RID: 74
	public class MethodSignatureComparer : IEqualityComparer<MethodInfo>
	{
		// Token: 0x0600018B RID: 395 RVA: 0x00008BC0 File Offset: 0x00007BC0
		public bool Equals(MethodInfo x, MethodInfo y)
		{
			return (x == null && y == null) || (x != null && y != null && (x.Name == y.Name && this.EqualGenericParameters(x, y) && MethodSignatureComparer.EqualSignatureTypes(x.ReturnType, y.ReturnType)) && this.EqualParameters(x, y));
		}

		// Token: 0x0600018C RID: 396 RVA: 0x00008C18 File Offset: 0x00007C18
		private bool EqualGenericParameters(MethodInfo x, MethodInfo y)
		{
			if (x.IsGenericMethod != y.IsGenericMethod)
			{
				return false;
			}
			if (x.IsGenericMethod)
			{
				Type[] genericArguments = x.GetGenericArguments();
				Type[] genericArguments2 = y.GetGenericArguments();
				if (genericArguments.Length != genericArguments2.Length)
				{
					return false;
				}
				for (int i = 0; i < genericArguments.Length; i++)
				{
					if (genericArguments[i].IsGenericParameter != genericArguments2[i].IsGenericParameter)
					{
						return false;
					}
					if (!genericArguments[i].IsGenericParameter && !genericArguments[i].Equals(genericArguments2[i]))
					{
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x0600018D RID: 397 RVA: 0x00008C94 File Offset: 0x00007C94
		private bool EqualParameters(MethodInfo x, MethodInfo y)
		{
			ParameterInfo[] parameters = x.GetParameters();
			ParameterInfo[] parameters2 = y.GetParameters();
			if (parameters.Length != parameters2.Length)
			{
				return false;
			}
			for (int i = 0; i < parameters.Length; i++)
			{
				if (!MethodSignatureComparer.EqualSignatureTypes(parameters[i].ParameterType, parameters2[i].ParameterType))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600018E RID: 398 RVA: 0x00008CE1 File Offset: 0x00007CE1
		private static bool EqualSignatureTypes(Type x, Type y)
		{
			if (x.IsGenericParameter != y.IsGenericParameter)
			{
				return false;
			}
			if (x.IsGenericParameter)
			{
				if (x.GenericParameterPosition != y.GenericParameterPosition)
				{
					return false;
				}
			}
			else if (!x.Equals(y))
			{
				return false;
			}
			return true;
		}

		// Token: 0x0600018F RID: 399 RVA: 0x00008D17 File Offset: 0x00007D17
		public int GetHashCode(MethodInfo obj)
		{
			return obj.Name.GetHashCode() ^ obj.GetParameters().Length;
		}

		// Token: 0x04000084 RID: 132
		public static readonly MethodSignatureComparer Instance = new MethodSignatureComparer();
	}
}
