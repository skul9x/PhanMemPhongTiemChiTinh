using System;
using System.Diagnostics;
using Microsoft.Practices.EnterpriseLibrary.Common.Instrumentation;
using Microsoft.Practices.EnterpriseLibrary.Data.Properties;

namespace Microsoft.Practices.EnterpriseLibrary.Data.Instrumentation
{
	// Token: 0x02000030 RID: 48
	[HasInstallableResources]
	[PerformanceCountersDefinition("Enterprise Library Data Counters", "CounterCategoryHelpResourceName")]
	[EventLogDefinition("Application", "Enterprise Library Data")]
	public class DataInstrumentationListener : InstrumentationListener
	{
		// Token: 0x06000126 RID: 294 RVA: 0x0000577D File Offset: 0x0000477D
		public DataInstrumentationListener(string instanceName, bool performanceCountersEnabled, bool eventLoggingEnabled, bool wmiEnabled, string applicationInstanceName) : this(instanceName, performanceCountersEnabled, eventLoggingEnabled, wmiEnabled, new AppDomainNameFormatter(applicationInstanceName))
		{
		}

		// Token: 0x06000127 RID: 295 RVA: 0x00005791 File Offset: 0x00004791
		public DataInstrumentationListener(string instanceName, bool performanceCountersEnabled, bool eventLoggingEnabled, bool wmiEnabled, IPerformanceCounterNameFormatter nameFormatter) : base(instanceName, performanceCountersEnabled, eventLoggingEnabled, wmiEnabled, nameFormatter)
		{
			this.instanceName = instanceName;
		}

		// Token: 0x06000128 RID: 296 RVA: 0x000057A7 File Offset: 0x000047A7
		[InstrumentationConsumer("ConnectionOpened")]
		public void ConnectionOpened(object sender, EventArgs e)
		{
			if (base.PerformanceCountersEnabled)
			{
				this.connectionOpenedCounter.Increment();
				this.totalConnectionOpenedCounter.Increment();
			}
		}

		// Token: 0x06000129 RID: 297 RVA: 0x000057C7 File Offset: 0x000047C7
		[InstrumentationConsumer("CommandExecuted")]
		public void CommandExecuted(object sender, CommandExecutedEventArgs e)
		{
			if (base.PerformanceCountersEnabled)
			{
				this.commandExecutedCounter.Increment();
				this.totalCommandsExecutedCounter.Increment();
			}
		}

		// Token: 0x0600012A RID: 298 RVA: 0x000057E8 File Offset: 0x000047E8
		[InstrumentationConsumer("ConnectionFailed")]
		public void ConnectionFailed(object sender, ConnectionFailedEventArgs e)
		{
			if (base.PerformanceCountersEnabled)
			{
				this.connectionFailedCounter.Increment();
				this.totalConnectionFailedCounter.Increment();
			}
			if (base.WmiEnabled)
			{
				base.FireManagementInstrumentation(new ConnectionFailedEvent(this.instanceName, e.ConnectionString, e.Exception.ToString()));
			}
			if (base.EventLoggingEnabled)
			{
				string message = string.Format(Resources.Culture, Resources.ErrorConnectionFailedMessage, new object[]
				{
					this.instanceName
				});
				string text = string.Format(Resources.Culture, Resources.ErrorConnectionFailedExtraInformation, new object[]
				{
					e.ConnectionString
				});
				string entryText = new EventLogEntryFormatter(Resources.BlockName).GetEntryText(message, e.Exception, new string[]
				{
					text
				});
				EventLog.WriteEntry(base.GetEventSourceName(), entryText, EventLogEntryType.Error);
			}
		}

		// Token: 0x0600012B RID: 299 RVA: 0x000058C0 File Offset: 0x000048C0
		[InstrumentationConsumer("CommandFailed")]
		public void CommandFailed(object sender, CommandFailedEventArgs e)
		{
			if (base.PerformanceCountersEnabled)
			{
				this.commandFailedCounter.Increment();
				this.totalCommandsFailedCounter.Increment();
			}
			if (base.WmiEnabled)
			{
				base.FireManagementInstrumentation(new CommandFailedEvent(this.instanceName, e.ConnectionString, e.CommandText, e.Exception.ToString()));
			}
		}

		// Token: 0x0600012C RID: 300 RVA: 0x0000591B File Offset: 0x0000491B
		public static void ClearCounterCache()
		{
			DataInstrumentationListener.counterCache.ClearCachedCounters();
		}

