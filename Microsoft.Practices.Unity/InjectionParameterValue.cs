using System;
using System.Collections.Generic;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.Unity
{
	// Token: 0x0200000D RID: 13
	public abstract class InjectionParameterValue
	{
		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000032 RID: 50
		public abstract string ParameterTypeName { get; }

		// Token: 0x06000033 RID: 51
		public abstract bool MatchesType(Type t);

		// Token: 0x06000034 RID: 52
		public abstract IDependencyResolverPolicy GetResolverPolicy(Type typeToBuild);

		// Token: 0x06000035 RID: 53 RVA: 0x00002498 File Offset: 0x00001498
		public static IEnumerable<InjectionParameterValue> ToParameters(params object[] values)
		{
			InjectionParameterValue.<ToParameters>d__0 <ToParameters>d__ = new InjectionParameterValue.<ToParameters>d__0(-2);
			<ToParameters>d__.<>3__values = values;
			return <ToParameters>d__;
		}

		// Token: 0x06000036 RID: 54 RVA: 0x000024B8 File Offset: 0x000014B8
		public static InjectionParameterValue ToParameter(object value)
		{
			InjectionParameterValue injectionParameterValue = value as InjectionParameterValue;
			if (injectionParameterValue != null)
			{
				return injectionParameterValue;
			}
			Type type = value as Type;
			if (type != null)
			{
				return new ResolvedParameter(type);
			}
			return new InjectionParameter(value);
		}
	}
}
