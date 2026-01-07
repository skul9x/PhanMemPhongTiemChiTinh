using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Practices.ObjectBuilder2;
using Microsoft.Practices.Unity.ObjectBuilder;
using Microsoft.Practices.Unity.Properties;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.Unity
{
	// Token: 0x0200000F RID: 15
	public class GenericResolvedArrayParameter : InjectionParameterValue
	{
		// Token: 0x0600003F RID: 63 RVA: 0x0000262F File Offset: 0x0000162F
		public GenericResolvedArrayParameter(string genericParameterName, params object[] elementValues)
		{
			Microsoft.Practices.Unity.Utility.Guard.ArgumentNotNull(genericParameterName, "genericParameterName");
			this.genericParameterName = genericParameterName;
			this.elementValues.AddRange(InjectionParameterValue.ToParameters(elementValues));
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000040 RID: 64 RVA: 0x00002665 File Offset: 0x00001665
		public override string ParameterTypeName
		{
			get
			{
				return this.genericParameterName + "[]";
			}
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00002678 File Offset: 0x00001678
		public override bool MatchesType(Type t)
		{
			Microsoft.Practices.Unity.Utility.Guard.ArgumentNotNull(t, "t");
			if (!t.IsArray || t.GetArrayRank() != 1)
			{
				return false;
			}
			Type elementType = t.GetElementType();
			return elementType.IsGenericParameter && elementType.Name == this.genericParameterName;
		}

		// Token: 0x06000042 RID: 66 RVA: 0x000026C8 File Offset: 0x000016C8
		public override IDependencyResolverPolicy GetResolverPolicy(Type typeToBuild)
		{
			this.GuardTypeToBuildIsGeneric(typeToBuild);
			this.GuardTypeToBuildHasMatchingGenericParameter(typeToBuild);
			Type namedGenericParameter = new ReflectionHelper(typeToBuild).GetNamedGenericParameter(this.genericParameterName);
			if (this.elementValues.Count == 0)
			{
				return new NamedTypeDependencyResolverPolicy(namedGenericParameter.MakeArrayType(), null);
			}
			List<IDependencyResolverPolicy> list = new List<IDependencyResolverPolicy>();
			foreach (InjectionParameterValue injectionParameterValue in this.elementValues)
			{
				list.Add(injectionParameterValue.GetResolverPolicy(typeToBuild));
			}
			return new ResolvedArrayWithElementsResolverPolicy(namedGenericParameter, list.ToArray());
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00002770 File Offset: 0x00001770
		private void GuardTypeToBuildIsGeneric(Type typeToBuild)
		{
			if (!typeToBuild.IsGenericType)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.NotAGenericType, new object[]
				{
					typeToBuild.Name,
					this.genericParameterName
				}));
			}
		}

		// Token: 0x06000044 RID: 68 RVA: 0x000027B4 File Offset: 0x000017B4
		private void GuardTypeToBuildHasMatchingGenericParameter(Type typeToBuild)
		{
			foreach (Type type in typeToBuild.GetGenericTypeDefinition().GetGenericArguments())
			{
				if (type.Name == this.genericParameterName)
				{
					return;
				}
			}
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.NoMatchingGenericArgument, new object[]
			{
				typeToBuild.Name,
				this.genericParameterName
			}));
		}

		// Token: 0x0400000D RID: 13
		private readonly string genericParameterName;

		// Token: 0x0400000E RID: 14
		private readonly List<InjectionParameterValue> elementValues = new List<InjectionParameterValue>();
	}
}