		// Token: 0x0600012D RID: 301 RVA: 0x00005928 File Offset: 0x00004928
		protected override void CreatePerformanceCounters(string[] instanceNames)
		{
			this.connectionOpenedCounter = DataInstrumentationListener.counterCache.CreateCounter("Enterprise Library Data Counters", "Connections Opened/sec", instanceNames);
			this.commandExecutedCounter = DataInstrumentationListener.counterCache.CreateCounter("Enterprise Library Data Counters", "Commands Executed/sec", instanceNames);
			this.connectionFailedCounter = DataInstrumentationListener.counterCache.CreateCounter("Enterprise Library Data Counters", "Connections Failed/sec", instanceNames);
			this.commandFailedCounter = DataInstrumentationListener.counterCache.CreateCounter("Enterprise Library Data Counters", "Commands Failed/sec", instanceNames);
			this.totalConnectionOpenedCounter = DataInstrumentationListener.counterCache.CreateCounter("Enterprise Library Data Counters", "Total Connections Opened", instanceNames);
			this.totalConnectionFailedCounter = DataInstrumentationListener.counterCache.CreateCounter("Enterprise Library Data Counters", "Total Connections Failed", instanceNames);
			this.totalCommandsExecutedCounter = DataInstrumentationListener.counterCache.CreateCounter("Enterprise Library Data Counters", "Total Commands Executed", instanceNames);
			this.totalCommandsFailedCounter = DataInstrumentationListener.counterCache.CreateCounter("Enterprise Library Data Counters", "Total Commands Failed", instanceNames);
		}

		// Token: 0x04000044 RID: 68
		private const string TotalConnectionOpenedCounter = "Total Connections Opened";

		// Token: 0x04000045 RID: 69
		private const string TotalConnectionFailedCounter = "Total Connections Failed";

		// Token: 0x04000046 RID: 70
		private const string TotalCommandsExecutedCounter = "Total Commands Executed";

		// Token: 0x04000047 RID: 71
		private const string TotalCommandsFailedCounter = "Total Commands Failed";

		// Token: 0x04000048 RID: 72
		private const string counterCategoryName = "Enterprise Library Data Counters";

		// Token: 0x04000049 RID: 73
		private static EnterpriseLibraryPerformanceCounterFactory counterCache = new EnterpriseLibraryPerformanceCounterFactory();

		// Token: 0x0400004A RID: 74
		[PerformanceCounter("Connections Opened/sec", "ConnectionOpenedCounterHelpResource", PerformanceCounterType.RateOfCountsPerSecond32)]
		private EnterpriseLibraryPerformanceCounter connectionOpenedCounter;

		// Token: 0x0400004B RID: 75
		[PerformanceCounter("Total Connections Opened", "TotalConnectionOpenedHelpResource", PerformanceCounterType.NumberOfItems32)]
		private EnterpriseLibraryPerformanceCounter totalConnectionOpenedCounter;

		// Token: 0x0400004C RID: 76
		[PerformanceCounter("Commands Executed/sec", "CommandExecutedCounterHelpResource", PerformanceCounterType.RateOfCountsPerSecond32)]
		private EnterpriseLibraryPerformanceCounter commandExecutedCounter;

		// Token: 0x0400004D RID: 77
		[PerformanceCounter("Total Commands Executed", "TotalCommandsExecutedHelpResource", PerformanceCounterType.NumberOfItems32)]
		private EnterpriseLibraryPerformanceCounter totalCommandsExecutedCounter;

		// Token: 0x0400004E RID: 78
		[PerformanceCounter("Connections Failed/sec", "ConnectionFailedCounterHelpResource", PerformanceCounterType.RateOfCountsPerSecond32)]
		private EnterpriseLibraryPerformanceCounter connectionFailedCounter;

		// Token: 0x0400004F RID: 79
		[PerformanceCounter("Total Connections Failed", "TotalConnectionFailedHelpResource", PerformanceCounterType.NumberOfItems32)]
		private EnterpriseLibraryPerformanceCounter totalConnectionFailedCounter;

		// Token: 0x04000050 RID: 80
		[PerformanceCounter("Commands Failed/sec", "CommandFailedCounterHelpResource", PerformanceCounterType.RateOfCountsPerSecond32)]
		private EnterpriseLibraryPerformanceCounter commandFailedCounter;

		// Token: 0x04000051 RID: 81
		[PerformanceCounter("Total Commands Failed", "TotalCommandsFailedHelpResource", PerformanceCounterType.NumberOfItems32)]
		private EnterpriseLibraryPerformanceCounter totalCommandsFailedCounter;

		// Token: 0x04000052 RID: 82
		private string instanceName;
	}
}
