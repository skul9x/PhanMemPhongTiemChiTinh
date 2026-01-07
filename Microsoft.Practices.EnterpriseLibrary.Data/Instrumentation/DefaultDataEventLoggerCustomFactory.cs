using System;
using Microsoft.Practices.EnterpriseLibrary.Common.Instrumentation;
using Microsoft.Practices.EnterpriseLibrary.Common.Instrumentation.Configuration;

namespace Microsoft.Practices.EnterpriseLibrary.Data.Instrumentation
{
	// Token: 0x0200001F RID: 31
	public class DefaultDataEventLoggerCustomFactory : DefaultEventLoggerCustomFactoryBase
	{
		// Token: 0x06000096 RID: 150 RVA: 0x000038B0 File Offset: 0x000028B0
		protected override object DoCreateObject(InstrumentationConfigurationSection instrumentationConfigurationSection)
		{
			return new DefaultDataEventLogger(instrumentationConfigurationSection.EventLoggingEnabled, instrumentationConfigurationSection.WmiEnabled);
		}
	}
}
