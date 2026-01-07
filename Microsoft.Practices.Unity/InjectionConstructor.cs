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
	// Token: 0x02000012 RID: 18
	public class InjectionConstructor : InjectionMember
	{
		// Token: 0x0600004F RID: 79 RVA: 0x000028FD File Offset: 0x000018FD
		public InjectionConstructor(params object[] parameterValues)
		{
			this.parameterValues = Sequence.ToList<InjectionParameterValue>(InjectionParameterValue.ToParameters(parameterValues));
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00002918 File Offset: 0x00001918
		public override void AddPolicies(Type typeToCreate, string name, IPolicyList policies)
		{
			ConstructorInfo ctor = this.FindConstructor(typeToCreate);
			policies.Set<IConstructorSelectorPolicy>(new SpecifiedConstructorSelectorPolicy(ctor, this.parameterValues.ToArray()), new NamedTypeBuildKey(typeToCreate, name));
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00002958 File Offset: 0x00001958
		private ConstructorInfo FindConstructor(Type typeToCreate)
		{
			ParameterMatcher parameterMatcher = new ParameterMatcher(this.parameterValues);
			foreach (ConstructorInfo constructorInfo in typeToCreate.GetConstructors())
			{
				if (parameterMatcher.Matches(constructorInfo.GetParameters()))
				{
					return constructorInfo;
				}
			}
			string text = Sequence.ToString<InjectionParameterValue>(this.parameterValues, ", ", (InjectionParameterValue parameter) => parameter.ParameterTypeName);
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.NoSuchConstructor, new object[]
			{
				typeToCreate.FullName,
				text
			}));
		}

		// Token: 0x0400000F RID: 15
		private readonly List<InjectionParameterValue> parameterValues;

		// Token: 0x04000010 RID: 16
		[CompilerGenerated]
		private static Converter<InjectionParameterValue, string> <>9__CachedAnonymousMethodDelegate1;
	}
}
