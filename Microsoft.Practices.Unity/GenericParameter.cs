using System;
using System.Globalization;
using Microsoft.Practices.ObjectBuilder2;
using Microsoft.Practices.Unity.ObjectBuilder;
using Microsoft.Practices.Unity.Properties;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.Unity
{
	// Token: 0x0200000E RID: 14
	public class GenericParameter : InjectionParameterValue
	{
		// Token: 0x06000038 RID: 56 RVA: 0x000024F0 File Offset: 0x000014F0
		public GenericParameter(string genericParameterName) : this(genericParameterName, null)
		{
		}

		// Token: 0x06000039 RID: 57 RVA: 0x000024FA File Offset: 0x000014FA
		public GenericParameter(string genericParameterName, string resolutionKey)
		{
			this.genericParameterName = genericParameterName;
			this.resolutionKey = resolutionKey;
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600003A RID: 58 RVA: 0x00002510 File Offset: 0x00001510
		public override string ParameterTypeName
		{
			get
			{
				return this.genericParameterName;
			}
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00002518 File Offset: 0x00001518
		public override bool MatchesType(Type t)
		{
			Microsoft.Practices.Unity.Utility.Guard.ArgumentNotNull(t, "t");
			return t.IsGenericParameter && t.Name == this.genericParameterName;
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00002540 File Offset: 0x00001540
		public override IDependencyResolverPolicy GetResolverPolicy(Type typeToBuild)
		{
			this.GuardTypeToBuildIsGeneric(typeToBuild);
			this.GuardTypeToBuildHasMatchingGenericParameter(typeToBuild);
			Type namedGenericParameter = new ReflectionHelper(typeToBuild).GetNamedGenericParameter(this.genericParameterName);
			return new NamedTypeDependencyResolverPolicy(namedGenericParameter, this.resolutionKey);
		}

		// Token: 0x0600003D RID: 61 RVA: 0x0000257C File Offset: 0x0000157C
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

		// Token: 0x0600003E RID: 62 RVA: 0x000025C0 File Offset: 0x000015C0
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

		// Token: 0x0400000B RID: 11
		private readonly string genericParameterName;

		// Token: 0x0400000C RID: 12
		private readonly string resolutionKey;
	}
}
