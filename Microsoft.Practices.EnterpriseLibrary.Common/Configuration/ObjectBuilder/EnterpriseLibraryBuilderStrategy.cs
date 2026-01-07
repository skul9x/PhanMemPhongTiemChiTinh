using System;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.ObjectBuilder
{
	// Token: 0x0200008E RID: 142
	public abstract class EnterpriseLibraryBuilderStrategy : BuilderStrategy
	{
		// Token: 0x06000365 RID: 869 RVA: 0x00009B70 File Offset: 0x00008B70
		protected static IConfigurationSource GetConfigurationSource(IBuilderContext context)
		{
			IConfigurationObjectPolicy configurationObjectPolicy = context.Policies.Get<IConfigurationObjectPolicy>(typeof(IConfigurationSource));
			if (configurationObjectPolicy == null)
			{
				return new SystemConfigurationSource();
			}
			return configurationObjectPolicy.ConfigurationSource;
		}

		// Token: 0x06000366 RID: 870 RVA: 0x00009BA4 File Offset: 0x00008BA4
		protected static ConfigurationReflectionCache GetReflectionCache(IBuilderContext context)
		{
			IReflectionCachePolicy reflectionCachePolicy = context.Policies.Get<IReflectionCachePolicy>(typeof(IReflectionCachePolicy));
			if (reflectionCachePolicy == null)
			{
				return new ConfigurationReflectionCache();
			}
			return reflectionCachePolicy.ReflectionCache;
		}
	}
}
