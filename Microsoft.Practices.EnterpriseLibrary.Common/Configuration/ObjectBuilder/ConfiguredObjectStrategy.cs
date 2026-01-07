using System;
using Microsoft.Practices.EnterpriseLibrary.Common.Properties;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.ObjectBuilder
{
	// Token: 0x02000093 RID: 147
	public class ConfiguredObjectStrategy : EnterpriseLibraryBuilderStrategy
	{
		// Token: 0x0600036F RID: 879 RVA: 0x00009CA4 File Offset: 0x00008CA4
		public override void PreBuildUp(IBuilderContext context)
		{
			base.PreBuildUp(context);
			IConfigurationSource configurationSource = EnterpriseLibraryBuilderStrategy.GetConfigurationSource(context);
			ConfigurationReflectionCache reflectionCache = EnterpriseLibraryBuilderStrategy.GetReflectionCache(context);
			NamedTypeBuildKey namedTypeBuildKey = (NamedTypeBuildKey)context.BuildKey;
			string name = namedTypeBuildKey.Name;
			Type type = namedTypeBuildKey.Type;
			ICustomFactory customFactory = ConfiguredObjectStrategy.GetCustomFactory(type, reflectionCache);
			if (customFactory != null)
			{
				context.Existing = customFactory.CreateObject(context, name, configurationSource, reflectionCache);
				return;
			}
			throw new InvalidOperationException(string.Format(Resources.Culture, Resources.ExceptionCustomFactoryAttributeNotFound, new object[]
			{
				type.FullName,
				name
			}));
		}

		// Token: 0x06000370 RID: 880 RVA: 0x00009D34 File Offset: 0x00008D34
		private static ICustomFactory GetCustomFactory(Type t, ConfigurationReflectionCache reflectionCache)
		{
			return reflectionCache.GetCustomFactory(t);
		}
	}
}
