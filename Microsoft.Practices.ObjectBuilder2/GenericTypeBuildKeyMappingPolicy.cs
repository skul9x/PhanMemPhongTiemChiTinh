using System;
using System.Globalization;
using Microsoft.Practices.ObjectBuilder2.Properties;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x02000015 RID: 21
	public class GenericTypeBuildKeyMappingPolicy : IBuildKeyMappingPolicy, IBuilderPolicy
	{
		// Token: 0x06000066 RID: 102 RVA: 0x00002848 File Offset: 0x00001848
		public GenericTypeBuildKeyMappingPolicy(object destinationKey)
		{
			if (!BuildKey.GetType(destinationKey).IsGenericTypeDefinition)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.MustHaveOpenGenericType, new object[]
				{
					BuildKey.GetType(destinationKey).Name
				}));
			}
			this.destinationKey = destinationKey;
		}

		// Token: 0x06000067 RID: 103 RVA: 0x0000289C File Offset: 0x0000189C
		public object Map(object buildKey)
		{
			Type type = BuildKey.GetType(buildKey);
			this.GuardSameNumberOfGenericArguments(type);
			Type[] genericArguments = type.GetGenericArguments();
			Type newType = BuildKey.GetType(this.destinationKey).MakeGenericType(genericArguments);
			return BuildKey.ReplaceType(this.destinationKey, newType);
		}

		// Token: 0x06000068 RID: 104 RVA: 0x000028DC File Offset: 0x000018DC
		private void GuardSameNumberOfGenericArguments(Type sourceType)
		{
			if (sourceType.GetGenericArguments().Length != this.DestinationType.GetGenericArguments().Length)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.MustHaveSameNumberOfGenericArguments, new object[]
				{
					sourceType.Name,
					this.DestinationType.Name
				}), "sourceType");
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000069 RID: 105 RVA: 0x00002939 File Offset: 0x00001939
		private Type DestinationType
		{
			get
			{
				return BuildKey.GetType(this.destinationKey);
			}
		}

		// Token: 0x04000018 RID: 24
		private object destinationKey;
	}
}
