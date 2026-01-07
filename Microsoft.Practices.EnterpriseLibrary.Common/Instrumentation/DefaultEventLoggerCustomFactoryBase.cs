using System;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration.ObjectBuilder;
using Microsoft.Practices.EnterpriseLibrary.Common.Instrumentation.Configuration;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Instrumentation
{
	// Token: 0x020000B9 RID: 185
	public abstract class DefaultEventLoggerCustomFactoryBase : ICustomFactory
	{
		// Token: 0x0600040F RID: 1039 RVA: 0x0000B9C0 File Offset: 0x0000A9C0
		public object CreateObject(IBuilderContext context, string name, IConfigurationSource configurationSource, ConfigurationReflectionCache reflectionCache)
		{
			InstrumentationConfigurationSection configuration = this.GetConfiguration(configurationSource);
			return this.DoCreateObject(configuration);
		}

		// Token: 0x06000410 RID: 1040
		protected abstract object DoCreateObject(InstrumentationConfigurationSection instrumentationConfigurationSection);

		// Token: 0x06000411 RID: 1041 RVA: 0x0000B9E0 File Offset: 0x0000A9E0
		private InstrumentationConfigurationSection GetConfiguration(IConfigurationSource configurationSource)
		{
			InstrumentationConfigurationSection instrumentationConfigurationSection = (InstrumentationConfigurationSection)configurationSource.GetSection("instrumentationConfiguration");
			if (instrumentationConfigurationSection == null)
			{
				instrumentationConfigurationSection = new InstrumentationConfigurationSection(false, false, false);
			}
			return instrumentationConfigurationSection;
		}
	}
}
