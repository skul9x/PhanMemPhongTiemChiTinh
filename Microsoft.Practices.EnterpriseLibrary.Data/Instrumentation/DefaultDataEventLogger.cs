using System;
using System.Diagnostics;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration.ObjectBuilder;
using Microsoft.Practices.EnterpriseLibrary.Common.Instrumentation;
using Microsoft.Practices.EnterpriseLibrary.Data.Properties;

namespace Microsoft.Practices.EnterpriseLibrary.Data.Instrumentation
{
	// Token: 0x0200001E RID: 30
	[CustomFactory(typeof(DefaultDataEventLoggerCustomFactory))]
	[EventLogDefinition("Application", "Enterprise Library Data")]
	public class DefaultDataEventLogger : InstrumentationListener
	{
		// Token: 0x06000094 RID: 148 RVA: 0x00003825 File Offset: 0x00002825
		public DefaultDataEventLogger(bool eventLoggingEnabled, bool wmiEnabled) : base(null, false, eventLoggingEnabled, wmiEnabled, null)
		{
			this.eventLogEntryFormatter = new EventLogEntryFormatter(Resources.BlockName);
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00003844 File Offset: 0x00002844
		public void LogConfigurationError(Exception exception, string instanceName)
		{
			if (base.WmiEnabled)
			{
				base.FireManagementInstrumentation(new DataConfigurationFailureEvent(instanceName, exception.ToString()));
			}
			if (base.EventLoggingEnabled)
			{
				string message = string.Format(Resources.Culture, Resources.ConfigurationFailureCreatingDatabase, new object[]
				{
					instanceName
				});
				string entryText = this.eventLogEntryFormatter.GetEntryText(message, exception, new string[0]);
				EventLog.WriteEntry(base.GetEventSourceName(), entryText, EventLogEntryType.Error);
			}
		}

		// Token: 0x04000025 RID: 37
		private readonly IEventLogEntryFormatter eventLogEntryFormatter;
	}
}
