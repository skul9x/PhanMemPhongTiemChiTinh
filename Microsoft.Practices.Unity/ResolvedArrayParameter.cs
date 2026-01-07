using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Practices.ObjectBuilder2;
using Microsoft.Practices.Unity.Properties;

namespace Microsoft.Practices.Unity
{
	// Token: 0x02000018 RID: 24
	public class ResolvedArrayParameter : TypedInjectionValue
	{
		// Token: 0x06000074 RID: 116 RVA: 0x00002FAD File Offset: 0x00001FAD
		public ResolvedArrayParameter(Type elementType, params object[] elementValues) : this(ResolvedArrayParameter.GetArrayType(elementType), elementType, elementValues)
		{
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00002FC0 File Offset: 0x00001FC0
		protected ResolvedArrayParameter(Type arrayParameterType, Type elementType, params object[] elementValues) : base(arrayParameterType)
		{
			Guard.ArgumentNotNull(elementType, "elementType");
			Guard.ArgumentNotNull(elementValues, "elementValues");
			this.elementType = elementType;
			this.elementValues.AddRange(InjectionParameterValue.ToParameters(elementValues));
			foreach (InjectionParameterValue injectionParameterValue in this.elementValues)
			{
				if (!injectionParameterValue.MatchesType(elementType))
				{
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.TypesAreNotAssignable, new object[]
					{
						elementType,
						injectionParameterValue.ParameterTypeName
					}));
				}
			}
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00003080 File Offset: 0x00002080
		public override IDependencyResolverPolicy GetResolverPolicy(Type typeToBuild)
		{
			Guard.ArgumentNotNull(typeToBuild, "typeToBuild");
			List<IDependencyResolverPolicy> list = new List<IDependencyResolverPolicy>();
			foreach (InjectionParameterValue injectionParameterValue in this.elementValues)
			{
				list.Add(injectionParameterValue.GetResolverPolicy(this.elementType));
			}
			return new ResolvedArrayWithElementsResolverPolicy(this.elementType, list.ToArray());
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00003100 File Offset: 0x00002100
		private static Type GetArrayType(Type elementType)
		{
			Guard.ArgumentNotNull(elementType, "elementType");
			return elementType.MakeArrayType();
		}

		// Token: 0x0400001A RID: 26
		private readonly Type elementType;

		// Token: 0x0400001B RID: 27
		private readonly List<InjectionParameterValue> elementValues = new List<InjectionParameterValue>();
	}
}
