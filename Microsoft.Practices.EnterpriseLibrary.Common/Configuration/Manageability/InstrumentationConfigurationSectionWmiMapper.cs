using System;
using System.Collections.Generic;
using System.Configuration;
using Microsoft.Practices.EnterpriseLibrary.Common.Instrumentation.Configuration;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability
{
	// Token: 0x0200006F RID: 111
	public static class InstrumentationConfigurationSectionWmiMapper
	{
		// Token: 0x060002DA RID: 730 RVA: 0x00008608 File Offset: 0x00007608
		public static void GenerateWmiObjects(InstrumentationConfigurationSection configurationObject, ICollection<ConfigurationSetting> wmiSettings)
		{
			wmiSettings.Add(new InstrumentationSetting(configurationObject, configurationObject.EventLoggingEnabled, configurationObject.PerformanceCountersEnabled, configurationObject.WmiEnabled));
		}

		// Token: 0x060002DB RID: 731 RVA: 0x00008628 File Offset: 0x00007628
		public static bool SaveChanges(InstrumentationSetting instrumentationSetting, ConfigurationElement sourceElement)
		{
			InstrumentationConfigurationSection instrumentationConfigurationSection = (InstrumentationConfigurationSection)sourceElement;
			instrumentationConfigurationSection.EventLoggingEnabled = instrumentationSetting.EventLoggingEnabled;
			instrumentationConfigurationSection.PerformanceCountersEnabled = instrumentationSetting.PerformanceCountersEnabled;
			instrumentationConfigurationSection.WmiEnabled = instrumentationSetting.WmiEnabled;
			return true;
		}

		// Token: 0x060002DC RID: 732 RVA: 0x00008664 File Offset: 0x00007664
		internal static void RegisterWmiTypes()
		{
			ManagementEntityTypesRegistrar.SafelyRegisterTypes(new Type[]
			{
				typeof(InstrumentationSetting)
			});
		}
	}
}
