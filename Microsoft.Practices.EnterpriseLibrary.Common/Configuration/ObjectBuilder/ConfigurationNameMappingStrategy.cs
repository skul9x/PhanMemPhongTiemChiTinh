using System;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.ObjectBuilder
{
	// Token: 0x0200008F RID: 143
	public class ConfigurationNameMappingStrategy : EnterpriseLibraryBuilderStrategy
	{
		// Token: 0x06000368 RID: 872 RVA: 0x00009BE0 File Offset: 0x00008BE0
		public override void PreBuildUp(IBuilderContext context)
		{
			base.PreBuildUp(context);
			NamedTypeBuildKey namedTypeBuildKey = (NamedTypeBuildKey)context.BuildKey;
			if (namedTypeBuildKey.Name == null)
			{
				ConfigurationReflectionCache reflectionCache = EnterpriseLibraryBuilderStrategy.GetReflectionCache(context);
				IConfigurationNameMapper configurationNameMapper = reflectionCache.GetConfigurationNameMapper(namedTypeBuildKey.Type);
				if (configurationNameMapper != null)
				{
					context.BuildKey = new NamedTypeBuildKey(namedTypeBuildKey.Type, configurationNameMapper.MapName(null, EnterpriseLibraryBuilderStrategy.GetConfigurationSource(context)));
				}
			}
		}
	}
}
